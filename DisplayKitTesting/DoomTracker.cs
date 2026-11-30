using CustomPlayerEffects;
using LabApi.Features.Wrappers;
using PlayerRoles.FirstPersonControl;
using PrboomLoader;
using UnityEngine;
using Camera = DisplayKitTesting.Abstractions.Camera;
using Logger = LabApi.Features.Console.Logger;

namespace DisplayKitTesting;

public class DoomTracker : MonoBehaviour
{
    private ReferenceHub _hub;
    private Player _player;
    private DoomCanvas _canvas;

    public static bool ToggleLinked(Player player)
    {
        if (player.GameObject!.TryGetComponent<DoomTracker>(out var tracker))
        {
            Destroy(tracker);
            return false;
        }

        var component = player.GameObject.AddComponent<DoomTracker>();
        return component != null;
    }

    private void Awake()
    {
        _hub = GetComponent<ReferenceHub>();
        _player = Player.Get(_hub);

        if (_player == null)
        {
            Logger.Error("[DoomTracker] Could not find player parent! Destroying self!");
            Destroy(this);
            return;
        }

        if (!DoomCanvas.TryGetRenderer(_player, out _canvas))
        {
            Logger.Error("[DoomTracker] Could not find player canvas! Destroying self!");
            Destroy(this);
            return;
        }

        if (_hub!.roleManager.CurrentRole is not IFpcRole fpcRole)
        {
            Logger.Error("[DoomTracker] Player does not have an IFpcRole. Destroying self!");
            Destroy(this);
            return;
        }

        _player.EnableEffect<MouseLock>();
        fpcRole.FpcModule.ServerOverrideRotation(Vector2.zero);
        _player.IsNoclipActive = true;
        _startPosition = _player.Position;

        _canvas.PollInputEvent += PollInput;
    }

    private Vector3 _startPosition = Vector3.zero;

    private void PollInput()
    {
        Awaitable.MainThreadAsync().GetAwaiter().GetResult();

        if (_player == null) return;
        if (_canvas == null || _hub.roleManager.CurrentRole is not IFpcRole fpcRole || !fpcRole.FpcModule.Noclip.IsActive)
        {
            _canvas?.PollInputEvent -= PollInput;
            Logger.Warn("[DoomTracker] Destroying component. Canvas link broken.");
            Destroy(this);
            return;
        }

        var posDelta = fpcRole.FpcModule.Position - _startPosition;
        fpcRole.FpcModule.ServerOverridePosition(_startPosition);
        _canvas.SetButton(InputDeviceId.RETRO_DEVICE_ID_JOYPAD_RIGHT, posDelta.x > 0.1f);
        _canvas.SetButton(InputDeviceId.RETRO_DEVICE_ID_JOYPAD_LEFT, posDelta.x < -0.1f);
        _canvas.SetButton(InputDeviceId.RETRO_DEVICE_ID_JOYPAD_UP, posDelta.z > 0.1f);
        _canvas.SetButton(InputDeviceId.RETRO_DEVICE_ID_JOYPAD_DOWN, posDelta.z < -0.1f);
        _canvas.SetButton(InputDeviceId.RETRO_DEVICE_ID_JOYPAD_X, posDelta.y > 0.1f);
        _canvas.SetButton(InputDeviceId.RETRO_DEVICE_ID_JOYPAD_A, posDelta.y < -0.1f);
    }
}