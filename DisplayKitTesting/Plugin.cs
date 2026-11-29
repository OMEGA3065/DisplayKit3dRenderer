using LabApi.Features;
using LabApi.Features.Console;
using LabApi.Loader.Features.Plugins;
using LabApi.Loader.Features.Plugins.Enums;

// using HarmonyLib;

namespace DisplayKitTesting;

public class DisplayKitTestingPlugin : Plugin<Config>
{
    public static DisplayKitTestingPlugin Instance { get; private set; }
    public override string Name => "DisplayKitTesting";
    public override string Description => "A template for a LabApi plugin.";

    public override string Author => "OMEGA3065";

    public override LoadPriority Priority => LoadPriority.Lowest;
    public override Version Version { get; } = typeof(DisplayKitTestingPlugin).Assembly.GetName().Version;
    public override Version RequiredApiVersion { get; } = new(LabApiProperties.CompiledVersion);


    public DisplayKitTestingPlugin()
    {
        Instance = this;
    }

    // private Harmony _harmony;

    public override void Enable()
    {
        Logger.Warn($"BaseDir: {AppContext.BaseDirectory}");
        RenderingCanvas.Init();
        // _harmony = new Harmony("omega3065.DisplayKitTesting");
        // _harmony.PatchAll();
    }

    public override void Disable()
    {
        // _harmony.UnpatchAll();
    }
}

