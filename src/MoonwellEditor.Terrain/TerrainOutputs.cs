using System.Text;
using MoonwellEditor.Session;
using War3Net.Build.Environment;
using War3Net.Build.Extensions;
using War3Net.Build.Widget;
using MapInfo = War3Net.Build.Info.MapInfo;

namespace MoonwellEditor.Terrain;

/// <summary>
/// The files the terrain is saved in: what the map has of each, and what each holds as the terrain is now. War3Net writes every
/// file it reads back to the same bytes (tried on the 273 maps of the install, 3.0.1), so one that differs was edited.
/// </summary>
/// <param name="files">The map's files as they were read.</param>
/// <param name="state">The terrain.</param>
internal sealed class TerrainOutputs(TerrainFiles files, TerrainState state)
{
    private readonly Dictionary<string, byte[]?> _disk = new(files.Bytes);

    // The files an edit, an undo or a redo changed since the last save, with their bytes once those were asked for.
    private readonly Dictionary<string, byte[]?> _changed = [];

    /// <summary>A file's bytes as the map has them on disk, as far as is known; null for none.</summary>
    public byte[]? OnDisk(string name) => _disk.GetValueOrDefault(name);

    /// <summary>Notes the files a step changed, by an edit, an undo or a redo.</summary>
    public void Changed(TerrainStep step)
    {
        Note(MapEnvironment.FileName, step.Ground != null || step.Corners.Count > 0);
        Note(MapPathingMap.FileName, step.Ground != null || step.Cells.Count > 0);
        Note(TerrainFiles.ShadowsName, step.Ground != null);
        Note(MapInfo.FileName, step.Info != null);
        Note(TerrainFiles.MinimapName, step.Minimap != null);
        Note(MapPreviewIcons.FileName, step.Minimap != null);
        Note(MapDoodads.FileName, step.Things.Values.Any(thing => (thing.Before ?? thing.After) is DoodadData));
        Note(MapUnits.FileName, step.Things.Values.Any(thing => (thing.Before ?? thing.After) is UnitData));
        Note(MapRegions.FileName, step.Regions.Count > 0);
        Note(MapCameras.FileName, step.Cameras.Count > 0);

        void Note(string name, bool changed)
        {
            if (changed)
            {
                _changed[name] = null;
            }
        }
    }

    /// <summary>Whether a file holds something else than on disk.</summary>
    public bool Differ() => Differing().Any();

    /// <summary>Puts the files that differ into a save.</summary>
    public void Write(SaveFiles save)
    {
        foreach (var name in Differing())
        {
            save.Put(name, Now(name)!);
        }
    }

    /// <summary>All was saved: what the files hold now is what is on disk.</summary>
    public void Saved()
    {
        foreach (var name in Differing().ToList())
        {
            _disk[name] = Now(name);
        }

        _changed.Clear();
    }

    // In the order a save writes them. A file is never deleted, so one that would be none stays.
    private IEnumerable<string> Differing() => TerrainFiles.Names.Where(name =>
        _changed.ContainsKey(name) && Now(name) is { } now && !(_disk[name] is { } disk && disk.AsSpan().SequenceEqual(now)));

    private byte[]? Now(string name) => _changed[name] ??= Bytes(name);

    // A file as the terrain is now; null when the map has none and there is nothing for it to hold.
    private byte[]? Bytes(string name) => name switch
    {
        MapEnvironment.FileName => state.Ground is { } ground ? Bytes(writer => writer.Write(ground.Terrain)) : null,
        MapPathingMap.FileName => PathingFile(),
        TerrainFiles.ShadowsName => state.Ground?.Shadows,
        MapInfo.FileName => state.Info is { } info ? Bytes(writer => writer.Write(info)) : null,
        TerrainFiles.MinimapName => state.Minimap?.Picture,
        MapPreviewIcons.FileName => state.Minimap?.Marks,
        MapDoodads.FileName => Bytes(
            files.Doodads ?? new MapDoodads(MapWidgetsFormatVersion.v8, MapWidgetsSubVersion.v11, true),
            file => file.Doodads,
            state.Things.All.Values.OfType<DoodadData>(),
            name,
            (writer, file) => writer.Write(file)),
        MapUnits.FileName => Bytes(
            files.Units ?? new MapUnits(MapWidgetsFormatVersion.v8, MapWidgetsSubVersion.v11, true),
            file => file.Units,
            state.Things.All.Values.OfType<UnitData>(),
            name,
            (writer, file) => writer.Write(file)),
        MapRegions.FileName => Bytes(
            files.Regions ?? new MapRegions(MapRegionsFormatVersion.v5),
            file => file.Regions,
            state.Regions.All.Values,
            name,
            (writer, file) => writer.Write(file)),
        MapCameras.FileName => Bytes(
            files.Cameras ?? new MapCameras(MapCamerasFormatVersion.v0, true),
            file => file.Cameras,
            state.Cameras.All.Values,
            name,
            (writer, file) => writer.Write(file)),
        _ => throw new ArgumentException(name),
    };

    // A file that is a list: all but the list as it was read, or as World Editor makes a new one.
    private byte[]? Bytes<TFile, TItem>(
        TFile file, Func<TFile, List<TItem>> list, IEnumerable<TItem> items, string name, Action<BinaryWriter, TFile> write)
        where TFile : class
    {
        var now = Copies.Of(file);
        list(now).Clear();
        list(now).AddRange(items);
        return list(now).Count == 0 && _disk[name] == null ? null : Bytes(writer => write(writer, now));
    }

    // Its head is that of War3Net's file, whose list of cells is slow to fill: the cells follow it as they are.
    private byte[]? PathingFile() => state.Ground is not { Cells: { } cells } ground
        ? null
        :
        [
            .. Bytes(writer => writer.Write(new MapPathingMap(MapPathingMapFormatVersion.v0)
            {
                Width = ground.Terrain.Width * TerrainRules.Pathing.CellsAcross,
                Height = ground.Terrain.Height * TerrainRules.Pathing.CellsAcross,
            })),
            .. cells,
        ];

    private static byte[] Bytes(Action<BinaryWriter> write)
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, Encoding.UTF8, true))
        {
            write(writer);
        }

        return stream.ToArray();
    }
}
