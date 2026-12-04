using Barotrauma.LuaCs;
using HarmonyLib;

namespace UsableTreatment.Patches;

[HarmonyPatch(typeof(EventService), nameof(EventService.Reset))]
internal static class Patch_EventService
{
    [HarmonyPatch]
    [HarmonyPostfix]
    private static void SubscribeAfterReset()
    {
        LuaCsEvents.SubscribeAfterReset();
    }
}
