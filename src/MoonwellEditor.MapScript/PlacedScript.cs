using System.Globalization;
using System.Text.RegularExpressions;
using MoonwellEditor.Files;
using War3Net.Build.Environment;
using War3Net.Build.Info;
using War3Net.Build.Widget;
using War3Net.Common.Extensions;

namespace MoonwellEditor.MapScript;

/// <summary>What the triggers a save writes use of what World Editor makes in the script.</summary>
/// <param name="Placed">The placed things they name (<c>gg_unit_hfoo_0001</c>): only those have a variable.</param>
/// <param name="All">Every name of World Editor's they use, in the map's own code too.</param>
public sealed record TriggerUse(IReadOnlySet<string> Placed, IReadOnlySet<string> All);

/// <summary>What a save does to a script for what is placed on the map.</summary>
/// <param name="Text">The script; null when it stays as it is.</param>
/// <param name="Notes">For the user: why a part that should have changed was left as it is.</param>
/// <param name="Missing">The placed things the triggers name that the script does not make.</param>
public sealed record PlacedChange(string? Text, IReadOnlyList<string> Notes, IReadOnlyList<string> Missing);

/// <summary>
/// The parts of a map's script that World Editor makes from the map's files: placed units and items
/// (<c>war3mapUnits.doo</c>), destructables (<c>war3map.doo</c>), regions (<c>war3map.w3r</c>), cameras (<c>war3map.w3c</c>)
/// and, from <c>war3map.w3i</c>, the camera bounds, start locations, random groups, item tables and the tileset's light and
/// sounds. The game makes doodads from <c>war3map.doo</c> itself.
/// </summary>
/// <remarks>
/// Only these are written again, as World Editor writes them; the rest of the script stays as it is. A part is written only
/// when what would be written for the files as they were is what the script has, so one that was changed by hand, or that an
/// unknown World Editor wrote, is left alone.
/// </remarks>
public static partial class PlacedScript
{
    /// <summary>
    /// The object files the parts take values from: units and their abilities, items and destructables. The script has a unit's
    /// team colour, for one, so it changes with that.
    /// </summary>
    public static IReadOnlyList<string> ObjectFiles { get; } =
    [
        "war3map.w3u", "war3mapSkin.w3u", "war3map.w3a", "war3mapSkin.w3a", "war3map.w3t", "war3mapSkin.w3t", "war3map.w3b", "war3mapSkin.w3b",
    ];

    /// <summary>The map's files the parts are made from.</summary>
    public static IReadOnlyList<string> SourceFiles { get; } =
    [
        MapUnits.FileName, MapDoodads.FileName, MapRegions.FileName, MapCameras.FileName, MapInfo.FileName, MapEnvironment.FileName,
        .. ObjectFiles,
    ];

    /// <summary>
    /// The script <paramref name="script"/>, made from <paramref name="before"/>, with each part that
    /// <paramref name="after"/> changes written again.
    /// </summary>
    /// <param name="script">The script; its line ends are kept.</param>
    /// <param name="before">What the script was made from.</param>
    /// <param name="after">The same as it is saved.</param>
    /// <param name="changed">The names of the files the save writes.</param>
    /// <param name="triggers">What the triggers use, when the save writes them again; null when the script's stay.</param>
    public static PlacedChange Write(
        string script, ScriptSources before, ScriptSources after, IReadOnlySet<string> changed, TriggerUse? triggers = null)
    {
        var was = new PlacedFiles(before);
        var now = new PlacedFiles(after);
        Script old;
        try
        {
            old = new Script(script, now.Lua);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            return new PlacedChange(null, [Texts.Get("script.failed", ("reason", exception.Message))], []);
        }

        var names = DeclaredThings(old);
        var all = names.Union(triggers?.Placed ?? new HashSet<string>()).ToHashSet(StringComparer.Ordinal);
        var notes = new List<string>();
        var changes = new List<Change>();
        foreach (var part in PlacedPart.All)
        {
            var newFiles = part.Files.Any(changed.Contains);
            if (!newFiles && !all.Except(names).Any(part.Makes))
            {
                continue;
            }

            try
            {
                var have = part.Cut(old);
                var made = part.Write(was, part.NamesIn(old, names));
                var written = part.Write(now, all);
                if (have.Same(written) || (made.Same(written) && !part.AlwaysFollows(changed)))
                {
                    // The script has it already, or nothing in the script comes from what changed.
                }
                else if (have.Same(made))
                {
                    changes.Add(new Change(part, made, written));
                }
                else if (newFiles)
                {
                    notes.Add(NotOurs(part));
                }
            }
            catch (Exception exception) when (exception is not OutOfMemoryException)
            {
                notes.Add(Texts.Get("script.partFailed", ("part", part.Title), ("reason", exception.Message)));
            }
        }

        var result = Apply(old, changes, triggers, notes);
        var missing = triggers == null ? [] : Declare(result, triggers.Placed, now, all);
        return new PlacedChange(result.Lines.SequenceEqual(old.Lines) ? null : result.ToString(), notes, missing);
    }

