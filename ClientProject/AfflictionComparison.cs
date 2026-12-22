using Barotrauma;
using BetterHealthUI;

namespace UsableTreatment;

internal class AfflictionComparison : IComparer<Affliction>
{
    internal static AfflictionComparison Instance { get; } = new();

    // https://github.com/LukakoE00/Neurotrauma-CS/blob/main/SharedProject/SharedSource/Components/Items/ItemData.cs#L1478

    private static readonly Dictionary<string, int> s_NameOrderIndex = new()
    {
        ["surgeryincision"] = 1,
        ["retractedskin"] = 1,
        ["clampedbleeding"] = 1,
        ["caviclean"] = 0,
        ["sawedbones"] = 0,
        ["drilledbones"] = 0,
    };

    public int Compare(Affliction? x, Affliction? y)
    {
        if (x == y)
        {
            return 0;
        }

        if (x == null)
        {
            return 1;
        }

        if (y == null)
        {
            return -1;
        }

        var a = s_NameOrderIndex.TryGetValue(x.Prefab.Identifier.ToString(), out var ra) ? ra : int.MaxValue;
        var b = s_NameOrderIndex.TryGetValue(y.Prefab.Identifier.ToString(), out var rb) ? rb : int.MaxValue;
        var priority = a.CompareTo(b);

        if (priority != 0)
        {
            return priority;
        }

        return BetterHealthUIMod.ExperimentalMenuStyle.AfflictionStrengthComparer(x, y);
    }
}
