using System.Text.RegularExpressions;
using War3Net.Build.Audio;
using War3Net.Build.Extensions;

namespace MoonwellEditor.MapScript;

/// <summary>The files that the sounds and the music in a map's script play.</summary>
public static class SoundPaths
{
    /// <summary>Reads the map's sounds; null when there are none that can be read.</summary>
    public static MapSounds? Of(byte[]? bytes)
    {
        if (bytes == null)
        {
            return null;
        }

        try
        {
            using var reader = new BinaryReader(new MemoryStream(bytes));
            return reader.ReadMapSounds();
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            // War3Net throws whatever a broken file makes it throw.
            return null;
        }
    }

    /// <summary>A script with the sounds of a map at their new paths, where it sets them as World Editor does.</summary>
    /// <param name="script">The script, JASS or Lua.</param>
    /// <param name="before">The map's file with its sounds that the script was made from.</param>
    /// <param name="now">The same as it is saved.</param>
    /// <returns>The script, and the names of the sounds that it does not have so.</returns>
    public static (string Script, IReadOnlyList<string> Left) Follow(string script, byte[]? before, byte[]? now)
    {
        var left = new List<string>();
        var moved = (Of(before)?.Sounds ?? []).Zip(Of(now)?.Sounds ?? [])
            .Where(pair => pair.First.Name == pair.Second.Name && pair.First.FilePath != pair.Second.FilePath);
        foreach (var (sound, other) in moved)
        {
            // set gg_snd_Horn = CreateSound( "war3mapImported/Horn.wav", and for music gg_snd_Theme = "war3mapImported\\Theme.mp3".
            var set = new Regex(
                $@"(?m)^(\s*(?:set\s+)?{Regex.Escape(sound.Name)}\s*=\s*(?:CreateSound\w*\(\s*)?""){Regex.Escape(Literal(sound.FilePath))}(?="")");
            if (set.IsMatch(script))
            {
                script = set.Replace(script, match => match.Groups[1].Value + Literal(other.FilePath));
            }
            else
            {
                left.Add(sound.Name);
            }
        }

        return (script, left);
    }

    private static string Literal(string path) => path.Replace(@"\", @"\\", StringComparison.Ordinal);
}
