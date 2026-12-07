using Barotrauma.Plugins;
using BetterHealthUI;
using HarmonyLib;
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

        PatchBHUI();
        DebugConsole.NewMessage("Plugin loaded", Color.Lime);

        InitProjectSpecific();
    }

    public partial void InitProjectSpecific();

    private void PatchBHUI()
    {
        HarmonyProvider.GetHarmony().Patch(
            AccessTools.Method(typeof(BetterHealthUIMod.ExperimentalMenuStyle), nameof(BetterHealthUIMod.ExperimentalMenuStyle.FindTreatmentItem)),
            prefix: new HarmonyMethod(typeof(Patch_BetterHealthUiTreatment), nameof(Patch_BetterHealthUiTreatment.RequireApplicableCondition)));
    }

    public void OnContentLoaded() { }

    public void Dispose()
    {
        Instance = null!;

        LuaEvents?.Dispose();
        LuaEvents = null!;

        DebugConsole.NewMessage("Plugin unloaded", Color.Red);
    }
}
