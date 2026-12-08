using System.Windows;
using System.Windows.Input;
using Accretion.Core.Game;
using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;
using Accretion.Core.Stages;
using Accretion.Wpf.Infrastructure;

namespace Accretion.Wpf.ViewModels;

public enum GameScreen
{
    Menu,
    Playing,
    Paused,
    Won,
    Lost,
}

/// <summary>
/// Pattern: MVVM. Exposes everything the window shows (screens, HUD values) as bindable
/// properties and every button as a command. It knows nothing about canvases or shapes.
/// </summary>
public sealed class MainViewModel : ViewModelBase
{
    private const double HudRefreshInterval = 0.1;

    private GameSession? _session;
    private GameScreen _screen = GameScreen.Menu;
    private Difficulty _difficulty = Difficulty.Normal;
    private double _hudTimer;

    private string _stageName = string.Empty;
    private string _sizeText = string.Empty;
    private string _timeText = "00:00";
    private double _progress;
    private int _preyCount;
    private int _dangerCount;
    private string _resultTitle = string.Empty;
    private string _resultMessage = string.Empty;

    public MainViewModel()
    {
        StartCommand = new RelayCommand(p => StartGame(p is Difficulty d ? d : Difficulty.Normal));
        RestartCommand = new RelayCommand(() => StartGame(_difficulty));
        NextDifficultyCommand = new RelayCommand(
            () => StartGame(_difficulty + 1),
            () => Screen == GameScreen.Won && _difficulty < Difficulty.Hard);
        ResumeCommand = new RelayCommand(TogglePause, () => Screen == GameScreen.Paused);
        ContinueCommand = new RelayCommand(() => _session?.TogglePause(), () => CanContinue);
        MainMenuCommand = new RelayCommand(ShowMenu);
        QuitCommand = new RelayCommand(() => Application.Current.Shutdown());
    }

    /// <summary>Raised when a new game starts so the view can attach a renderer to the new world.</summary>
    public event EventHandler<GameSession>? SessionStarted;

    public ICommand StartCommand { get; }
    public ICommand RestartCommand { get; }
    public ICommand NextDifficultyCommand { get; }
    public ICommand ResumeCommand { get; }
    public ICommand ContinueCommand { get; }
    public ICommand MainMenuCommand { get; }
    public ICommand QuitCommand { get; }

    public GameSession? Session => _session;

    public GameScreen Screen
    {
        get => _screen;
        private set
        {
            if (SetField(ref _screen, value))
            {
                OnPropertyChanged(nameof(IsMenuVisible));
                OnPropertyChanged(nameof(IsHudVisible));
                OnPropertyChanged(nameof(IsPauseVisible));
                OnPropertyChanged(nameof(IsResultVisible));
                OnPropertyChanged(nameof(IsWin));
                OnPropertyChanged(nameof(CanContinue));
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    public bool IsMenuVisible => Screen == GameScreen.Menu;
    public bool IsHudVisible => Screen is GameScreen.Playing or GameScreen.Paused;
    public bool IsPauseVisible => Screen == GameScreen.Paused;
    public bool IsResultVisible => Screen is GameScreen.Won or GameScreen.Lost;
    public bool IsWin => Screen == GameScreen.Won;
    public bool CanEject => Screen == GameScreen.Playing;

    /// <summary>The main menu was opened from a game that is still in progress.</summary>
    public bool CanContinue => Screen == GameScreen.Menu && _session?.Status == GameStatus.Paused;

    public string StageName { get => _stageName; private set => SetField(ref _stageName, value); }
    public string SizeText { get => _sizeText; private set => SetField(ref _sizeText, value); }
    public string TimeText { get => _timeText; private set => SetField(ref _timeText, value); }
    public double Progress { get => _progress; private set => SetField(ref _progress, value); }
    public int PreyCount { get => _preyCount; private set => SetField(ref _preyCount, value); }
    public int DangerCount { get => _dangerCount; private set => SetField(ref _dangerCount, value); }
    public string ResultTitle { get => _resultTitle; private set => SetField(ref _resultTitle, value); }
    public string ResultMessage { get => _resultMessage; private set => SetField(ref _resultMessage, value); }

    /// <summary>Called by the view once per frame.</summary>
    public void Tick(double realSeconds)
    {
        if (_session is null)
        {
            return;
        }

        _session.Advance(realSeconds);

        _hudTimer += realSeconds;
        if (_hudTimer >= HudRefreshInterval)
        {
            _hudTimer = 0;
            RefreshHud();
        }
    }

    /// <summary>Left click: eject mass towards a point in world coordinates. [SPEC-R12]</summary>
    public bool TryEject(Vec2 worldTarget) => CanEject && _session!.Eject(worldTarget);

    public void TogglePause()
    {
        if (Screen is GameScreen.Playing or GameScreen.Paused)
        {
            _session?.TogglePause();
        }
    }

    /// <summary>Used when the window loses focus so the player is not killed while away.</summary>
    public void PauseIfPlaying()
    {
        if (Screen == GameScreen.Playing)
        {
            _session?.TogglePause();
        }
    }

    public void Restart()
    {
        if (_session is not null)
        {
            StartGame(_difficulty);
        }
    }

    private void StartGame(Difficulty difficulty)
    {
        if (_session is not null)
        {
            _session.StatusChanged -= OnStatusChanged;
        }

        _difficulty = difficulty;
        StageDefinition stage = StageFactory.Create(difficulty);
        _session = new GameSession(stage);
        _session.StatusChanged += OnStatusChanged;

        StageName = stage.Name;
        Screen = GameScreen.Playing;
        RefreshHud();
        SessionStarted?.Invoke(this, _session);
    }

    private void ShowMenu()
    {
        if (Screen is GameScreen.Playing)
        {
            _session?.TogglePause();
        }

        Screen = GameScreen.Menu;
    }

    private void OnStatusChanged(object? sender, GameStatus status)
    {
        RefreshHud();
        Screen = status switch
        {
            GameStatus.Playing => GameScreen.Playing,
            GameStatus.Paused => GameScreen.Paused,
            GameStatus.Won => GameScreen.Won,
            GameStatus.Lost => GameScreen.Lost,
            _ => Screen,
        };

        if (status == GameStatus.Won)
        {
            ResultTitle = "Critical Mass!";
            ResultMessage = $"You grew past size {_session!.Stage.WinRadius:0} in {TimeText}.";
        }
        else if (status == GameStatus.Lost)
        {
            ResultTitle = "Absorbed";
            ResultMessage = "Your orb was completely absorbed. Avoid red orbs and the edge of the universe.";
        }
    }

    private void RefreshHud()
    {
        if (_session is null)
        {
            return;
        }

        PlayerOrb player = _session.Player;
        SizeText = $"{player.Radius:0.0} / {_session.Stage.WinRadius:0}";
        Progress = _session.Progress;

        var time = TimeSpan.FromSeconds(_session.World.ElapsedTime);
        TimeText = $"{(int)time.TotalMinutes:00}:{time.Seconds:00}";

        int prey = 0;
        int danger = 0;
        foreach (Orb orb in _session.World.Orbs)
        {
            if (orb.Kind != OrbKind.Enemy) continue;
            if (ThreatEvaluator.Evaluate(orb, player) == Threat.Prey) prey++;
            else danger++;
        }

        PreyCount = prey;
        DangerCount = danger;
    }
}
