using System.Windows;
using System.Windows.Media;
using Accretion.Core.Mathematics;

namespace Accretion.Wpf.Rendering;

/// <summary>
/// Maps world coordinates to screen pixels. Supports mouse-wheel zoom [SPEC-R11],
/// following the player, and free panning.
/// </summary>
public sealed class Camera
{
    private const double FollowSharpness = 5.0;

    public Vec2 Center { get; set; }

    /// <summary>Screen pixels per world unit.</summary>
    public double Zoom { get; private set; } = 1;

    public double MinZoom { get; private set; } = 0.05;

    public double MaxZoom { get; private set; } = 20;

    /// <summary>When true the camera smoothly tracks the player; otherwise it can be panned.</summary>
    public bool FollowPlayer { get; set; } = true;

    /// <summary>Recomputes the zoom limits so that, fully zoomed out, the whole universe is visible.</summary>
    public void UpdateLimits(Size viewport, double universeRadius)
    {
        double shortSide = Math.Max(1, Math.Min(viewport.Width, viewport.Height));
        double fit = shortSide / (2.1 * universeRadius);
        MinZoom = fit;
        MaxZoom = fit * 10;
        Zoom = Math.Clamp(Zoom, MinZoom, MaxZoom);
    }

    public void SetZoom(double zoom) => Zoom = Math.Clamp(zoom, MinZoom, MaxZoom);

    /// <summary>Mouse wheel: zooms by <paramref name="factor"/>, keeping the point under the cursor fixed in free mode.</summary>
    public void ZoomAt(double factor, Point screenAnchor, Size viewport)
    {
        Vec2 before = ScreenToWorld(screenAnchor, viewport);
        SetZoom(Zoom * factor);
        if (!FollowPlayer)
        {
            Vec2 after = ScreenToWorld(screenAnchor, viewport);
            Center += before - after;
        }
    }

    public void Pan(Vector screenDelta)
    {
        if (!FollowPlayer)
        {
            Center -= new Vec2(screenDelta.X, screenDelta.Y) / Zoom;
        }
    }

    /// <summary>
    /// Follow mode: tracks the player, drifting towards the universe centre as the user zooms out
    /// (so the whole universe is centred when fully zoomed out) or when the player is gone.
    /// </summary>
    public void Update(Vec2? player, Vec2 universeCenter, double dt)
    {
        if (!FollowPlayer)
        {
            return;
        }

        // 1 when fully zoomed out, 0 when zoomed in to twice the minimum zoom or more.
        double zoomedOut = Math.Clamp((2 * MinZoom - Zoom) / MinZoom, 0, 1);
        Vec2 goal = player is Vec2 p ? Vec2.Lerp(p, universeCenter, zoomedOut) : universeCenter;

        // Frame-rate independent exponential smoothing.
        double t = 1 - Math.Exp(-FollowSharpness * dt);
        Center = Vec2.Lerp(Center, goal, t);
    }

    public Matrix WorldToScreen(Size viewport)
    {
        var matrix = Matrix.Identity;
        matrix.Translate(-Center.X, -Center.Y);
        matrix.Scale(Zoom, Zoom);
        matrix.Translate(viewport.Width / 2, viewport.Height / 2);
        return matrix;
    }

    public Vec2 ScreenToWorld(Point screen, Size viewport) =>
        Center + new Vec2(screen.X - viewport.Width / 2, screen.Y - viewport.Height / 2) / Zoom;
}
