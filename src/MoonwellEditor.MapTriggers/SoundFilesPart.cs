using MoonwellEditor.MapScript;
using MoonwellEditor.Session;
using War3Net.Build.Audio;
using War3Net.Build.Extensions;

namespace MoonwellEditor.MapTriggers;

/// <summary>
/// The files that the open map's sounds and music play (<c>war3map.w3s</c>). A sound follows its file to another path; the editor
/// changes nothing else of it.
/// </summary>
/// <param name="map">The open map.</param>
public sealed class SoundFilesPart(OpenMap map) : IMapPart
{
    // The file as edits have left it; null until the first one.
    private byte[]? _now;
    private byte[]? _saved;

    /// <inheritdoc/>
    public string Name => "sounds";

    /// <summary>None: a file that cannot be read stays as it is.</summary>
    public IReadOnlyList<string> Problems => [];

    /// <inheritdoc/>
    public int Changes() => _now.AsSpan().SequenceEqual(_saved) ? 0 : 1;

    /// <inheritdoc/>
    public void Write(SaveFiles save)
    {
        if (_now != null)
        {
            save.Put(MapSounds.FileName, _now);
        }
    }

    /// <inheritdoc/>
    public void Saved() => _saved = _now;

    /// <inheritdoc/>
    public byte[]? Now(string name) => name == MapSounds.FileName ? _now : null;

    /// <inheritdoc/>
    public IEnumerable<FileUse> FileUses()
    {
        var bytes = _now ?? map.Store.Read(MapSounds.FileName);
        var follows = SoundPaths.Of(bytes) is { } sounds && IsExact(sounds, bytes!);
        return (SoundPaths.Of(bytes)?.Sounds ?? [])
            .Where(sound => !string.IsNullOrEmpty(sound.FilePath))
            .Select(sound => new FileUse(FileUser.Sound, sound.FilePath, sound.Name.Replace("gg_snd_", "", StringComparison.Ordinal))
            {
                Follows = follows,
            });
    }

    /// <inheritdoc/>
    public void FollowFiles(Edit edit, FileChanges files)
    {
        var before = _now ?? map.Store.Read(MapSounds.FileName);
        if (!files.Moved || SoundPaths.Of(before) is not { } sounds || !IsExact(sounds, before!)
            || map.Store.WriteProblem(MapSounds.FileName) != null)
        {
            return;
        }

        var moved = sounds.Sounds.Select(sound => (Sound: sound, Path: files.Renamed(sound.FilePath ?? ""))).Where(sound => sound.Path != null).ToList();
        if (moved.Count == 0)
        {
            return;
        }

        // From the first edit on a save is refused once the file is another one on disk.
        if (_now == null && !map.Read(MapSounds.FileName).AsSpan().SequenceEqual(before))
        {
            return;
        }

        foreach (var (sound, path) in moved)
        {
            sound.FilePath = path!;
        }

        var after = Written(sounds);
        _saved ??= before;
        _now = after;
        edit.Did(() => _now = after, () => _now = before);
        edit.Touch(this);
    }

    // War3Net may not know all that a file has.
    private static bool IsExact(MapSounds sounds, byte[] bytes) => Written(sounds).AsSpan().SequenceEqual(bytes);

    private static byte[] Written(MapSounds sounds)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(sounds);
        writer.Flush();
        return stream.ToArray();
    }
}
