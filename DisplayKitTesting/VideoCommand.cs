using System.Diagnostics.CodeAnalysis;
using CommandSystem;
using LabApi.Features.Wrappers;

namespace DisplayKitTesting;

[CommandHandler(typeof(RemoteAdminCommandHandler))]
public class VideoCommand : ICommand
{
    public string Command => "video";
    public string[] Aliases => [];
    public string Description => "Plays a video.";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, [UnscopedRef] out string response)
    {
        if (!Player.TryGet(sender, out var player))
        {
            response = "Only players can use this command";
            return false;
        }

        VideoCanvas.Start(player, string.Join(' ', arguments));

        response = "Playing video...";
        return true;
    }
}