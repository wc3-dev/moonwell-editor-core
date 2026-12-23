using MoonwellEditor.Files;
using MoonwellEditor.Files.Game;
using MoonwellEditor.MapScript;
using MoonwellEditor.Objects;
using MoonwellEditor.Session;

namespace MoonwellEditor.MapTriggers;

/// <summary>What a map's script takes from its objects, each looked up once.</summary>
internal sealed class ScriptObjects(ObjectsPart objects)
{
    private readonly Dictionary<(ObjectKind Kind, string Id), Dictionary<string, string>?> _values = [];

    /// <summary>The objects as the map had them before a save, for one that changes them.</summary>
    public static ScriptObjects Before(OpenMap map, GameData game, SaveFiles save)
    {
        var before = new OpenMap(new MapBefore(map.Store, save), opened => [new ObjectsPart(opened, game), opened.Strings]);
        return new ScriptObjects(before.Part<ObjectsPart>());
    }

    /// <summary>The script's sources: some map files with these objects.</summary>
    public ScriptSources With(Func<string, byte[]?> read) => new(
        read, Value, id => objects.Find(ObjectKind.Item, id) is { BaseId: not null });

    // An object's value of a field, at its first level. The field's first letter says whose it is.
    private string? Value(string id, string field)
    {
        var kind = field[0] switch
        {
            'b' => ObjectKind.Destructable,
            'i' => ObjectKind.Item,
            'u' => ObjectKind.Unit,
            _ => ObjectKind.Ability,
        };
        if (!_values.TryGetValue((kind, id), out var values))
        {
            _values[(kind, id)] = values = objects.Find(kind, id)?.Fields
                .Where(each => each.Level <= 1)
                .GroupBy(each => each.Id, StringComparer.Ordinal)
                .ToDictionary(each => each.Key, each => each.First().Value, StringComparer.Ordinal);
        }

        return values?.GetValueOrDefault(field);
    }

    // The map as its files were before a save.
    private sealed class MapBefore(IMapStore store, SaveFiles save) : IMapStore
    {
        public string Path => store.Path;

        public bool IsArchive => store.IsArchive;

        public byte[]? Read(string name) => save.Before(name);

        public string? WriteProblem(string name) => null;

        public string Stamp(string name) => "";

        public void Write(IReadOnlyList<(string Name, byte[]? Bytes)> files, string? stamp = null) => throw new NotSupportedException();
    }
}
