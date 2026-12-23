using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using MoonwellEditor.Files;
using MoonwellEditor.MapScript;
using War3Net.Build.Info;
using Xunit.Abstractions;

namespace MoonwellEditor.Triggers.Tests;

/// <summary>What is written for the triggers of the install's maps, compared with the scripts World Editor wrote for them.</summary>
public sealed partial class InstallTriggerScriptsTests(ITestOutputHelper output)
{
    // Skibi's Castle TD has an action with hidden children left from a function it was changed from: World Editor writes a
    // helper for them that nothing uses.
    [InstallFact]
    public void A_jass_map_that_was_not_edited_gets_its_own_script_back()
    {
        var (maps, differ) = Compare(InstallMaps.All.Select(map => (map, InstallMaps.Open(map))), ScriptLanguage.Jass, script =>
        {
            // World Editor's versions differ in spaces inside parentheses, in blank lines and in the empty lines of a
            // trigger's comment, and an older one has no unused local in InitGlobals.
            script = TrailingSpaces().Replace(script, "\n").Trim();
            script = script.Replace("nothing\n    local integer i = 0\n    set udg_", "nothing\n    set udg_", StringComparison.Ordinal);
            script = BlankLines().Replace(EmptyComments().Replace(script, ""), "\n\n");
            return BeforeClose().Replace(AfterOpen().Replace(script, "("), ")");
        });

        Assert.True(maps > 200);
        Assert.Equal(["Maps/FrozenThrone/Scenario/(10)Skibi'sCastleTD.w3x"], differ);
    }

    // The install's Lua maps use few of the functions. A folder named by MOONWELL_LUA_MAPS has more to compare: maps with many
    // triggers, saved as Lua by World Editor.
    [InstallFact]
    public void A_lua_map_that_was_not_edited_gets_its_own_script_back()
    {
        var more = Environment.GetEnvironmentVariable("MOONWELL_LUA_MAPS") is { Length: > 0 } folder
            ? Directory.GetFiles(folder, "*.w3?").Select(file => (file, MapStore.Open(file)))
            : [];

        // Some community maps' Lua has its functions indented; what is written has World Editor's form of today.
        var (maps, differ) = Compare(
            InstallMaps.All.Select(map => (map, InstallMaps.Open(map))).Concat(more),
            ScriptLanguage.Lua,
            script => script.Contains("\nfunction main()\n    ", StringComparison.Ordinal) ? Indents().Replace(script, "") : script);

        Assert.True(maps >= 49);
        Assert.Empty(differ);
    }

    private (int Maps, IReadOnlyList<string> Differ) Compare(
        IEnumerable<(string Name, IMapStore Store)> maps, ScriptLanguage language, Func<string, string> normal)
    {
        var compared = 0;
        var differ = new ConcurrentBag<string>();
        Parallel.ForEach(maps, map =>
        {
            var trial = new Trial(map.Store);
            if (trial.Info.ScriptLanguage != language || ScriptFile.Find(language, archive: true, map.Store.Read) == null)
            {
                return;
            }

            Interlocked.Increment(ref compared);
            var (script, problem) = trial.WriteScript();
            var (left, right) = (Lines(trial.Script), Lines(script));
            if (problem != null || !left.SequenceEqual(right))
            {
                differ.Add(map.Name);
                var line = left.Zip(right).TakeWhile(pair => pair.First == pair.Second).Count();
                output.WriteLine($"{map.Name}: {problem ?? $"line {line}"}");
                output.WriteLine("    World Editor: " + string.Join(" ~ ", left.Skip(Math.Max(0, line - 3)).Take(7)));
                output.WriteLine("    written:      " + string.Join(" ~ ", right.Skip(Math.Max(0, line - 3)).Take(7)));
            }
        });
        return (compared, [.. differ]);

        string[] Lines(string script) => normal(script.Replace("\r\n", "\n", StringComparison.Ordinal)).Split('\n');
    }

    [GeneratedRegex(@"[ \t]+\n")]
    private static partial Regex TrailingSpaces();

    [GeneratedRegex(@"\n//(?=\n)")]
    private static partial Regex EmptyComments();

    [GeneratedRegex(@"\n{3,}")]
    private static partial Regex BlankLines();

    [GeneratedRegex(@"\([ ]+")]
    private static partial Regex AfterOpen();

    [GeneratedRegex(@"[ ]+\)")]
    private static partial Regex BeforeClose();

    [GeneratedRegex(@"(?m)^[ \t]+")]
    private static partial Regex Indents();
}
