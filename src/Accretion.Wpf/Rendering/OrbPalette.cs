using System.Windows;
using System.Windows.Media;
using Accretion.Core.Orbs;

namespace Accretion.Wpf.Rendering;

/// <summary>
/// Shared, frozen brushes (Pattern: Flyweight — one brush instance is reused by every orb of
/// the same colour, which is much cheaper for WPF than one brush per orb).
/// </summary>
public static class OrbPalette
{
    public static readonly Brush Player = Glow(Color.FromRgb(0xC8, 0xFF, 0xF4), Color.FromRgb(0x2B, 0xD9, 0xC4), Color.FromRgb(0x0B, 0x6E, 0x7A));

    public static readonly Brush Sun = Glow(Color.FromRgb(0xFF, 0xFB, 0xE0), Color.FromRgb(0xFF, 0xC8, 0x3D), Color.FromRgb(0xE0, 0x6A, 0x12));

    /// <summary>Enemies smaller than the player. [SPEC-R6]</summary>
    public static readonly Brush Prey = Glow(Color.FromRgb(0xE8, 0xD4, 0xFF), Color.FromRgb(0x9B, 0x5C, 0xF6), Color.FromRgb(0x4C, 0x23, 0x9A));

    /// <summary>Enemies larger than the player. [SPEC-R6]</summary>
    public static readonly Brush Danger = Glow(Color.FromRgb(0xFF, 0xD6, 0xD0), Color.FromRgb(0xF2, 0x44, 0x3A), Color.FromRgb(0x8A, 0x12, 0x18));

    public static readonly Brush SunHalo = Halo(Color.FromArgb(0x55, 0xFF, 0xB0, 0x30));

    public static readonly Brush PlayerHalo = Halo(Color.FromArgb(0x50, 0x2B, 0xD9, 0xC4));

    public static readonly Brush Boundary = Frozen(new SolidColorBrush(Color.FromArgb(0x90, 0x6F, 0x8F, 0xD6)));

    public static readonly Brush UniverseFill = Frozen(new RadialGradientBrush(
        Color.FromArgb(0x30, 0x22, 0x2E, 0x5A),
        Color.FromArgb(0x10, 0x10, 0x16, 0x30)));

    public static Brush For(Orb orb, Orb? player) => orb.Kind switch
    {
        OrbKind.Player => Player,
        OrbKind.Sun => Sun,
        _ => ThreatEvaluator.Evaluate(orb, player) == Threat.Prey ? Prey : Danger,
    };

    private static Brush Glow(Color core, Color body, Color rim)
    {
        var brush = new RadialGradientBrush
        {
            GradientOrigin = new Point(0.35, 0.32),
            Center = new Point(0.45, 0.42),
            RadiusX = 0.6,
            RadiusY = 0.6,
        };
        brush.GradientStops.Add(new GradientStop(core, 0.0));
        brush.GradientStops.Add(new GradientStop(body, 0.45));
        brush.GradientStops.Add(new GradientStop(rim, 1.0));
        return Frozen(brush);
    }

    private static Brush Halo(Color color)
    {
        var brush = new RadialGradientBrush();
        brush.GradientStops.Add(new GradientStop(color, 0.45));
        brush.GradientStops.Add(new GradientStop(Color.FromArgb(0, color.R, color.G, color.B), 1.0));
        return Frozen(brush);
    }

    private static T Frozen<T>(T freezable) where T : Freezable
    {
        freezable.Freeze();
        return freezable;
    }
}
