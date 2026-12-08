using System.Windows.Media;

namespace Accretion.Wpf.Infrastructure;

/// <summary>
/// Pattern: Game Loop. Hooks WPF's per-frame <see cref="CompositionTarget.Rendering"/> event
/// and reports the real time elapsed since the previous frame.
/// </summary>
public sealed class GameLoop
{
    private TimeSpan _lastRenderingTime = TimeSpan.MinValue;
    private bool _running;

    /// <summary>Raised once per rendered frame with the elapsed time in seconds.</summary>
    public event Action<double>? Tick;

    public void Start()
    {
        if (_running)
        {
            return;
        }

        _running = true;
        _lastRenderingTime = TimeSpan.MinValue;
        CompositionTarget.Rendering += OnRendering;
    }

    public void Stop()
    {
        if (!_running)
        {
            return;
        }

        _running = false;
        CompositionTarget.Rendering -= OnRendering;
    }

    private void OnRendering(object? sender, EventArgs e)
    {
        TimeSpan now = ((RenderingEventArgs)e).RenderingTime;

        // WPF may raise Rendering more than once for the same frame.
        if (now == _lastRenderingTime)
        {
            return;
        }

        double elapsed = _lastRenderingTime == TimeSpan.MinValue ? 0 : (now - _lastRenderingTime).TotalSeconds;
        _lastRenderingTime = now;
        Tick?.Invoke(elapsed);
    }
}
