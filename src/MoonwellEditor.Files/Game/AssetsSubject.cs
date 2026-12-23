using MoonwellEditor.Bridge;

namespace MoonwellEditor.Files.Game;

/// <summary>The game's and the open map's pictures, which the page loads by address.</summary>
public sealed class AssetsSubject(GameAssets assets) : Subject("assets")
{
    /// <inheritdoc/>
    public override bool TouchesMap => false;

    /// <inheritdoc/>
    public override IReadOnlyList<FileAddress> Files => [FileAddress.Of<IconArgs>("icon", Icon)];

    // The first ones wait for the install to open.
    private async Task<PageFile?> Icon(IconArgs args)
    {
        await assets.Loading;
        return await Task.Run(() => assets.Icon(args.Path, args.Mode)) is { } png ? new PageFile("image/png", png) : null;
    }
}

/// <summary>What <c>/assets/icon</c> takes: any texture, which it gives as PNG.</summary>
/// <param name="Path">Its path as object data writes it (<c>ReplaceableTextures\CommandButtons\BTNFootman.blp</c>).</param>
/// <param name="Mode">The graphics mode it is shown in.</param>
public sealed record IconArgs(string Path, GraphicsMode Mode = GraphicsMode.De);
