using War3Net.Build.Extensions;
using War3Net.Build.Widget;
using War3Net.Common.Extensions;

namespace MoonwellEditor.Terrain;

/// <summary>What the files of placed things say of one.</summary>
internal static class WidgetExtensions
{
    private static readonly int StartLocation = ThingRules.StartLocation.FromRawcode();

    /// <summary>The kind of object the types of such things are.</summary>
    public static ObjectKind ObjectKind(this ThingKind kind) => kind switch
    {
        ThingKind.Item => Moonwell.GameData.Kind.Item,
        ThingKind.Destructable => Moonwell.GameData.Kind.Destructable,
        ThingKind.Doodad => Moonwell.GameData.Kind.Doodad,
        _ => Moonwell.GameData.Kind.Unit,
    };

    /// <summary>Whether it is a player's start location.</summary>
    public static bool IsStart(this WidgetData thing) => thing is UnitData && thing.TypeId == StartLocation;

    /// <summary>Whether it is a doodad or destructable that keeps the height its file has, wherever the ground goes.</summary>
    public static bool IsFixed(this WidgetData thing) =>
        thing is DoodadData { State: var state } && state.HasFlag(DoodadState.WithZ);
}
