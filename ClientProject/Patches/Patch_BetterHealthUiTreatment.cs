using Barotrauma;
using BetterHealthUI;
using HarmonyLib;
using Neurotrauma;
using Neurotrauma.ClientSource;

namespace UsableTreatment.Patches;

internal static class Patch_BetterHealthUiTreatment
{
    [HarmonyPatch(typeof(BetterHealthUIMod.ExperimentalMenuStyle), nameof(BetterHealthUIMod.ExperimentalMenuStyle.FindTreatmentItem))]
    [HarmonyPrefix]
    private static bool FindTreatmentItem(ItemPrefab itemPrefab, ref Item __result)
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

    [HarmonyPatch(typeof(BetterHealthUIMod.ExperimentalMenuStyle), nameof(BetterHealthUIMod.ExperimentalMenuStyle.HasTreatmentInInventory))]
    [HarmonyPostfix]
    private static void HasTreatmentInInventory(Identifier treatment, ref bool __result)
    {
        if (__result || treatment != "traumashears")
        {
            return;
        }

        __result = HasSurgeryKit();
    }

    [HarmonyPatch(typeof(BetterHealthUIMod.ExperimentalMenuStyle), nameof(BetterHealthUIMod.ExperimentalMenuStyle.PopulateTreatmentList))]
    [HarmonyPostfix]
    private static void PopulateTreatmentList(GUIListBox listBox, CharacterHealth selfHealth, LimbType limbType)
    {
        if (listBox?.Content == null || selfHealth == null || !HasSurgeryKit())
        {
            return;
        }

        var traumashears = ButtonData.Find("traumashears");
        if (traumashears == null)
        {
            return;
        }

        var limbIndex = FindLimbIndex(selfHealth, limbType);
        if (limbIndex < 0)
        {
            return;
        }

        foreach (var component in listBox.Content.GetAllChildren())
        {
            if (component.UserData is not ItemPrefab prefab || prefab.Identifier != "traumashears")
            {
                continue;
            }

            var button = component.GetChild<GUIButton>();
            if (button == null)
            {
                continue;
            }

            button.OnClicked = (_, _) =>
            {
                if (!HasSurgeryKit())
                {
                    return false;
                }

                var previousSelectedLimbIndex = selfHealth.selectedLimbIndex; 
                selfHealth.selectedLimbIndex = limbIndex;

                ButtonsHUI.OnButtonPressed(traumashears);

                selfHealth.selectedLimbIndex = previousSelectedLimbIndex;

                return true;
            };

            break;
        }
    }

    [HarmonyPatch(typeof(BetterHealthUIMod.ExperimentalMenuStyle), nameof(BetterHealthUIMod.ExperimentalMenuStyle.PopulateAfflictionList))]
    [HarmonyPrefix]
    public static void SortAfflictionsBeforePopulate(List<Affliction> afflictions)
    {
        // todo: move patch to the sort?
        // needs testing with combined list

        afflictions.Sort(AfflictionComparison.Instance);
    }

    private static bool HasSurgeryKit()
    {
        return Character.Controlled?.Inventory?.FindItemByIdentifier("surgerykit".ToIdentifier(), recursive: true) != null;
    }

    private static int FindLimbIndex(CharacterHealth health, LimbType limbType)
    {
        var limbs = health.Character?.AnimController?.Limbs;
        if (limbs == null)
        {
            return -1;
        }

        var normalized = HF.NormalizeLimbType(limbType);
        foreach (var limb in limbs)
        {
            if (limb != null && HF.NormalizeLimbType(limb.type) == normalized)
            {
                return limb.HealthIndex;
            }
        }

        return -1;
    }
}
