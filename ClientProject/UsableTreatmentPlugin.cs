using Barotrauma.Plugins;

using Microsoft.Xna.Framework;
using UsableTreatment.Patches;

namespace UsableTreatment;

public partial class UsableTreatmentPlugin : IBarotraumaPlugin
{
    public static UsableTreatmentPlugin Instance { get; private set; } = null!;

    // PluginServiceProvider.GetService doesn't work if it's called not in static constructor
    public IDebugConsole DebugConsole { get; private set; } = null!;
    public IHarmonyProvider HarmonyProvider { get; private set; } = null!;
    public IContentPackageRetrievalService ContentPackageRetrieval { get; private set; } = null!;

    internal LuaCsEvents LuaEvents { get; private set; } = null!;

    public void Init()
    {
        Instance = this;

        var assembly = typeof(UsableTreatmentPlugin).Assembly;
        var data = PluginLoader.TryFindPluginDataForAssembly(typeof(UsableTreatmentPlugin).Assembly) ?? throw new InvalidOperationException("Failed to find plugin data for the calling assembly.");
        DebugConsole = PluginServiceProvider.Services.GetServiceInternal<IDebugConsole>(data, assembly);
        HarmonyProvider = PluginServiceProvider.Services.GetServiceInternal<IHarmonyProvider>(data, assembly);
        ContentPackageRetrieval = PluginServiceProvider.Services.GetServiceInternal<IContentPackageRetrievalService>(data, assembly);

        LuaEvents = new();
        LuaEvents.Install();

        HarmonyProvider.GetHarmony().PatchAll(typeof(Patch_BetterHealthUiTreatment));
        DebugConsole.NewMessage("Plugin loaded", Color.Lime);

        InitProjectSpecific();
    }

    public partial void InitProjectSpecific();

    public void OnContentLoaded() { }

    public void Dispose()
    {
        Instance = null!;

        LuaEvents?.Dispose();
        LuaEvents = null!;

        NeurotraumaRef.Clear();

        DebugConsole.NewMessage("Plugin unloaded", Color.Red);
    }
}
