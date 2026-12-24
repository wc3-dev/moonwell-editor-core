using War3Net.Build.Common;
using War3Net.Build.Info;
using War3Net.Build.Providers;
using War3Net.Build.Widget;
using War3Net.CodeAnalysis;
using War3Net.CodeAnalysis.Jass;
using War3Net.CodeAnalysis.Jass.Extensions;

namespace MoonwellEditor.MapScript;

/// <summary>
/// The functions that drop items when something dies: one for each item table of the map, and one for each unit or
/// destructable with items of its own.
/// </summary>
internal static class ItemDrops
{
    /// <summary>The function of one of the map's item tables.</summary>
    public static string OfTable(int table) => $"ItemTable{table:D6}_DropItems";

    /// <summary>The function for a unit or destructable, by its place in its file.</summary>
    public static string Of(WidgetData thing, int place) => thing switch
    {
        { MapItemTableId: not -1 } => OfTable(thing.MapItemTableId),
        UnitData => $"Unit{place:D6}_DropItems",
        _ => $"Doodad{place:D6}_DropItems",
    };

    /// <summary>Whether a unit or destructable has items of its own to drop.</summary>
    public static bool HasOwn(WidgetData thing) => thing.ItemTableSets.Any(set => set.Items.Count > 0);

    /// <summary>Whether a unit or destructable drops items, its own or a table's.</summary>
    public static bool Any(WidgetData thing) => thing.MapItemTableId != -1 || HasOwn(thing);

    /// <summary>Writes a function that drops one item of each set.</summary>
    public static void Write(IndentedTextWriter writer, PlacedFiles files, string function, IEnumerable<RandomItemSet> sets)
    {
        writer.WriteFunction(function);
        writer.WriteAlignedLocal("widget", "trigWidget", JassKeyword.Null);
        writer.WriteAlignedLocal("unit", "trigUnit", JassKeyword.Null);
        writer.WriteAlignedLocal(JassKeyword.Integer, "itemID", "0");
        writer.WriteAlignedLocal(JassKeyword.Boolean, "canDrop", JassKeyword.True);
        writer.WriteLine();
        writer.WriteSet("trigWidget", "bj_lastDyingWidget");
        writer.WriteIf("(trigWidget == null)");
        writer.WriteSet("trigUnit", "GetTriggerUnit()");
        writer.WriteEndIf();
        writer.WriteLine();
        writer.WriteIf("(trigUnit != null)");
        writer.WriteSet("canDrop", "not IsUnitHidden(trigUnit)");
        writer.WriteIf("(canDrop and GetChangingUnit() != null)");
        writer.WriteSet("canDrop", "(GetChangingUnitPrevOwner() == Player(PLAYER_NEUTRAL_AGGRESSIVE))");
        writer.WriteEndIf();
        writer.WriteEndIf();
        writer.WriteLine();
        writer.WriteIf("(canDrop)");
        foreach (var (set, number) in sets.Select((set, number) => (set, number)))
        {
            writer.WriteComment($"Item set {number}");

            // An item set's empty slot drops nothing.
            Distribute(writer, set.Items.Select(item => (item.ItemId == 0 ? "-1" : Item(files, item.ItemId), item.Chance)));
            writer.WriteSet("itemID", JassExpression.InvokeSpaced("RandomDistChoose"));
            writer.WriteIf("(trigUnit != null)");
            writer.WriteCall("UnitDropItem", "trigUnit", "itemID");
            writer.WriteElse();
            writer.WriteCall("WidgetDropItem", "trigWidget", "itemID");
            writer.WriteEndIf();
            writer.WriteLine();
        }

        writer.WriteEndIf();
        writer.WriteLine();
        writer.WriteSet("bj_lastDyingWidget", JassKeyword.Null);
        writer.WriteCallCompact("DestroyTrigger", JassExpression.Invoke("GetTriggeringTrigger"));
        writer.EndFunction();
    }

    /// <summary>Writes the chances that one of some things is chosen; what is left of 100 is for none.</summary>
    public static void Distribute(IndentedTextWriter writer, IEnumerable<(string Thing, int Chance)> chances)
    {
        writer.WriteCall("RandomDistReset");
        var left = 100;
        foreach (var (thing, chance) in chances)
        {
            writer.WriteCall("RandomDistAddItem", thing, JassLiteral.Int(chance));
            left -= chance;
        }

        if (left > 0)
        {
            writer.WriteCall("RandomDistAddItem", "-1", JassLiteral.Int(left));
        }
    }

    /// <summary>An item's id, or the choice of a random one where the id stands for that.</summary>
    public static string Item(PlacedFiles files, int id) =>
        RandomItemProvider.IsRandomItem(id, out var itemClass, out var level) ? Random(files, itemClass, level) : JassLiteral.FourCC(id);

    /// <summary>
    /// The choice of a random item of a class and level; by the level alone on a map that does without the classes. World Editor
    /// 2.0.4 and later also name the kind of equipment and the tag it can have, any here.
    /// </summary>
    public static string Random(PlacedFiles files, ItemClass itemClass, int level)
    {
        if (!files.Info.MapFlags.HasFlag(MapFlags.UseItemClassificationSystem))
        {
            return JassExpression.InvokeSpaced("ChooseRandomItem", JassLiteral.Int(level));
        }

        var (type, number) = ("ITEM_TYPE_" + itemClass.ToString().ToUpperInvariant(), JassLiteral.Int(level));
        return files.FiltersItems
            ? JassExpression.InvokeSpaced("ChooseRandomItemExWithFilter", type, number, "EQUIPMENT_TYPE_ANY", "ITEMTAG_TYPE_ANY")
            : JassExpression.InvokeSpaced("ChooseRandomItemEx", type, number);
    }
}
