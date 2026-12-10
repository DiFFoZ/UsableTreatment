using Barotrauma;
using Barotrauma.LuaCs;
using HarmonyLib;
using System.Reflection;

namespace UsableTreatment;

internal static class NeurotraumaRef
{
    public static IAssemblyPlugin? NTInstance { get; set; }
    private static MethodInfo? s_OnButtonPressed;
    private static MethodInfo? s_FindButton;

    public static IAssemblyPlugin? FindNeurotraumaPlugin()
    {
        var pluginService = (PluginManagementService)LuaCsSetup.Instance.PluginManagementService;

        var dependency = UsableTreatmentPlugin.Instance.ContentPackageRetrieval.ContentPackage.DependenciesPresent
            .FirstOrDefault(d => d.DependencyIdentifier == "Neurotrauma");
        if (dependency == null)
        {
            return null;
        }

        if (!dependency.TryResolve(ContentPackageManager.EnabledPackages.Regular, out var package))
        {
            return null;
        }

        if (!pluginService._pluginInstances.TryGetValue(package, out var plugins))
        {
            return null;
        }

        return plugins[^1];
    }

    public static void Cache()
    {
        if (NTInstance == null)
        {
            Clear();
            return;
        }

        if (s_OnButtonPressed == null || s_FindButton == null)
        {
            var assembly = NTInstance.GetType().Assembly;
            var buttonsType = assembly.GetType("Neurotrauma.ClientSource.ButtonsHUI");
            var buttonDataType = assembly.GetType("Neurotrauma.ButtonData");

            s_OnButtonPressed = AccessTools.Method(buttonsType, "OnButtonPressed");
            s_FindButton = AccessTools.Method(buttonDataType, "Find");
        }
    }

    internal static bool CanPressTraumaShears()
    {
        return s_OnButtonPressed != null && s_FindButton != null;
    }

    internal static bool TryPressTraumaShears(CharacterHealth health, int limbIndex)
    {
        if (health == null || limbIndex < 0)
        {
            return false;
        }

        if (!CanPressTraumaShears())
        {
            return false;
        }

        var entry = s_FindButton!.Invoke(null, ["traumashears"]);
        if (entry == null)
        {
            return false;
        }

        // ButtonsHUI.OnButtonPressed reads CharacterHealth.selectedLimbIndex, while
        // BHUI applies a treatment to the limb block that was clicked.
        var healthData = CharacterHealth.OpenHealthWindow ?? health;
        var previousSelectedLimbIndex = healthData.selectedLimbIndex;

        healthData.selectedLimbIndex = limbIndex;

        s_OnButtonPressed!.Invoke(null, [entry]);

        healthData.selectedLimbIndex = previousSelectedLimbIndex;

        return true;
    }

    public static void Clear()
    {
        NTInstance = null;
        s_OnButtonPressed = null;
        s_FindButton = null;
    }
}
