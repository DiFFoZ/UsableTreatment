using Barotrauma;

namespace UsableTreatment.Patches;

internal static class Patch_BetterHealthUiTreatment
{
    public static bool RequireApplicableCondition(ItemPrefab itemPrefab, ref Item __result)
    {
        if (itemPrefab == null || itemPrefab.Identifier != "gelipack")
        {
            return true;
        }

        __result = Character.Controlled?.Inventory?.FindItem(
            it => it.Prefab == itemPrefab && it.Condition >= 35f,
            recursive: true)!;
        return false;
    }
}
