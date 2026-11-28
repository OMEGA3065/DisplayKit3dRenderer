using LabApi.Features.Wrappers;
using PlayerRoles.FirstPersonControl;
using UnityEngine;
using Camera = DisplayKitTesting.Abstractions.Camera;
using Logger = LabApi.Features.Console.Logger;

namespace DisplayKitTesting;

public class PositionTracker : MonoBehaviour
{
    private ReferenceHub _hub;
    private Player _player;
    private Camera _camera;

    public static bool ToggleLinked(Player player)
    {
        if (player.GameObject!.TryGetComponent<PositionTracker>(out var tracker))
        {
            Destroy(tracker);
            return false;
        }

        var component = player.GameObject.AddComponent<PositionTracker>();
        return component != null;
    }

    private void Awake()
    {
        _hub = GetComponent<ReferenceHub>();
        _player = Player.Get(_hub);

        if (_player == null)
        {
            Logger.Error("[PosTracker] Could not find player parent! Destroying self!");
            Destroy(this);
            return;
        }

        if (_hub!.roleManager.CurrentRole is not IFpcRole)
        {
            Logger.Error("[PosTracker] Player does not have an IFpcRole. Destroying self!");
            Destroy(this);
            return;
        }

        _player.IsNoclipActive = true;
        _startPosition = _player.Position;
        _camera = !RenderingCanvas.TryGetRenderer(_player, out var canvas)
            ? RenderingCanvas.Start(_player, "").Camera
            : canvas.Camera;
    }

    private Vector3 _startPosition = Vector3.zero;

    private void Update()
    {
        if (_player == null) return;
        if (_camera == null || _hub.roleManager.CurrentRole is not IFpcRole fpcRole || !fpcRole.FpcModule.Noclip.IsActive)
        {
            Logger.Warn("[PosTracker] Destroying component. Camera link broken.");
            Destroy(this);
            return;
        }

        var posDelta = fpcRole.FpcModule.Position - _startPosition;
        fpcRole.FpcModule.ServerOverridePosition(_startPosition);
        posDelta.y = -posDelta.y;
        _camera.Position += posDelta;
    }
}