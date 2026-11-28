using System.Diagnostics;
using DisplayKit.Enums;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;
using LabApi.Features.Wrappers;
using MEC;
using SecretLabNAudio.FFmpeg.Interop;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;

namespace DisplayKitTesting;

public partial class VideoCanvas
{
    private Player _owner;
    private static readonly Dictionary<Player, VideoCanvas> CanvasMap = [];

    private VideoCanvas(Player player)
    {
        _owner = player;
        InitializeComponent();
        Canvas.Spawn(player.ReferenceHub);
    }

    internal static void Init()
    {
        ServerEvents.RoundRestarted += OnRoundRestarted;
        PlayerEvents.Left += OnPlayerLeft;
    }

    private static void OnPlayerLeft(PlayerLeftEventArgs ev) => CanvasMap.Remove(ev.Player);
    private static void OnRoundRestarted() => CanvasMap.Clear();

    public static VideoCanvas Start(Player player, string data)
    {
        IEnumerator<float> drawCall;
        if (!CanvasMap.TryGetValue(player, out var render))
        {
            CanvasMap[player] = render = new VideoCanvas(player);
        }
        else if (render.Canvas.Observers.TryGetValue(player.ConnectionToClient.connectionId, out var status)
            && status == ObserverStatus.Constructed)
        {
            drawCall = render.Load(data);
            Timing.RunCoroutine(drawCall);
            return render;
        }

        drawCall = render.Load(data);
        render.Canvas.OnPlayerCanvasConstructed += _ => Timing.RunCoroutine(drawCall);;
        return render;
    }

    public static bool TryGetRenderer(Player player, out VideoCanvas canvas)
        => CanvasMap.TryGetValue(player, out canvas);

    private (int, int, double) ProbeVideo(string filename, string ffprobePath)
    {
        var info = new ProcessStartInfo
        {
            FileName = ffprobePath,
            Arguments =
                "-v error " +
                "-select_streams v:0 " +
                "-show_entries stream=width,height,avg_frame_rate " +
                "-of default=noprint_wrappers=1:nokey=1 " +
                filename,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var process = Process.Start(info);

        var errorTask = process!.StandardError.ReadToEndAsync();
        var output = process.StandardOutput.ReadToEnd();

        process.WaitForExit();

        var error = errorTask.GetAwaiter().GetResult();
        if (process.ExitCode != 0)
            throw new Exception("FFprobe failed: " + error);

        var lines = output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length < 3)
            throw new Exception("Could not determine video dimensions.");

        var width = int.Parse(lines[0]);
        var height = int.Parse(lines[1]);

        var fps = ParseFrameRate(lines[2]);

        return (width, height, fps);
    }

    private static double ParseFrameRate(string value)
    {
        var parts = value.Split('/');

        if (parts.Length != 2)
            return 0;

        if (!double.TryParse(
                parts[0],
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out var numerator))
            return 0;

        if (!double.TryParse(
                parts[1],
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out var denominator))
            return 0;

        return denominator == 0 ? 0 : numerator / denominator;
    }

    private IEnumerator<float> Load(string data)
    {
        Logger.Debug($"Loading... \"{data}\"");
        Canvas.Show(_owner.ReferenceHub);

        using var ffmpeg = FFmpegSL.Start("-nostdin -hide_banner -loglevel error " +
                       "-i " + data + " " +
                       "-map 0:v:0 -an -sn -dn " +
                       "-fps_mode passthrough " +
                       "-pix_fmt bgr24 " +
                       "-f rawvideo pipe:1");

        if (ffmpeg == null)
            throw new NullReferenceException("Why is my ffmpeg null?? :sob:");

        var stream = ffmpeg.Stdout.BaseStream;

        var (width, height, fps) = ProbeVideo(data, "/usr/bin/ffprobe");

        var frameSize = width * height * 3;
        var pixels = new byte[frameSize];

        while (true)
        {
            var totalRead = 0;
            while (totalRead < frameSize)
            {
                var read = stream.Read(
                    pixels,
                    totalRead,
                    frameSize - totalRead);

                if (read == 0) yield break;

                totalRead += read;
            }

            ProcessFrame(pixels, width, height);
            yield return Timing.WaitForOneFrame;
        }
    }

    private void ProcessFrame(byte[] pixels, int width, int height)
    {
        for (var h = 0; h < height; h++)
        for (var w = 0; w < width; w++)
        {
            var startPos = (h * width + w) * 3;
            var color = new Color32(
                pixels[startPos + 2],
                pixels[startPos + 1],
                pixels[startPos],
                byte.MaxValue
                );

            var outputX = (WidthPixels - width) / 2 + w;
            var outputY = (HeightPixels - height) / 2 + h;

            DrawablePixels[outputX, outputY].Color = color;
        }
    }
}