using MoonwellEditor.Bridge;
using MoonwellEditor.Files;
using MoonwellEditor.Files.Game;
using MoonwellEditor.Objects;
using MoonwellEditor.Session;
using War3Net.Build.Environment;

namespace MoonwellEditor.Terrain;

/// <summary>
/// The open map's terrain and what is placed on it. It reads its files when they are first asked for, and holds them from the
/// first edit on: until then a save of the objects goes through though World Editor saved the terrain meanwhile.
/// </summary>
public sealed class TerrainPart : IMapPart
{
    private readonly OpenMap _map;
    private readonly IGameFiles _game;
    private readonly Lazy<TerrainFiles> _files;
    private readonly Lazy<TerrainState> _state;
    private readonly Lazy<TerrainOutputs> _outputs;
    private bool _held;

    /// <summary>The terrain of a map, not read yet.</summary>
    public TerrainPart(OpenMap map, IGameFiles game)
    {
        _map = map;
        _game = game;
        _files = new Lazy<TerrainFiles>(() => TerrainFiles.Read(map.Store));
        _state = new Lazy<TerrainState>(() =>
        {
            var objects = map.Part<ObjectsPart>();
            return new TerrainState(_files.Value, game, objects, () => map.VersionOf(objects), ReadOnly);
        });
        _outputs = new Lazy<TerrainOutputs>(() => new TerrainOutputs(_files.Value, _state.Value));
        Strokes = new Strokes(this);
    }

    /// <inheritdoc/>
    public string Name => "terrain";

    /// <summary>None: the scene says what of its files could not be read (<see cref="Scene.Problems"/>).</summary>
    public IReadOnlyList<string> Problems => [];

    /// <summary>The terrain as it is now.</summary>
    internal TerrainState State => _state.Value;

    /// <summary>The strokes of the tools for the ground.</summary>
    internal Strokes Strokes { get; }

    /// <summary>What has changed it since the map was opened.</summary>
    internal TerrainLog Log { get; } = new();

    /// <summary>1 when any of its files would be another one than on disk, else 0.</summary>
    public int Changes() => _held && _outputs.Value.Differ() ? 1 : 0;

    /// <inheritdoc/>
    public void Write(SaveFiles save)
    {
        if (_held)
        {
            _outputs.Value.Write(save);
        }
    }

    /// <inheritdoc/>
    public void Saved()
    {
        if (_held)
        {
            _outputs.Value.Saved();
        }
    }

    /// <summary>Makes an edit (see <see cref="TerrainEdit"/>).</summary>
    /// <param name="make">Makes it.</param>
    /// <param name="joins">What it has in common with the edits it goes on with (see <see cref="OpenMap.Do"/>).</param>
    /// <exception cref="RefusedException">
    /// <see cref="MapError.ChangedOnDisk"/>: the terrain is another one on disk than the one that shows; else what
    /// <paramref name="make"/> refuses.
    /// </exception>
    internal void Do(Action<TerrainEdit> make, object? joins = null)
    {
        Hold();
        _map.Do(
            this,
            edit =>
            {
                if (TerrainEdit.Make(State, make) is { } step)
                {
                    Note(step);
                    edit.Did(() => Put(step, true), () => Put(step, false));
                }
            },
            joins);
    }

    /// <summary>Makes an edit that gives something back.</summary>
    /// <inheritdoc cref="Do(Action{TerrainEdit}, object?)"/>
    internal T Do<T>(Func<TerrainEdit, T> make)
    {
        var made = default(T);
        Do(edit => { made = make(edit); });
        return made!;
    }

    /// <summary>What the tools for the ground offer, where the map is shown in the graphics mode chosen.</summary>
    internal Palette Palette(GraphicsMode chosen) => State.Types.For(State.NeedGround().Terrain, Shown(chosen));

    /// <summary>The scene of the map in the graphics mode chosen, its <see cref="Scene.Ground"/> still 0, and its ground's bytes.</summary>
    internal (Scene Scene, byte[] Ground) Scene(GraphicsMode chosen)
    {
        // Of a file that is there but cannot be read, the problems say so already.
        var none = State.Ground == null && !_files.Value.Unreadable.ContainsKey(MapEnvironment.FileName);
        IReadOnlyList<string> problems = [.. _files.Value.Problems, .. none ? [Texts.Get("terrain.none")] : Array.Empty<string>()];
        return Terrain.Scene.Of(State, problems, _game, Shown(chosen), Log.Number);
    }

    /// <summary>The placed things as they look where the map is shown in the graphics mode chosen.</summary>
    internal IReadOnlyList<PlacedThing> Things(GraphicsMode chosen)
    {
        var placed = new PlacedThings(State.LooksIn(Shown(chosen)), State.Grid, State.Ground?.Cells);
        return [.. State.Things.All.Select(thing => placed.Of(thing.Key, thing.Value))];
    }

    /// <summary>What has changed since one of the changes, by its number.</summary>
    internal (TerrainChanges Changes, byte[]? Ground) Since(int number, GraphicsMode chosen)
    {
        var steps = Log.Since(number);
        var (scene, ground) = steps == null || steps.Any(step => step.Ground != null) ? Scene(chosen) : (null, null);
        return (TerrainChanges.Of(State, steps, scene, Shown(chosen), Log.Number), ground);
    }

    /// <summary>The bytes of its pathing.</summary>
    internal byte[] Pathing() => PathingBytes.Write(State.Ground);

    // The mode the map is shown in to a player who chose one.
    private GraphicsMode Shown(GraphicsMode chosen) => MapModes.Shown(State.Info, chosen);

    // From now on a save is refused once a file is another one on disk; and it may be one already.
    private void Hold()
    {
        if (_held)
        {
            return;
        }

        foreach (var name in TerrainFiles.Names.Where(name => !_files.Value.Unreadable.ContainsKey(name)))
        {
            if (!(_map.Read(name) ?? []).AsSpan().SequenceEqual(_outputs.Value.OnDisk(name)))
            {
                throw new RefusedException(MapError.ChangedOnDisk, Texts.Get("terrain.changedOnDisk", ("name", name)));
            }
        }

        _held = true;
    }

    private void Put(TerrainStep step, bool after)
    {
        State.Put(step, after);
        Note(step);
    }

    private void Note(TerrainStep step)
    {
        _outputs.Value.Changed(step);
        Log.Add(step);
    }

    private string? ReadOnly(string name) => _files.Value.Unreadable.GetValueOrDefault(name) ?? _map.Store.WriteProblem(name);
}
