using War3Net.Build.Info;

namespace MoonwellEditor.Terrain;

/// <summary>The map's fog, as its info has it.</summary>
/// <param name="Style">0 linear, 1 exponential, 2 exponential squared.</param>
/// <param name="Start">How far away it begins.</param>
/// <param name="End">How far away it hides everything.</param>
/// <param name="Density">How dense it is, for the exponential styles.</param>
/// <param name="Color">Its colour, 0xRRGGBB.</param>
public sealed record MapFog(int Style, float Start, float End, float Density, int Color)
{
    /// <summary>A map's fog; null for none. A map whose flag does not turn its own on has the game's, which is none.</summary>
    internal static MapFog? Of(MapInfo? info) => info == null || !info.MapFlags.HasFlag(MapFlags.HasTerrainFog)
        ? null
        : new MapFog((int)info.FogStyle, info.FogStartZ, info.FogEndZ, info.FogDensity, info.FogColor.ToArgb() & 0xFFFFFF);
}
