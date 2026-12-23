using Moonwell.GameData;
using Xunit;

namespace MoonwellEditor.TestSupport;

/// <summary>
/// A fact that reads the Warcraft III install on this computer (MOONWELL_WAR3, else the usual folder): reported as skipped
/// where there is none.
/// </summary>
public sealed class InstallFactAttribute : FactAttribute
{
    /// <summary>Skips the fact, naming the places looked in, when no install is found.</summary>
    public InstallFactAttribute()
    {
        if (GameInstall.Find() == null)
        {
            Skip = $"No Warcraft III install in {string.Join(", ", GameInstall.Places())}; set {GameInstall.Variable} to run it";
        }
    }
}
