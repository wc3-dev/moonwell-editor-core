using MoonwellEditor.Files;
using War3Net.Build.Info;
using War3Net.Build.Providers;
using War3Net.CodeAnalysis;
using War3Net.CodeAnalysis.Jass;
using War3Net.CodeAnalysis.Jass.Extensions;

namespace MoonwellEditor.MapScript;

/// <summary>The random groups of <c>war3map.w3i</c>: an array for each, which <c>InitRandomGroups</c> fills.</summary>
internal sealed class RandomGroupsPart : PlacedPart
{
    public override string Title => Texts.Get("script.part.randomGroups");

    public override IReadOnlyList<string> Files => [MapInfo.FileName];

    protected override IReadOnlyList<Section> Sections => [Section.RandomGroups];

    protected override IReadOnlyList<string> Calls => ["InitRandomGroups"];

    protected override string Kind => "gg_rg_";

    /// <summary>A group's array: World Editor numbers a group by its place in the map's list, not by the group's own number.</summary>
    public static string ArrayOf(int place) => $"gg_rg_{place:D3}";

    public override Content Write(PlacedFiles files, IReadOnlySet<string> names)
    {
        if (files.Info.RandomUnitTables is not { Count: > 0 } groups)
        {
            return new Content();
        }

        return new Content
        {
            // World Editor does not align these.
            Variables = [.. groups.Select((_, place) => files.Lua
                ? $"{ArrayOf(place)} = {JassToLua.NewArray("integer")}"
                : $"    integer array {ArrayOf(place)}")],
            Calls = Calls,
        }.With(Section.RandomGroups, ScriptLines.Functions(files, writer =>
        {
            writer.WriteFunction("InitRandomGroups");
            writer.WriteLocal(JassKeyword.Integer, "curset");
            writer.WriteLine();
            for (var place = 0; place < groups.Count; place++)
            {
                Group(writer, groups[place], place);
            }

            writer.EndFunction();
            writer.WriteLine();
        }));
    }

    private static void Group(IndentedTextWriter writer, RandomUnitTable group, int place)
    {
        void Set(int position, string unit) => writer.WriteSet($"{ArrayOf(place)}[{position}]", unit);

        writer.WriteComment($"Group {place} - {group.Name}");
        writer.WriteCall("RandomDistReset");
        for (var set = 0; set < group.UnitSets.Count; set++)
        {
            writer.WriteCall("RandomDistAddItem", JassLiteral.Int(set), JassLiteral.Int(group.UnitSets[set].Chance));
        }

        writer.WriteSet("curset", JassExpression.InvokeSpaced("RandomDistChoose"));
        writer.WriteLine();
        for (var set = 0; set < group.UnitSets.Count; set++)
        {
            if (set == 0)
            {
                writer.WriteIf("(curset == 0)");
            }
            else
            {
                writer.WriteElseIf($"(curset == {set})");
            }

            for (var position = 0; position < group.Types.Count; position++)
            {
                var id = group.UnitSets[set].UnitIds[position];
                Set(position, RandomUnitProvider.IsRandomUnit(id, out var level)
                    ? JassExpression.InvokeSpaced("ChooseRandomCreep", JassLiteral.Int(level))
                    : id == 0 ? "-1" : JassLiteral.FourCC(id));
            }
        }

        writer.WriteElse();
        for (var position = 0; position < group.Types.Count; position++)
        {
            Set(position, "-1");
        }

        writer.WriteEndIf();
        writer.WriteLine();
    }
}

/// <summary>The item tables of <c>war3map.w3i</c>, each a function that drops its items.</summary>
internal sealed class ItemTablesPart : PlacedPart
{
    public override string Title => Texts.Get("script.part.itemTables");

    public override IReadOnlyList<string> Files => [MapInfo.FileName];

    protected override IReadOnlyList<Section> Sections => [Section.MapItemTables];

    public override Content Write(PlacedFiles files, IReadOnlySet<string> names)
    {
        if (files.Info.RandomItemTables is not { Count: > 0 } tables)
        {
            return new Content();
        }

        return new Content().With(Section.MapItemTables, ScriptLines.Functions(files, writer =>
        {
            foreach (var table in tables)
            {
                ItemDrops.Write(writer, files, ItemDrops.OfTable(table.Index), table.ItemSets);
                writer.WriteLine();
            }

            writer.WriteLine();
        }));
    }
}