    /// <summary>
    /// For tests: a part written for the files although nothing changed. Whether the files or the script have anything of it,
    /// where the script first differs from what is written (null when it does not), and the script with the part put in, to
    /// compare byte for byte (null when it differs or cannot be put in).
    /// </summary>
    internal static (bool Any, string? Difference, string? Text) Rewrite(string text, ScriptSources sources, PlacedPart part)
    {
        var files = new PlacedFiles(sources);
        var script = new Script(text, files.Lua);
        var have = part.Cut(script);
        var written = part.Write(files, part.NamesIn(script, DeclaredThings(script)));
        var difference = have.Difference(written);
        return (have.Any || written.Any, difference, difference == null && part.Put(script, written) ? script.ToString() : null);
    }

    // What a part's change can take from the script while something uses it: variables and functions that drop items.
    [GeneratedRegex(@"(?<!\w)(?:gg_(?:rct|cam|rg|dest)_\w+|(?:ItemTable|Doodad)\d+_DropItems)")]
    private static partial Regex Taken();

    [GeneratedRegex(@"^\s*(?:unit|item|destructable)\s+(gg_(?:unit|item|dest)_.{4}_\d{4,})\s*=\s*null\s*$")]
    private static partial Regex JassThing();

    [GeneratedRegex(@"^(gg_(?:unit|item|dest)_.{4}_\d{4,}) = nil$")]
    private static partial Regex LuaThing();

    // A native that makes a unit or an item, with its type and place.
    [GeneratedRegex(@"\((?:p, )?\s*(?:FourCC\(""|')(?<id>.{4})(?:""\)|'), (?<x>-?\d+(?:\.\d+)?), (?<y>-?\d+(?:\.\d+)?)")]
    private static partial Regex Made();

    private static string NotOurs(PlacedPart part) => Texts.Get("script.partCut", ("part", part.Title));

    // The placed things the script has variables for.
    private static HashSet<string> DeclaredThings(Script script) => script.Lines
        .Take(script.GlobalsEnd)
        .Select(line => (script.Lua ? LuaThing() : JassThing()).Match(line))
        .Where(match => match.Success)
        .Select(match => match.Groups[1].Value)
        .ToHashSet(StringComparer.Ordinal);

    // The script with the changes in it. One that cannot be put in is left out, and so is one that would leave the script
    // using a name nothing declares.
    private static Script Apply(Script old, List<Change> changes, TriggerUse? triggers, List<string> notes)
    {
        while (true)
        {
            var script = old.Copy();
            var failed = changes.FindIndex(change => !change.Part.Put(script, change.Written));
            if (failed >= 0)
            {
                notes.Add(NotOurs(changes[failed].Part));
                changes.RemoveAt(failed);
                continue;
            }

            var (blamed, name) = Undeclared(script, changes, triggers);
            if (blamed < 0)
            {
                return script;
            }

            notes.Add(Texts.Get("script.partUsed", ("part", changes[blamed].Part.Title), ("name", name)));
            changes.RemoveAt(blamed);
        }
    }

    // A change to leave out, and the name it is for: one that takes a name the script still uses, or uses a name whose own
    // part was not written.
    private static (int Change, string Name) Undeclared(Script script, List<Change> changes, TriggerUse? triggers)
    {
        if (changes.Count == 0)
        {
            return (-1, "");
        }

        var declared = new HashSet<string>(StringComparer.Ordinal);
        var used = new HashSet<string>(StringComparer.Ordinal);
        var globals = script.GlobalsEnd;

        // A save of the triggers writes them again, so what the ones in the script use counts for nothing.
        var again = triggers != null && script.TriggerPlaces() is var (custom, code) ? new[] { custom, code } : [];
        for (var i = 0; i < script.Lines.Count; i++)
        {
            var declares = i < globals || Script.IsFunction(script.Lines[i]);
            if (declares || !again.Any(range => i >= range.From && i < range.To))
            {
                foreach (var name in TakenIn(script.Lines[i]))
                {
                    (declares ? declared : used).Add(name);
                }
            }
        }

        used.UnionWith((triggers?.All ?? new HashSet<string>()).SelectMany(TakenIn));
        foreach (var name in used.Except(declared).Order(StringComparer.Ordinal))
        {
            var takes = changes.FindIndex(change => Has(change.Made.Declarations, name) && !Has(change.Written.Declarations, name));
            var blamed = takes >= 0 ? takes : changes.FindIndex(change => Has(change.Written.All, name));
            if (blamed >= 0)
            {
                return (blamed, name);
            }
        }

        return (-1, "");
    }

