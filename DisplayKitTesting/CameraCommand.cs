using System.Diagnostics.CodeAnalysis;
using CommandSystem;
using LabApi.Features.Wrappers;
using UnityEngine;

namespace DisplayKitTesting;

[CommandHandler(typeof(RemoteAdminCommandHandler))]
public class CameraCommand : ICommand
{
    public string Command => "camera";
    public string[] Aliases => [ "cam" ];
    public string Description => "Moves the Renderer Camera.";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, [UnscopedRef] out string response)
    {
        if (!Player.TryGet(sender, out var player))
        {
            response = "Only players can use this command";
            return false;
        }

        if (!RenderingCanvas.TryGetRenderer(player, out var canvas))
        {
            response = "No canvas found.";
            return false;
        }

        var camera = canvas.Camera;

        bool linked;
        switch (arguments[0])
        {
            case "mv":
                camera.Position += new Vector3(
                    float.Parse(arguments[1]),
                    float.Parse(arguments[2]),
                    float.Parse(arguments[3])
                );
                response = $"POS: {camera.Position}";
                break;
            case "rh":
                camera.Rotation = Quaternion.Euler(camera.Rotation.eulerAngles + new Vector3(0, float.Parse(arguments[1]), 0));
                response = $"ROT: {camera.Rotation.eulerAngles}";
                break;
            case "rv":
                camera.Rotation = Quaternion.Euler(camera.Rotation.eulerAngles + new Vector3(float.Parse(arguments[1]), 0, 0));
                response = $"ROT: {camera.Rotation.eulerAngles}";
                break;
            case "linkrot":
                linked = RotationTracker.ToggleLinked(player);
                response = linked
                    ? "<color=yellow>Virtual</color> ⇄ <color=#a0a0a0>Real</color> Camera <b><color=blue>Rotation</color></b> link <color=green>established</color>."
                    : "<color=yellow>Virtual</color> ⇄ <color=#a0a0a0>Real</color> Camera <b><color=blue>Rotation</color></b> link <color=red>destroyed</color>.";
                break;
            case "linkpos":
                linked = PositionTracker.ToggleLinked(player);
                response = linked
                    ? "<color=yellow>Virtual</color> ⇄ <color=#a0a0a0>Real</color> Camera <b><color=blue>Position</color></b> link <color=green>established</color>."
                    : "<color=yellow>Virtual</color> ⇄ <color=#a0a0a0>Real</color> Camera <b><color=blue>Position</color></b> link <color=red>destroyed</color>.";
                break;
            default:
                response = "Unknown option";
                return false;
        }

        canvas.RedrawFrame();

        return true;
    }
}