using MoonwellEditor.MapScript;
using War3Net.Build.Common;
using War3Net.Build.Environment;

namespace MoonwellEditor.TerrainRules.Tests;

public sealed class PathingTests
{
    private const float WaterLevel = -89.6f;
    private const byte Ground = 0x40;
    private const byte Cliff = 0xCA;

    [Fact]
    public void Flat_ground_is_for_all_and_a_tile_nothing_can_be_built_on_says_so()
    {
        var terrain = Grids.Flat(3, 2);
        terrain.At(2, 0).Texture = terrain.At(2, 1).Texture = 1;

        var cells = Of(terrain, unbuildable: [false, true]).All();

        Assert.Equal(8 * 4, cells.Length);

        // A cell goes by the corner nearest it: the last two cells of the second tile by the third column's.
        Assert.Equal([Ground, Ground, Ground, Ground, Ground, Ground, 0x48, 0x48], cells[..8]);
    }

    [Fact]
    public void Outside_the_playable_area_and_on_the_boundary_nothing_goes()
    {
        var terrain = Grids.Flat(5, 2);
        terrain.At(2, 0).IsBoundary = true;

        var cells = Of(terrain, new RectangleMargins(1, 0, 0, 0)).All();

        Assert.Equal([0xCE, Ground, 0xCE, Ground], new[] { 0, 4, 8, 12 }.Select(cell => cells[cell]));
    }

    [Theory]
    [InlineData(-1f, 0x0A)] // 38.4 at level 2 and a level down, 166.4 with two: deep from 40
    [InlineData(0f, 0x08)]
    [InlineData(0.25f, 0x48)] // 6.4: too shallow to be wet, but nothing is built there
    [InlineData(1f, Ground)]
    public void Water_is_told_by_its_depth(float height, byte expected)
    {
        var terrain = Grids.Flat(3, 3);
        foreach (var corner in terrain.TerrainTiles)
        {
            (corner.IsWater, corner.WaterHeight, corner.Height) = (true, 1f, height);
        }

        Assert.All(Of(terrain).All(), cell => Assert.Equal(expected, cell));
    }

    [Fact]
    public void A_cliff_stops_all_but_what_flies()
    {
        var terrain = Grids.Flat(4, 4);
        terrain.At(0, 0).CliffLevel = 3;

        var cells = Of(terrain).All();

        Assert.Equal(Cliff, cells[0]);
        Assert.Equal(Ground, cells[4]);
    }

    [Fact]
    public void A_cell_by_a_blighted_corner_has_the_blight_and_keeps_the_bits_no_rule_sets()
    {
        var terrain = Grids.Flat(2, 2);
        terrain.At(0, 0).IsBlighted = true;
        var cells = Enumerable.Repeat((byte)0xFF, 16).ToArray();

        Of(terrain).Rebuild(cells, [(0, 0)]);

        Assert.Equal([0x71, 0x71, 0x51, 0x51], cells[..4]);
    }

    // A picture 4 by 2 whose top left cell nothing can walk and whose others nothing is built on, in the middle of a tile.
    // World Editor turns it a quarter at a facing of 0, and once more for each quarter of the facing.
    [Theory]
    [InlineData(270, ".... CBBB BBBB ....")]
    [InlineData(0, ".BB. .BB. .BB. .CB.")]
    [InlineData(90, ".... BBBB BBBC ....")]
    [InlineData(180, ".BC. .BB. .BB. .BB.")]
    public void A_doodads_picture_turns_with_it(int facing, string rows)
    {
        var picture = Picture(4, 2, (x, y) => new Color(x == 0 && y == 0 ? (byte)255 : (byte)0, 0, 255));

        var cells = Of(Grids.Flat(2, 2), stamps: [new PathingStamp(64, 64, facing * MathF.PI / 180f, picture, false)]).All();

        static char Mark(byte cell) => cell switch { Ground => '.', 0x48 => 'B', Cliff => 'C', _ => '?' };
        Assert.Equal(rows, string.Join(' ', cells.Chunk(4).Reverse().Select(row => string.Concat(row.Select(Mark)))));
    }

    [Fact]
    public void Under_a_bridge_all_goes_even_where_its_picture_is_black()
    {
        var picture = Picture(2, 2, (_, _) => new Color(0, 0, 0));

        var cells = Of(Grids.Flat(2, 2), stamps: [new PathingStamp(64, 64, 0, picture, true)]).All();

        Assert.Equal([Ground, 0, 0, Ground], cells[4..8]);
    }

    [Fact]
    public void Only_the_tiles_asked_for_are_worked_out_and_none_off_the_map()
    {
        var terrain = Grids.Flat(3, 2);
        var cells = new byte[32];

        Of(terrain).Rebuild(cells, [(1, 0), (2, 0), (-1, 0), (0, 5)]);

        Assert.Equal([0, 0, 0, 0, Ground, Ground, Ground, Ground], cells[..8]);
    }

    private static Pathing Of(
        MapEnvironment terrain,
        RectangleMargins? margins = null,
        IReadOnlyList<bool>? unbuildable = null,
        IReadOnlyList<PathingStamp>? stamps = null) =>
        new(
            terrain,
            margins,
            TerrainGrid.From(terrain, WaterLevel),
            Cliffs.Of(terrain, new NoGameFiles(), GraphicsMode.Sd).Tiles,
            WaterLevel,
            unbuildable ?? [],
            stamps ?? []);

    private static Rgba Picture(int width, int height, Func<int, int, Color> pixel)
    {
        var pixels = Enumerable.Range(0, width * height).Select(at => pixel(at % width, at / width))
            .SelectMany(color => new byte[] { color.Red, color.Green, color.Blue, 255 });
        return new Rgba(width, height, [.. pixels]);
    }

    private readonly record struct Color(byte Red, byte Green, byte Blue);
}
