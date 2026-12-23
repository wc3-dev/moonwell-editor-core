using System.Text;
using System.Text.RegularExpressions;

namespace MoonwellEditor.MapScript;

/// <summary>
/// The names World Editor's script gives what a map has, as triggers use them: <c>gg_unit_hfoo_0001</c> (the type and the
/// creation number), <c>gg_rct_Spawn_Point</c> (the region's name).
/// </summary>
public static partial class TriggerNames
{
    /// <summary>A placed unit's name.</summary>
    public static string Unit(string typeId, int creationNumber) => $"gg_unit_{typeId}_{creationNumber:D4}";

    /// <summary>A placed item's name.</summary>
    public static string Item(string typeId, int creationNumber) => $"gg_item_{typeId}_{creationNumber:D4}";

    /// <summary>A placed destructable's name.</summary>
    public static string Destructable(string typeId, int creationNumber) => $"gg_dest_{typeId}_{creationNumber:D4}";

    /// <summary>A region's name.</summary>
    public static string Region(string name) => "gg_rct_" + Identifier(name);

    /// <summary>A camera's name.</summary>
    public static string Camera(string name) => "gg_cam_" + Identifier(name);

    /// <summary>A trigger's name.</summary>
    public static string Trigger(string name) => "gg_trg_" + Identifier(name);

    /// <summary>
    /// A name as World Editor's script has it: without the spaces at its end, and with a <c>_</c> for each byte, in UTF-8, of
    /// what is no letter, digit or <c>_</c>. "Région" is <c>R__gion</c>. Every trigger, region and camera of the install's
    /// maps has the name this gives.
    /// </summary>
    public static string Identifier(string name) =>
        Other().Replace(name.TrimEnd(), match => new string('_', Encoding.UTF8.GetByteCount(match.Value)));

    [GeneratedRegex("[^A-Za-z0-9_]+")]
    private static partial Regex Other();
}
