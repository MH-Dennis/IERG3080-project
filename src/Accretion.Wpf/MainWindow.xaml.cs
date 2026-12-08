using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Accretion.Core.Game;
using Accretion.Wpf.Infrastructure;
using Accretion.Wpf.Rendering;
using Accretion.Wpf.ViewModels;

namespace Accretion.Wpf;

/// <summary>
/// The view. Code-behind is limited to things that are inherently view-specific:
/// converting mouse positions through the camera, the frame loop and drawing.
/// Game rules live in Accretion.Core and screen flow in <see cref="MainViewModel"/>.
/// </summary>
public partial class MainWindow : Window
{
    private const double WheelZoomStep = 1.15;
    private const double InitialZoomFactor = 1.8;

    private readonly MainViewModel _viewModel = new();
    private readonly Camera _camera = new();
    private readonly GameLoop _loop = new();
    private WorldRenderer? _renderer;
    private Point? _panStart;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;

        _viewModel.SessionStarted += OnSessionStarted;
        _loop.Tick += OnFrame;

        Loaded += (_, _) => _loop.Start();
        Closed += (_, _) =>
        {
            _loop.Stop();
            _renderer?.Dispose();
        };
    }

    private Size Viewport => new(GameSurface.ActualWidth, GameSurface.ActualHeight);

    private void OnSessionStarted(object? sender, GameSession session)
    {
        _renderer?.Dispose();
        _renderer = new WorldRenderer(WorldLayer, session.World);

        _camera.UpdateLimits(Viewport, session.World.UniverseRadius);
        _camera.SetZoom(_camera.MinZoom * InitialZoomFactor);
        _camera.Center = session.Player.Position;
        Focus();
    }

    /// <summary>One frame: advance the game, move the camera, redraw.</summary>
    private void OnFrame(double elapsedSeconds)
    {
        _viewModel.Tick(elapsedSeconds);

        GameSession? session = _viewModel.Session;
        if (session is null || _renderer is null)
        {
            return;
        }

        _camera.Update(session.Player.IsAlive ? session.Player.Position : null, session.World.Center, elapsedSeconds);
        WorldLayer.RenderTransform = new MatrixTransform(_camera.WorldToScreen(Viewport));
        _renderer.Render(_camera.Zoom);
    }

    // ----- Mouse ---------------------------------------------------------------------------

    /// <summary>Left click: propel the player away from the cursor. [SPEC-R12] [SPEC-R13]</summary>
    private void OnGameSurfaceLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        Point cursor = e.GetPosition(GameSurface);
        _viewModel.TryEject(_camera.ScreenToWorld(cursor, Viewport));
        e.Handled = true;
    }

    /// <summary>Mouse wheel: zoom in / out. [SPEC-R11]</summary>
    private void OnGameSurfaceMouseWheel(object sender, MouseWheelEventArgs e)
    {
        double factor = e.Delta > 0 ? WheelZoomStep : 1 / WheelZoomStep;
        _camera.ZoomAt(factor, e.GetPosition(GameSurface), Viewport);
        e.Handled = true;
    }

    private void OnGameSurfaceRightButtonDown(object sender, MouseButtonEventArgs e)
    {
        _panStart = e.GetPosition(GameSurface);
        GameSurface.CaptureMouse();
    }

    private void OnGameSurfaceRightButtonUp(object sender, MouseButtonEventArgs e)
    {
        _panStart = null;
        GameSurface.ReleaseMouseCapture();
    }

    private void OnGameSurfaceMouseMove(object sender, MouseEventArgs e)
    {
        if (_panStart is Point start && e.RightButton == MouseButtonState.Pressed)
        {
            Point now = e.GetPosition(GameSurface);
            _camera.Pan(now - start);
            _panStart = now;
        }
    }

    private void OnGameSurfaceSizeChanged(object sender, SizeChangedEventArgs e)
    {
        StarField.Populate(StarLayer, e.NewSize);
        if (_viewModel.Session is GameSession session)
        {
            _camera.UpdateLimits(e.NewSize, session.World.UniverseRadius);
        }
    }

    // ----- Keyboard ------------------------------------------------------------------------

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Escape:
            case Key.P:
            case Key.Space:
                _viewModel.TogglePause();
                break;
            case Key.R:
                _viewModel.Restart();
                break;
            case Key.F:
                _camera.FollowPlayer = !_camera.FollowPlayer;
                break;
            case Key.OemPlus:
            case Key.Add:
                _camera.ZoomAt(WheelZoomStep, new Point(Viewport.Width / 2, Viewport.Height / 2), Viewport);
                break;
            case Key.OemMinus:
            case Key.Subtract:
                _camera.ZoomAt(1 / WheelZoomStep, new Point(Viewport.Width / 2, Viewport.Height / 2), Viewport);
                break;
            default:
                return;
        }

        e.Handled = true;
    }

    /// <summary>Auto-pause when the window loses focus.</summary>
    private void OnDeactivated(object? sender, EventArgs e) => _viewModel.PauseIfPlaying();
}
