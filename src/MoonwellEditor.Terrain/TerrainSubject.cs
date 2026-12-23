using MoonwellEditor.Bridge;
using MoonwellEditor.Files.Game;
using MoonwellEditor.Session;

namespace MoonwellEditor.Terrain;

/// <summary>The open map's terrain and the things placed on it: how the map view draws them, and what the user does to them.</summary>
public sealed class TerrainSubject(MapSubject map) : Subject("terrain")
{
    // A page that asks for another scene before it has the ground of the one before still gets that.
    private const int GroundsKept = 3;

    private readonly Lock _lock = new();
    private readonly Dictionary<int, byte[]> _grounds = [];
    private int _last;

    /// <inheritdoc/>
    public override IReadOnlyList<Command> Commands =>
    [
        Command.Of<ViewArgs, Scene>("scene", args => Kept(Terrain.Scene(args.Mode))),
        Command.Of<ViewArgs, IReadOnlyList<PlacedThing>>("things", args => Terrain.Things(args.Mode)),
        Command.Of<ChangesArgs, TerrainChanges>("changes", args => ChangesSince(args.Since, args.Mode)),
        Command.Of<ViewArgs, Palette>("palette", args => Terrain.Palette(args.Mode)),
        Command.Do<StrokeArgs>("stroke", args => Terrain.Strokes.Go(args)),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<FileAddress> Files =>
    [
        FileAddress.Of<GroundArgs>("ground", args => Task.FromResult(GroundOf(args.Number))),
        FileAddress.Of<NoArgs>("pathing", _ => Task.Run(() => map.Current is null ? null : Bytes(Terrain.Pathing()))),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<Type> Errors => [typeof(TerrainError)];

    /// <inheritdoc/>
    public override IReadOnlyList<Type> Rules => [typeof(GroundRules), typeof(PathingRules), typeof(ThingRules), typeof(ToolRules)];

    private TerrainPart Terrain => map.Need().Part<TerrainPart>();

    private TerrainChanges ChangesSince(int number, GraphicsMode mode)
    {
        var (changes, ground) = Terrain.Since(number, mode);
        return changes.Scene is { } scene ? changes with { Scene = Kept((scene, ground!)) } : changes;
    }

    // A scene with the number its ground is kept by.
    private Scene Kept((Scene Scene, byte[] Ground) made)
    {
        lock (_lock)
        {
            _grounds[++_last] = made.Ground;
            _grounds.Remove(_last - GroundsKept);
            return made.Scene with { Ground = _last };
        }
    }

    private PageFile? GroundOf(int number)
    {
        lock (_lock)
        {
            return _grounds.TryGetValue(number, out var bytes) ? Bytes(bytes) : null;
        }
    }

    private static PageFile Bytes(byte[] bytes) => new("application/octet-stream", bytes);
}

/// <summary>How the map is to be shown.</summary>
/// <param name="Mode">The graphics mode chosen.</param>
public sealed record ViewArgs(GraphicsMode Mode);

/// <summary>What the page has drawn.</summary>
/// <param name="Since">The number of the last change it has, from <c>terrain.scene</c> or <c>terrain.changes</c>.</param>
/// <param name="Mode">The graphics mode chosen.</param>
public sealed record ChangesArgs(int Since, GraphicsMode Mode);

/// <summary>What <c>/terrain/ground</c> takes: a scene's ground, as long as it is one of the last few asked for.</summary>
/// <param name="Number">The scene's <c>ground</c>.</param>
public sealed record GroundArgs(int Number);
