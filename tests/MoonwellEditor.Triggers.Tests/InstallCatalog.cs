using System.Text;
using MoonwellEditor.Files.Game;

namespace MoonwellEditor.Triggers.Tests;

/// <summary>The trigger functions of the install on this computer, read once, for an <see cref="InstallFactAttribute"/>.</summary>
internal static class InstallCatalog
{
    private static readonly Lazy<TriggerCatalog> Read = new(() => new TriggerCatalog(File));

    /// <summary>The catalogue.</summary>
    public static TriggerCatalog Catalog => Read.Value;

    /// <summary>A file of the game.</summary>
    public static byte[]? File(string path) => TestGame.Files.File(path, GraphicsMode.Sd);
}

/// <summary>Trigger functions as a test writes them, which need no install.</summary>
internal static class MadeCatalog
{
    /// <summary>The catalogue of a game whose <c>UI\TriggerData.txt</c> has this text.</summary>
    public static TriggerCatalog Of(string list) => new(path => path == @"UI\TriggerData.txt" ? Encoding.UTF8.GetBytes(list) : null);
}
