namespace MoonwellEditor.Files;

/// <summary>Where a new map goes.</summary>
/// <param name="Path">The archive's or the folder's path.</param>
/// <param name="Folder">Whether the map is a folder of loose files, else an archive.</param>
public sealed record MapPlace(string Path, bool Folder);

/// <summary>Makes a map's file or folder out of another map.</summary>
public static class MapCopy
{
    // The archive's own files: a folder has none of them.
    private static readonly IReadOnlyList<string> OfArchive = ["(listfile)", "(attributes)", "(signature)"];

    /// <summary>
    /// Writes a changed copy of a map archive. It is made beside its place under another name, so what fails leaves nothing
    /// behind, and an archive that is there already as it was.
    /// </summary>
    /// <param name="archive">The archive to copy.</param>
    /// <param name="place">
    /// Where the copy goes. An archive there is replaced; a folder there has to be empty, as its files would mix with the map's.
    /// </param>
    /// <param name="change">Gives the files that are other ones in the copy.</param>
    /// <exception cref="IOException">It cannot be written, or the folder there is not empty.</exception>
    /// <exception cref="UnauthorizedAccessException">It may not be written.</exception>
    /// <exception cref="MapArchiveException">The archive cannot be read or written.</exception>
    public static void Make(byte[] archive, MapPlace place, Func<IMapStore, IReadOnlyList<(string Name, byte[] Bytes)>> change)
    {
        var path = System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(place.Path));
        if (Directory.Exists(path) && (!place.Folder || Directory.EnumerateFileSystemEntries(path).Any()))
        {
            throw new IOException(Texts.Get("map.folderTaken", ("path", path)));
        }

        var making = path + ".making";
        try
        {
            File.WriteAllBytes(making, archive);
            var map = MapArchive.Open(making);
            map.Write([.. change(map).Select(file => (file.Name, (byte[]?)file.Bytes))]);
            if (place.Folder)
            {
                Unpack(map, path);
            }
            else
            {
                File.Move(making, path, overwrite: true);
            }
        }
        finally
        {
            File.Delete(making);
        }
    }

    private static void Unpack(MapArchive map, string folder)
    {
        var made = !Directory.Exists(folder);
        Directory.CreateDirectory(folder);
        var written = new List<string>();
        try
        {
            foreach (var name in map.Names.Except(OfArchive, StringComparer.OrdinalIgnoreCase))
            {
                var file = System.IO.Path.Combine(folder, name);
                written.Add(file);
                File.WriteAllBytes(file, map.Read(name)!);
            }
        }
        catch
        {
            written.ForEach(File.Delete);
            if (made)
            {
                Directory.Delete(folder);
            }

            throw;
        }
    }
}
