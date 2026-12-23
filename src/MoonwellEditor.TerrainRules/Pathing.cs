using MoonwellEditor.Files.Game;
using MoonwellEditor.MapScript;
using War3Net.Build.Common;
using War3Net.Build.Environment;
using War3Net.Common.Extensions;

namespace MoonwellEditor.TerrainRules;

/// <summary>
/// A pathing picture placed on the map: a doodad's, or a walkable destructable's (a bridge), from its type's <c>dptx</c> or
/// <c>bptx</c>.
/// </summary>
/// <param name="X">Where the thing stands.</param>
/// <param name="Y">Where the thing stands.</param>
/// <param name="Facing">Its facing in radians, as the doodad file holds it.</param>
/// <param name="Picture">The picture: red not walkable, green not flyable, blue not buildable.</param>
/// <param name="Bridge">True for a walkable destructable, whose whole picture is walkable water.</param>
public sealed record PathingStamp(float X, float Y, float Facing, Rgba Picture, bool Bridge);

/// <summary>
/// How World Editor's <c>war3map.wpm</c> follows the map, read from five of Blizzard's maps (2026-11-06; 99.6 to 99.98 % of
/// the cells on three, 97.7 and 99 % on two). A cell is 32 by 32, four a tile each way, row 0 at the bottom. The first rule
/// that holds gives its byte: the boundary <c>CE</c> (outside the playable area, and the tiles whose bottom left corner is
/// marked: 25,727 of 25,877 such tiles in the install's 273 maps, 2026-12-22), a bridge's footprint <c>00</c>, a doodad's
/// picture, deep water <c>0A</c>, a cliff <c>CA</c>, else the ground with its tile's buildability and shallow water.
/// Destructables other than bridges and units are not in it: the game adds them when it runs. A cell whose nearest corner is
/// blighted has <c>20</c> as well (the same maps).
/// </summary>
/// <param name="terrain">The terrain.</param>
/// <param name="margins">How many tiles lie outside the playable area on each side; null for none.</param>
/// <param name="grid">The terrain's heights.</param>
/// <param name="cliffs">The terrain's cliffs.</param>
/// <param name="waterLevel">The height its water stands at where its own height is 0.</param>
/// <param name="unbuildable">For each tile in the map's list, whether nothing can be built on it.</param>
/// <param name="stamps">The doodads' and bridges' pathing pictures.</param>
public sealed class Pathing(
    MapEnvironment terrain,
    RectangleMargins? margins,
    TerrainGrid grid,
    CliffTiles cliffs,
    float waterLevel,
    IReadOnlyList<bool> unbuildable,
    IReadOnlyList<PathingStamp> stamps)
{
    /// <summary>Cells to a tile, each way.</summary>
    public const int CellsAcross = 4;

    private const byte NotWalkable = 0x02;
    private const byte NotFlyable = 0x04;
    private const byte NotBuildable = 0x08;
    private const byte Dry = 0x40;
    private const byte Solid = 0x80;
    private const byte Boundary = 0xCE;
    private const byte Blight = 0x20;

    // The bits no rule sets, which a cell keeps.
    private const byte Unused = 0x11;

    // What a stamp marks its cells with, above the bits of its picture.
    private const int Doodad = 0x100;
    private const int Bridge = 0x200;

    // Deep enough to swim in, and the depth below which water is still dry, unbuildable ground.
    private const float DeepWater = 40f;
    private const float Shore = 16f;

    private readonly int _across = (int)terrain.Width * CellsAcross;

    /// <summary>
    /// For each tile in a map's list, whether nothing can be built on it: <c>TerrainArt\Terrain.slk</c>'s <c>buildable</c>.
    /// </summary>
    public static IReadOnlyList<bool> Unbuildable(MapEnvironment terrain, IGameFiles files)
    {
        var not = (files.Table("TerrainArt/Terrain.slk") ?? [])
            .Where(row => row.Columns.GetValueOrDefault("buildable") == "0")
            .Select(row => row.Id)
            .ToHashSet(StringComparer.Ordinal);
        return [.. terrain.TerrainTypes.Select(type => not.Contains(((int)type).ToRawcode()))];
    }

    /// <summary>Works the cells of some tiles out again, as many of them as are on the map.</summary>
    /// <param name="cells">The map's cells, a byte each, row by row from the bottom left.</param>
    /// <param name="tiles">The tiles, by column and row.</param>
    public void Rebuild(byte[] cells, IReadOnlyCollection<(int Column, int Row)> tiles)
    {
        var marks = Marks(tiles);
        foreach (var (column, row) in tiles)
        {
            if (column < 0 || row < 0 || column >= terrain.Width || row >= terrain.Height)
            {
                continue;
            }

            for (var y = row * CellsAcross; y < (row + 1) * CellsAcross; y++)
            {
                for (var x = column * CellsAcross; x < (column + 1) * CellsAcross; x++)
                {
                    var index = (y * _across) + x;
                    var cell = Cell(x, y, marks.GetValueOrDefault(index));

                    // In the boundary a cell keeps its blight too.
                    var blight = cell == Boundary ? cells[index] & Blight : Nearest(x, y).IsBlighted ? Blight : 0;
                    cells[index] = (byte)(cell | blight | (cells[index] & Unused));
                }
            }
        }
    }

    /// <summary>All the cells of the map, worked out from nothing.</summary>
    public byte[] All()
    {
        var cells = new byte[_across * (int)terrain.Height * CellsAcross];
        Rebuild(cells, [.. Enumerable.Range(0, (int)(terrain.Width * terrain.Height))
            .Select(tile => (tile % (int)terrain.Width, tile / (int)terrain.Width))]);
        return cells;
    }

    private TerrainTile Corner(int column, int row) => terrain.TerrainTiles[(row * grid.Columns) + column];

    // The corner nearest a cell's middle.
    private TerrainTile Nearest(int x, int y) => Corner((x + 2) / CellsAcross, (y + 2) / CellsAcross);

    private byte Cell(int x, int y, int mark)
    {
        var (column, row) = (x / CellsAcross, y / CellsAcross);
        if (Outside(column, row) || Corner(column, row).IsBoundary)
        {
            return Boundary;
        }

        if ((mark & Bridge) != 0)
        {
            return 0;
        }

        if ((mark & Doodad) != 0)
        {
            return (byte)(Dry | (mark & 0xFF) | ((mark & NotWalkable) != 0 ? Solid : 0));
        }

        // The depth at the cell's middle: water and ground each blended over the tile.
        var near = Nearest(x, y);
        var depth = near.IsWater ? DepthAt(column, row, ((x % 4) + 0.5f) / 4f, ((y % 4) + 0.5f) / 4f) : 0f;
        if (depth > DeepWater)
        {
            return NotWalkable | NotBuildable;
        }

        if (cliffs.Blocks(column, row))
        {
            return Solid | Dry | NotBuildable | NotWalkable;
        }

        var cell = near.Texture < unbuildable.Count && unbuildable[near.Texture] ? Dry | NotBuildable : Dry;
        return (byte)(depth > Shore ? NotBuildable : depth > 0 ? cell | NotBuildable : cell);
    }

    private float DepthAt(int column, int row, float across, float up)
    {
        float Blend(Func<int, int, float> at) =>
            ((1 - up) * (((1 - across) * at(column, row)) + (across * at(column + 1, row))))
            + (up * (((1 - across) * at(column, row + 1)) + (across * at(column + 1, row + 1))));
        return Blend((x, y) => (Corner(x, y).WaterHeight * 128f) + waterLevel) - Blend(grid.Ground);
    }

    private bool Outside(int column, int row) => margins != null
        && (column < margins.Left || column >= terrain.Width - margins.Right
            || row < margins.Bottom || row >= terrain.Height - margins.Top);

    // The pictures' bits on the cells of some tiles, by the cells' numbers. A picture's top row is its north edge; it turns
    // counter-clockwise by its facing's quarter turns plus one (World Editor's, from the maps), whole cells, with its middle
    // where the thing stands.
    private Dictionary<int, int> Marks(IReadOnlyCollection<(int Column, int Row)> tiles)
    {
        var marks = new Dictionary<int, int>();
        if (tiles.Count == 0)
        {
            return marks;
        }

        var (first, last) = (tiles.Min(tile => tile.Column) * CellsAcross, (tiles.Max(tile => tile.Column) + 1) * CellsAcross);
        var (lowest, highest) = (tiles.Min(tile => tile.Row) * CellsAcross, (tiles.Max(tile => tile.Row) + 1) * CellsAcross);
        foreach (var stamp in stamps)
        {
            var picture = stamp.Picture;
            var turns = ((((int)MathF.Round(stamp.Facing / (MathF.PI / 2)) + 1) % 4) + 4) % 4;
            var (across, up) = turns % 2 == 0 ? (picture.Width, picture.Height) : (picture.Height, picture.Width);
            var left = (int)MathF.Round(((stamp.X - terrain.Left) / 32f) - (across / 2f));
            var bottom = (int)MathF.Round(((stamp.Y - terrain.Bottom) / 32f) - (up / 2f));
            if (left >= last || bottom >= highest || left + across <= first || bottom + up <= lowest)
            {
                continue;
            }

            for (var pixel = 0; pixel < picture.Width * picture.Height; pixel++)
            {
                var bits = (picture.Pixels[pixel * 4] > 127 ? NotWalkable : 0)
                    | (picture.Pixels[(pixel * 4) + 1] > 127 ? NotFlyable : 0)
                    | (picture.Pixels[(pixel * 4) + 2] > 127 ? NotBuildable : 0);
                var (x, y) = (pixel % picture.Width, picture.Height - 1 - (pixel / picture.Width));
                (x, y) = turns switch
                {
                    0 => (x, y),
                    1 => (picture.Height - 1 - y, x),
                    2 => (picture.Width - 1 - x, picture.Height - 1 - y),
                    _ => (y, picture.Width - 1 - x),
                };
                (x, y) = (left + x, bottom + y);
                if ((bits != 0 || stamp.Bridge) && x >= 0 && x < _across && y >= 0)
                {
                    var index = (y * _across) + x;
                    marks[index] = marks.GetValueOrDefault(index) | bits | (stamp.Bridge ? Bridge : Doodad);
                }
            }
        }

        return marks;
    }
}
