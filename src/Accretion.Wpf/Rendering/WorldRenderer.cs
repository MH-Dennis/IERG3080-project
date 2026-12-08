using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Accretion.Core;
using Accretion.Core.Orbs;

namespace Accretion.Wpf.Rendering;

/// <summary>
/// Draws a <see cref="GameWorld"/> onto a WPF <see cref="Canvas"/> in world coordinates
/// (the canvas' RenderTransform, supplied by <see cref="Camera"/>, maps them to pixels).
/// <para>
/// Pattern: Observer. Subscribes to <see cref="GameWorld.OrbAdded"/> and
/// <see cref="GameWorld.OrbRemoved"/> to create and delete one visual per orb,
/// so the model never references the view.
/// </para>
/// </summary>
public sealed class WorldRenderer : IDisposable
{
    private const int BoundaryLayer = 0;
    private const int HaloLayer = 1;
    private const int OrbLayer = 2;
    private const int PlayerLayer = 3;
    private const double HaloScale = 2.2;

    private readonly Canvas _canvas;
    private readonly GameWorld _world;
    private readonly Dictionary<Orb, OrbVisual> _visuals = new();
    private readonly Ellipse _boundary;

    public WorldRenderer(Canvas canvas, GameWorld world)
    {
        _canvas = canvas;
        _world = world;
        _canvas.Children.Clear();

        // The circular universe. [SPEC-R10]
        _boundary = new Ellipse
        {
            Width = world.UniverseRadius * 2,
            Height = world.UniverseRadius * 2,
            Fill = OrbPalette.UniverseFill,
            Stroke = OrbPalette.Boundary,
            IsHitTestVisible = false,
        };
        Canvas.SetLeft(_boundary, world.Center.X - world.UniverseRadius);
        Canvas.SetTop(_boundary, world.Center.Y - world.UniverseRadius);
        Panel.SetZIndex(_boundary, BoundaryLayer);
        _canvas.Children.Add(_boundary);

        foreach (Orb orb in world.Orbs)
        {
            AddVisual(orb);
        }

        _world.OrbAdded += OnOrbAdded;
        _world.OrbRemoved += OnOrbRemoved;
    }

    /// <summary>Synchronises every visual with its orb. Called once per frame.</summary>
    public void Render(double zoom)
    {
        _boundary.StrokeThickness = 2.0 / zoom;
        PlayerOrb? player = _world.Player;

        foreach (var (orb, visual) in _visuals)
        {
            visual.Update(orb, OrbPalette.For(orb, player));
        }
    }

    public void Dispose()
    {
        _world.OrbAdded -= OnOrbAdded;
        _world.OrbRemoved -= OnOrbRemoved;
        _canvas.Children.Clear();
        _visuals.Clear();
    }

    private void OnOrbAdded(object? sender, OrbEventArgs e) => AddVisual(e.Orb);

    private void OnOrbRemoved(object? sender, OrbEventArgs e)
    {
        if (_visuals.Remove(e.Orb, out OrbVisual? visual))
        {
            visual.RemoveFrom(_canvas);
        }
    }

    private void AddVisual(Orb orb)
    {
        Brush? halo = orb.Kind switch
        {
            OrbKind.Sun => OrbPalette.SunHalo,
            OrbKind.Player => OrbPalette.PlayerHalo,
            _ => null,
        };
        int layer = orb.Kind == OrbKind.Player ? PlayerLayer : OrbLayer;

        var visual = new OrbVisual(halo, layer);
        visual.AddTo(_canvas);
        visual.Update(orb, OrbPalette.For(orb, _world.Player));
        _visuals[orb] = visual;
    }

    /// <summary>The shapes that represent one orb.</summary>
    private sealed class OrbVisual
    {
        private readonly Ellipse _body;
        private readonly Ellipse? _halo;

        public OrbVisual(Brush? haloBrush, int layer)
        {
            _body = new Ellipse { IsHitTestVisible = false };
            Panel.SetZIndex(_body, layer);

            if (haloBrush is not null)
            {
                _halo = new Ellipse { Fill = haloBrush, IsHitTestVisible = false };
                Panel.SetZIndex(_halo, HaloLayer);
            }
        }

        public void AddTo(Canvas canvas)
        {
            if (_halo is not null) canvas.Children.Add(_halo);
            canvas.Children.Add(_body);
        }

        public void RemoveFrom(Canvas canvas)
        {
            if (_halo is not null) canvas.Children.Remove(_halo);
            canvas.Children.Remove(_body);
        }

        public void Update(Orb orb, Brush fill)
        {
            if (!ReferenceEquals(_body.Fill, fill))
            {
                _body.Fill = fill;
            }

            Place(_body, orb, orb.Radius);
            if (_halo is not null)
            {
                Place(_halo, orb, orb.Radius * HaloScale);
            }
        }

        private static void Place(Ellipse shape, Orb orb, double radius)
        {
            shape.Width = radius * 2;
            shape.Height = radius * 2;
            Canvas.SetLeft(shape, orb.Position.X - radius);
            Canvas.SetTop(shape, orb.Position.Y - radius);
        }
    }
}
