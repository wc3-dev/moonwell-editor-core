using System.Text;
using MoonwellEditor.Files;
using MoonwellEditor.Objects;
using MoonwellEditor.Session;
using War3Net.Build.Environment;
using War3Net.Build.Extensions;
using War3Net.Build.Widget;
using War3Net.CodeAnalysis.Jass;
using MapInfo = War3Net.Build.Info.MapInfo;

namespace MoonwellEditor.MapTriggers.Tests;

/// <summary>
/// A copy of an install map, opened, whose placed things a test changes as the terrain tools do: by putting files into the
/// save before the script's part.
/// </summary>
internal sealed class EditedMap : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "MoonwellEditor.Tests", "maps", Guid.NewGuid().ToString("N"));
    private readonly Changes _changes = new();
    private readonly string _path;

    private EditedMap(string map)
    {
        Directory.CreateDirectory(_folder);
        _path = Path.Combine(_folder, Path.GetFileName(map));
        File.Copy(InstallMaps.PathOf(map), _path);
        File.SetAttributes(_path, FileAttributes.Normal);
        Map = Reopened();
    }

    /// <summary>The open map.</summary>
    public OpenMap Map { get; private set; }

    /// <summary>Whether its script is Lua.</summary>
    public bool Lua => ScriptName == "war3map.lua";

    /// <summary>Its script as it is on the disk, with plain line ends.</summary>
    public string Script => Encoding.UTF8.GetString(MapStore.Open(_path).Read(ScriptName)!).Replace("\r\n", "\n", StringComparison.Ordinal);

    private string ScriptName => MapStore.Open(_path).Read("war3map.lua") != null ? "war3map.lua" : "war3map.j";

    public static EditedMap Of(string map) => new(map);

    /// <summary>Changes the file on the disk from outside, and opens the map again.</summary>
    public void Rewrite(Func<string, string> change)
    {
        Map.Store.Write([(ScriptName, Encoding.UTF8.GetBytes(change(Encoding.UTF8.GetString(Map.Store.Read(ScriptName)!))))]);
        Map = Reopened();
    }

    public void Regions(Action<List<Region>> change) =>
        Change(MapRegions.FileName, r => r.ReadMapRegions(), (w, v) => w.Write(v), v => change(v.Regions));

    public void Cameras(Action<List<Camera>> change) =>
        Change(MapCameras.FileName, r => r.ReadMapCameras(), (w, v) => w.Write(v), v => change(v.Cameras));

    public void Info(Action<MapInfo> change) => Change(MapInfo.FileName, r => r.ReadMapInfo(), (w, v) => w.Write(v), change);

    public void Units(Action<List<UnitData>> change) =>
        Change(MapUnits.FileName, r => r.ReadMapUnits(), (w, v) => w.Write(v), v => change(v.Units));

    public void Doodads(Action<List<DoodadData>> change) =>
        Change(MapDoodads.FileName, r => r.ReadMapDoodads(), (w, v) => w.Write(v), v => change(v.Doodads));

    /// <summary>Saves, and gives the note; a JASS script it leaves must parse.</summary>
    public string Save()
    {
        var note = Map.Save().Note;
        if (!Lua)
        {
            JassSyntaxFactory.ParseCompilationUnit(Script);
        }

        return note;
    }

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, true);
        }
    }

    private OpenMap Reopened() => new(MapStore.Open(_path), map =>
        [new ObjectsPart(map, TestGame.Install), map.Strings, _changes, new TriggersPart(map, TestGame.Install)]);

    private void Change<T>(string file, Func<BinaryReader, T> read, Action<BinaryWriter, T> write, Action<T> change)
    {
        using var reader = new BinaryReader(new MemoryStream(_changes.Files.GetValueOrDefault(file) ?? Map.Read(file)!));
        var value = read(reader);
        change(value);
        using var bytes = new MemoryStream();
        using (var writer = new BinaryWriter(bytes, Encoding.UTF8, leaveOpen: true))
        {
            write(writer, value);
        }

        _changes.Files[file] = bytes.ToArray();
    }

    // The part of the terrain tools, as far as a save knows one: files with their bytes.
    private sealed class Changes : IMapPart
    {
        public Dictionary<string, byte[]> Files { get; } = [];

        public string Name => "changes";

        public IReadOnlyList<string> Problems => [];

        int IMapPart.Changes() => Files.Count;

        public void Write(SaveFiles save)
        {
            foreach (var (name, bytes) in Files)
            {
                save.Put(name, bytes);
            }
        }

        public void Saved()
        {
        }
    }
}
