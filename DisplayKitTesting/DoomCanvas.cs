using System.Diagnostics;
using DisplayKit.Enums;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;
using LabApi.Features.Wrappers;
using MEC;
using PrboomLoader;
using SecretLabNAudio.FFmpeg.Interop;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;

namespace DisplayKitTesting;

public partial class DoomCanvas
{
    private Player _owner;
    private static readonly Dictionary<Player, DoomCanvas> CanvasMap = [];

    public event Action PollInputEvent;

    private DoomCanvas(Player player)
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

    public static DoomCanvas Start(Player player, string data)
    {
        IEnumerator<float> drawCall;
        if (!CanvasMap.TryGetValue(player, out var render))
        {
            CanvasMap[player] = render = new DoomCanvas(player);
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

    public static bool TryGetRenderer(Player player, out DoomCanvas canvas)
        => CanvasMap.TryGetValue(player, out canvas);

    public void ActivateButton(InputDeviceId id)
    {
        if (!EnableButton(id)) return;
        Timing.CallDelayed(0.1f, () => DisableButton(id));
    }

    public bool SetButton(InputDeviceId id, bool state)
        => state ? EnableButton(id) : DisableButton(id);

    public bool EnableButton(InputDeviceId id)
        => activeButtons.TryAdd(id, Timing.CallDelayed(0.1f,
            () => activeButtons.Remove(id)));

    public bool DisableButton(InputDeviceId id)
    {
        if (!activeButtons.TryGetValue(id, out var coroutineHandle))
            return false;
        if (coroutineHandle.IsValid)
            return false;

        return activeButtons.Remove(id);
    }

    private Dictionary<InputDeviceId, CoroutineHandle> activeButtons = [];

    private Color32[,] buffer = new Color32[WidthPixels, HeightPixels];
    private bool skipFrames = true;
    private object LockObject = new();

    private IEnumerator<float> Load(string data)
    {
        Logger.Debug($"Running... \"{data}\"");
        Canvas.Show(_owner.ReferenceHub);

        _ = Task.Run(FrameUpdateLoop).ConfigureAwait(false);

        while (true)
        {
            lock (LockObject)
            {
                for (var h = 0; h < HeightPixels; h++)
                for (var w = 0; w < WidthPixels; w++)
                {
                    var outputX = (WidthPixels - WidthPixels) / 2 + w;
                    var outputY = (HeightPixels - HeightPixels) / 2 + h;

                    DrawablePixels[
                        h < UpscaleCutoff && outputX % 2 == 1 ? outputX - 1 : outputX,
                        h < UpscaleCutoff && outputY % 2 == 1 ? outputY - 1 : outputY
                    ].Color = buffer[w, h];
                }
            }
            yield return Timing.WaitForSeconds(0.1f);
        }
    }

    private async Task FrameUpdateLoop()
    {
        Loader.Init(ProcessFrame,
            () =>
            {
                PollInputEvent?.Invoke();
            },
            id => (short)(activeButtons.ContainsKey(id) ? 1 : 0)
            );

        while (true)
        {
            lock (LockObject) Loader.retro_run();
            await Task.Delay(1000 / 60);
            lock (LockObject)
            {
                skipFrames = true;
                Loader.retro_run();
                skipFrames = false;
            }
            await Task.Delay(1000 / 60);
        }
    }

    private void ProcessFrame(Color32[,] pixels, uint width, uint height)
    {
        if (skipFrames) return;
        Array.Copy(pixels, buffer, width * height);
    }
}