using LabApi.Features.Wrappers;
using PlayerRoles.FirstPersonControl;
using UnityEngine;
using Camera = DisplayKitTesting.Abstractions.Camera;
using Logger = LabApi.Features.Console.Logger;

namespace DisplayKitTesting;

public class RotationTracker : MonoBehaviour
{
    private ReferenceHub _hub;
    private Player _player;
    private Camera _camera;

    public static bool ToggleLinked(Player player)
    {
        if (player.GameObject!.TryGetComponent<RotationTracker>(out var tracker))
        {
            Destroy(tracker);
            return false;
        }

        var component = player.GameObject.AddComponent<RotationTracker>();
        return component != null;
    }

    private void Awake()
    {
        _hub = GetComponent<ReferenceHub>();
        _player = Player.Get(_hub);

        if (_player == null)
        {
            Logger.Error("[RotTracker] Could not find player parent! Destroying self!");
            Destroy(this);
            return;
        }

        _camera = !RenderingCanvas.TryGetRenderer(_player, out var canvas)
            ? RenderingCanvas.Start(_player, "").Camera
            : canvas.Camera;
    }

    private void Update()
    {
        if (_player == null) return;
        if (_camera == null || _hub.roleManager.CurrentRole is not IFpcRole fpcRole)
        {
            Logger.Warn("Destroying component. Camera link broken.");
            Destroy(this);
            return;
        }

        _camera.Rotation = Quaternion.Euler(fpcRole.FpcModule.MouseLook.CurrentVertical,
            fpcRole.FpcModule.MouseLook.CurrentHorizontal, 0);
        _player.SendHint($"Cam Link Rot: {_camera.Rotation.eulerAngles}");
    }
}