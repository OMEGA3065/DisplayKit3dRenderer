using System.Diagnostics.CodeAnalysis;
using CommandSystem;
using LabApi.Features.Wrappers;

namespace DisplayKitTesting;

[CommandHandler(typeof(RemoteAdminCommandHandler))]
public class RenderCommand : ICommand
{
    public string Command => "render";
    public string[] Aliases => [ "re" ];
    public string Description => "Renders something. idk.";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, [UnscopedRef] out string response)
    {
        if (!Player.TryGet(sender, out var player))
        {
            response = "Only players can use this command";
            return false;
        }

        RenderingCanvas.Start(player, string.Join(' ', arguments));

        response = "Rendering...";
        return true;
    }
}