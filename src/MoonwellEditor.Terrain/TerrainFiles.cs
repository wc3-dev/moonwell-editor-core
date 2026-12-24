using MoonwellEditor.Files;
using War3Net.Build.Environment;
using War3Net.Build.Extensions;
using War3Net.Build.Info;
using War3Net.Build.Widget;

namespace MoonwellEditor.Terrain;

/// <summary>
/// The map's files that hold its terrain and what is placed on it, as War3Net reads them. A file the map does not have is
/// null and means none of that kind; one that cannot be read is null too, and <paramref name="Unreadable"/> says why.
/// </summary>
/// <param name="Terrain">The ground, <c>war3map.w3e</c>.</param>
/// <param name="Doodads">The doodads and destructables, <c>war3map.doo</c>.</param>
/// <param name="Units">The units, items and start locations, <c>war3mapUnits.doo</c>.</param>
/// <param name="Regions">The regions, <c>war3map.w3r</c>.</param>
/// <param name="Cameras">The cameras, <c>war3map.w3c</c>.</param>
/// <param name="Info">The map's info, <c>war3map.w3i</c>: its bounds, its fog and its water's tint.</param>
/// <param name="Pathing">Where units can walk, fly and build, <c>war3map.wpm</c>.</param>
/// <param name="Shadows">
/// The shadows World Editor bakes for Classic, <c>war3map.shd</c>, as they are: a byte a quarter tile, 255 in shadow.
/// </param>
/// <param name="Bytes">Every file's bytes, by its name; null for one the map does not have.</param>
/// <param name="Unreadable">The files that could not be read, by their names, each with a text that says why.</param>
internal sealed record TerrainFiles(
    MapEnvironment? Terrain,
    MapDoodads? Doodads,
    MapUnits? Units,
    MapRegions? Regions,
    MapCameras? Cameras,
    MapInfo? Info,
    MapPathingMap? Pathing,
    byte[]? Shadows,
    IReadOnlyDictionary<string, byte[]?> Bytes,
    IReadOnlyDictionary<string, string> Unreadable)
{
    /// <summary>The name of the shadows' file.</summary>
    public const string ShadowsName = "war3map.shd";

    /// <summary>The name of the file with the minimap's picture.</summary>
    public const string MinimapName = "war3mapMap.blp";

    /// <summary>The names of all the files, in the order a save writes them.</summary>
    public static readonly IReadOnlyList<string> Names =
    [
        MapEnvironment.FileName, MapPathingMap.FileName, MapInfo.FileName, ShadowsName, MinimapName, MapPreviewIcons.FileName,
        MapDoodads.FileName, MapUnits.FileName, MapRegions.FileName, MapCameras.FileName,
    ];

    /// <summary>
    /// Whether what is placed has a skin in the map's files, as it has since 1.32: the game goes by the version the map's info
    /// names. A list that holds nothing does not say so itself.
    /// </summary>
    public bool Skins => HaveSkins(Info);

    /// <summary>What is wrong with the files, for the user.</summary>
    public IReadOnlyList<string> Problems => [.. Unreadable.Values];

    /// <summary>Reads the files of a map.</summary>
    public static TerrainFiles Read(IMapStore store)
    {
        var bytes = new Dictionary<string, byte[]?>();
        var unreadable = new Dictionary<string, string>();
        foreach (var name in Names)
        {
            // The archive may not give a file it lists (a protected map's bogus entry).
            bytes[name] = Try(name, () => store.Read(name));
        }

        var info = Parse(MapInfo.FileName, reader => reader.ReadMapInfo());
        var doodads = Parse(MapDoodads.FileName, reader => reader.ReadMapDoodads());
        var units = Parse(MapUnits.FileName, reader => reader.ReadMapUnits());
        if (doodads is { Doodads.Count: 0 })
        {
            doodads.UseNewFormat = HaveSkins(info);
        }

        if (units is { Units.Count: 0 })
        {
            units.UseNewFormat = HaveSkins(info);
        }

        return new TerrainFiles(
            Parse(MapEnvironment.FileName, reader => reader.ReadMapEnvironment()),
            doodads,
            units,
            Parse(MapRegions.FileName, reader => reader.ReadMapRegions()),
            Parse(MapCameras.FileName, reader => reader.ReadMapCameras()),
            info,
            Parse(MapPathingMap.FileName, reader => reader.ReadMapPathingMap()),
            bytes[ShadowsName],
            bytes,
            unreadable);

        T? Parse<T>(string name, Func<BinaryReader, T> read)
            where T : class => bytes[name] is not { } content ? null : Try(name, () =>
            {
                using var reader = new BinaryReader(new MemoryStream(content));
                return read(reader);
            });

        // War3Net throws whatever a broken file makes it throw.
        T? Try<T>(string name, Func<T?> read)
            where T : class
        {
            try
            {
                return read();
            }
            catch (Exception exception) when (exception is not OutOfMemoryException)
            {
                unreadable[name] = Texts.Get("terrain.unreadable", ("name", name), ("reason", exception.Message));
                return null;
            }
        }
    }

    private static bool HaveSkins(MapInfo? info) => info == null || info.GameVersion >= new Version(1, 32);
}