    private static IEnumerable<string> TakenIn(string line) => Taken().Matches(line).Select(match => match.Value);

    private static bool Has(IEnumerable<string> lines, string name) => lines.Any(line => TakenIn(line).Contains(name));

    // World Editor makes a variable for a placed thing only when a trigger names it. Declares those the script does not have
    // yet, and gives those it cannot. The part for the units and items has set theirs where they are made; where the script's
    // is not World Editor's, each is set in the line that makes it, or in one after that.
    private static List<string> Declare(Script script, IReadOnlySet<string> named, PlacedFiles files, IReadOnlySet<string> all)
    {
        var missing = new List<string>();
        foreach (var name in named.Except(DeclaredThings(script)).Order(StringComparer.Ordinal).ToList())
        {
            var kind = UnitsPart.KindOf(name);
            if (kind == null || !(IsSet(script, name) || SetWhereMade(script, name, files))
                || !script.AddVariable(
                    kind,
                    ScriptLines.Variables(files, kind == UnitsPart.UnitKind ? "unit" : "item", [name])[0],
                    Before(name, files, all)))
            {
                missing.Add(name);
            }
        }

        return missing;
    }

    private static bool IsSet(Script script, string name) => script.Lines.Exists(line =>
        line.TrimStart().StartsWith(script.Lua ? $"{name} = " : $"set {name} = ", StringComparison.Ordinal)
        && !line.EndsWith(" = nil", StringComparison.Ordinal));

    // The variables come in the order of the file.
    private static HashSet<string> Before(string name, PlacedFiles files, IReadOnlySet<string> all) => files.Units
        .Select(UnitsPart.NameOf)
        .TakeWhile(each => each != name)
        .Where(all.Contains)
        .ToHashSet(StringComparer.Ordinal);

    // Finds the line that makes a placed unit or item, by its type and place, and sets the thing's variable there.
    private static bool SetWhereMade(Script script, string name, PlacedFiles files)
    {
        if (files.Units.FirstOrDefault(each => UnitsPart.NameOf(each) == name) is not { } placed)
        {
            return false;
        }

        var (type, set) = (placed.TypeId.ToRawcode(), script.Lua ? "" : "set ");
        for (var i = 0; i < script.Lines.Count; i++)
        {
            var line = script.Lines[i];
            var match = Made().Match(line);
            if (!match.Success || match.Groups["id"].Value != type
                || !Near(match.Groups["x"], placed.Position.X) || !Near(match.Groups["y"], placed.Position.Y))
            {
                continue;
            }

            var text = line.TrimStart();
            var indent = line[..^text.Length];
            if (UnitsPart.KindOf(name) == UnitsPart.UnitKind)
            {
                if (!text.StartsWith($"{set}u = ", StringComparison.Ordinal))
                {
                    continue;
                }

                script.Lines.Insert(i + 1, $"{indent}{set}{name} = u");
                return true;
            }

            // An item is made into nothing, or by World Editor 2.0 and later into i, which gets its colour in the next line.
            if (text.StartsWith($"{set}i = ", StringComparison.Ordinal))
            {
                script.Lines.Insert(i + 1, $"{indent}{set}{name} = i");
                return true;
            }

            if (script.Lua ? !text.Contains(" = ", StringComparison.Ordinal) : text.StartsWith("call ", StringComparison.Ordinal))
            {
                script.Lines[i] = $"{indent}{set}{name} = {(script.Lua ? text : text["call ".Length..])}";
                return true;
            }
        }

        return false;
    }

    private static bool Near(Group text, float value) =>
        double.TryParse(text.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && Math.Abs(number - value) < 0.06;

    // A part to write: as the script has it, and as it is to be.
    private sealed record Change(PlacedPart Part, Content Made, Content Written);
}
