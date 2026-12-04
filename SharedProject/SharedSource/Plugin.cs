using Barotrauma.Plugins;
using HarmonyLib;
using Microsoft.Xna.Framework;
using UsableTreatment.Patches;

namespace UsableTreatment;

public partial class Plugin : IBarotraumaPlugin
{
    public static Plugin Instance { get; private set; } = null!;

    // PluginServiceProvider.GetService doesn't work if it's called not in static constructor
    public IDebugConsole DebugConsole { get; private set; } = null!;
    public IHarmonyProvider HarmonyProvider { get; private set; } = null!;
    public IContentPackageRetrievalService ContentPackageRetrieval { get; private set; } = null!;

    public void Init()
    {
        Instance = this;

        var assembly = typeof(Plugin).Assembly;
        var data = PluginLoader.TryFindPluginDataForAssembly(typeof(Plugin).Assembly) ?? throw new InvalidOperationException("Failed to find plugin data for the calling assembly.");
        DebugConsole = PluginServiceProvider.Services.GetServiceInternal<IDebugConsole>(data, assembly);
        HarmonyProvider = PluginServiceProvider.Services.GetServiceInternal<IHarmonyProvider>(data, assembly);
        ContentPackageRetrieval = PluginServiceProvider.Services.GetServiceInternal<IContentPackageRetrievalService>(data, assembly);

        //LuaCsEvents.Install();
        Patch();
        DebugConsole.NewMessage("Plugin loaded", Color.Lime);

        InitProjectSpecific();
    }

    private void Patch()
    {
        var package = BetterHealthUiLocator.FindBHUIPackage();
        if (package == null)
        {
            return;
        }

        var assembly = BetterHealthUiLocator.FindCompiledAssembly(package);
        if (assembly == null)
        {
            return;
        }

        var predicate = BetterHealthUiLocator.FindTreatmentPredicate(assembly);
        if (predicate == null)
        {
            return;
        }

        HarmonyProvider.GetHarmony().Patch(
            predicate,
            postfix: new HarmonyMethod(typeof(Patch_BetterHealthUiTreatment), nameof(Patch_BetterHealthUiTreatment.RequireApplicableCondition)));
    }

    public partial void InitProjectSpecific();

    public void Dispose()
    {
        Instance = null!;

        LuaCsEvents.Uninstall();
        DebugConsole.NewMessage("Plugin unloaded", Color.Red);
    }

    public void OnContentLoaded()
    {

    }
}
