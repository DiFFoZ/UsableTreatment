using Barotrauma.LuaCs;
using HarmonyLib;
using Microsoft.Xna.Framework;
using UsableTreatment.Patches;

namespace UsableTreatment;

public class UsableTreatmentPlugin : IAssemblyPlugin
{
    public static UsableTreatmentPlugin Instance { get; private set; } = null!;

    public ILoggerService LoggerService { get; set; } = null!;

    private Harmony? m_Harmony;

    public void Initialize()
    {
        Instance = this;

        m_Harmony = new Harmony(nameof(UsableTreatmentPlugin));
        m_Harmony.PatchAll(typeof(Patch_BetterHealthUiTreatment));

        LoggerService.Log($"[{nameof(UsableTreatmentPlugin)}] Plugin loaded", Color.Lime);
    }

    public void OnLoadCompleted() { }

    public void PreInitPatching() { }

    public void Dispose()
    {
        m_Harmony?.UnpatchSelf();
        m_Harmony = null;

        Instance = null!;

        LoggerService.Log($"[{nameof(UsableTreatmentPlugin)}] Plugin unloaded", Color.Red);
    }
}
