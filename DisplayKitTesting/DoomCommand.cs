using System.Diagnostics.CodeAnalysis;
using CommandSystem;
using LabApi.Features.Wrappers;

namespace DisplayKitTesting;

[CommandHandler(typeof(RemoteAdminCommandHandler))]
public class DoomCommand : ICommand
{
    public string Command => "doom";
    public string[] Aliases => [];
    public string Description => "Plays a DOOM (1993).";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, [UnscopedRef] out string response)
    {
        if (!Player.TryGet(sender, out var player))
        {
            response = "Only players can use this command";
            return false;
        }

        if (arguments.Count > 0)
        {
            if (!DoomCanvas.TryGetRenderer(player, out var renderer))
            {
                response = "Doom not active";
                return false;
            }

            if (arguments[0] == "link")
            {
                var newState = DoomTracker.ToggleLinked(player);
                response = $"WASD link = {(newState ? "enabled" : "disabled")}";
                return true;
            }

            if (!Enum.TryParse<PrboomLoader.InputDeviceId>(arguments[0], true, out var id))
            {
                response = $"Invalid input device id. See: [{string.Join(", ", Enum.GetNames(typeof(PrboomLoader.InputDeviceId)))}]";
                return false;
            }

            renderer.ActivateButton(id);

            response = $"Button {id} pressed.";
            return true;
        }

        DoomCanvas.Start(player, "");

        response = "Playing doom...";
        return true;
    }
}