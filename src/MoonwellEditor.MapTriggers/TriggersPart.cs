using MoonwellEditor.Files;
using MoonwellEditor.Files.Game;
using MoonwellEditor.MapScript;
using MoonwellEditor.Objects;
using MoonwellEditor.Session;
using War3Net.Build.Extensions;
using MapInfo = War3Net.Build.Info.MapInfo;

namespace MoonwellEditor.MapTriggers;

/// <summary>
/// The open map's script. World Editor makes what is placed on a map in its script, so a save that changed what the script is
/// made from writes those parts of it again. It comes after the parts that put those files.
/// </summary>
/// <param name="map">The open map, which has its objects.</param>
/// <param name="game">The game's standard data.</param>
public sealed class TriggersPart(OpenMap map, GameData game) : IMapPart
{
    /// <inheritdoc/>
    public string Name => "triggers";

    /// <inheritdoc/>
    public IReadOnlyList<string> Problems => [];

    /// <inheritdoc/>
    public int Changes() => 0;

    /// <inheritdoc/>
    public void Write(SaveFiles save)
    {
        var changed = PlacedScript.SourceFiles.Where(save.Changed).ToHashSet(StringComparer.Ordinal);
        if (changed.Count == 0)
        {
            return;
        }

        // A map with no script (a Moonwell project's) gets it from its build, which makes it from the map's files.
        if (ScriptOf(save, out var problem) is not { } script)
        {
            if (problem != null)
            {
                save.Note(problem);
            }

            return;
        }

        var objects = new ScriptObjects(map.Part<ObjectsPart>());
        var before = PlacedScript.ObjectFiles.Any(changed.Contains) ? ScriptObjects.Before(map, game, save) : objects;
        var change = PlacedScript.Write(script.Text, before.With(save.Before), objects.With(save.Read), changed);
        foreach (var note in change.Notes)
        {
            save.Note(note);
        }

        if (change.Text is { } written)
        {
            save.PutAhead(script.Name, ScriptFile.BytesOf(written));
        }
    }

    /// <inheritdoc/>
    public void Saved()
    {
    }

    // The map's script as the save has it so far; null when it has none, or with a problem when it cannot be written.
    private (string Name, string Text)? ScriptOf(SaveFiles save, out string? problem)
    {
        problem = null;
        try
        {
            if (save.Read(MapInfo.FileName) is not { } bytes)
            {
                return null;
            }

            using var reader = new BinaryReader(new MemoryStream(bytes));
            var name = ScriptFile.Find(reader.ReadMapInfo().ScriptLanguage, map.Store.IsArchive, save.Read);
            if (name == null)
            {
                return null;
            }

            problem = map.Store.WriteProblem(name);
            var text = ScriptFile.TextOf(save.Read(name)!);
            if (text == null)
            {
                problem ??= Texts.Get("script.encoding", ("name", name));
            }

            return problem == null ? (name, text!) : null;
        }
        catch (Exception exception) when (exception is InvalidDataException or EndOfStreamException or ArgumentException)
        {
            // War3Net cannot read the info file.
            problem = Texts.Get("script.failed", ("reason", exception.Message));
            return null;
        }
    }
}
