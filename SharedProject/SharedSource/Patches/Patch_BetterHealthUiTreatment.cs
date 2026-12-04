using Barotrauma;

namespace UsableTreatment.Patches;

internal static class Patch_BetterHealthUiTreatment
{
    // todo: replace Func by checking the item id before, so we won't do id check every time
    public static void RequireApplicableCondition(Item it, ref bool __result)
    {
        if (!__result || it.Prefab.Identifier != "gelipack")
        {
            return;
        }

        __result = it.Condition >= 35f;
    }
}
