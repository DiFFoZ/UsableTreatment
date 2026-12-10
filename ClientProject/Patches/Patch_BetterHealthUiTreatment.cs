using Barotrauma;
using BetterHealthUI;
using HarmonyLib;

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

        if (!NeurotraumaRef.CanPressTraumaShears())
        {
            return;
        }

        int limbIndex = FindLimbIndex(selfHealth, limbType);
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

            var health = selfHealth;
            var index = limbIndex;
            button.OnClicked = (_, _) =>
            {
                if (!HasSurgeryKit())
                {
                    return false;
                }

                return NeurotraumaRef.TryPressTraumaShears(health, index);
            };
        }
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

        var normalized = NormalizeLimbType(limbType);
        foreach (var limb in limbs)
        {
            if (limb != null && NormalizeLimbType(limb.type) == normalized)
            {
                return limb.HealthIndex;
            }
        }

        return -1;
    }

    private static LimbType NormalizeLimbType(LimbType type)
    {
        return type switch
        {
            LimbType.Waist => LimbType.Torso,
            LimbType.LeftHand or LimbType.LeftForearm => LimbType.LeftArm,
            LimbType.RightHand or LimbType.RightForearm => LimbType.RightArm,
            LimbType.LeftFoot or LimbType.LeftThigh => LimbType.LeftLeg,
            LimbType.RightFoot or LimbType.RightThigh => LimbType.RightLeg,
            _ => type,
        };
    }
}
