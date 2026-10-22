using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;

namespace okno;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private int _remainingSeconds = 25 * 60;
    private int _totalPhaseSeconds = 25 * 60;
    private int _workDurationMinutes = 25;
    private int _breakDurationMinutes = 5;
    private int _completedCycles = 0;
    private bool _isRunning = false;
    private bool _isWorkPhase = true;
    private readonly List<string> _history = new();

    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += Timer_Tick;

        StartPauseButton.Click += StartPauseButton_Click;
        ResetButton.Click += ResetButton_Click;

        WorkDurationInput.ValueChanged += WorkDurationInput_ValueChanged;
        BreakDurationInput.ValueChanged += BreakDurationInput_ValueChanged;

        HistoryList.ItemsSource = _history.ToArray();

        UpdateDisplay();
    }

    private void StartPauseButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_isRunning)
        {
            _timer.Stop();
            _isRunning = false;
            StartPauseButton.Content = "Start";
            StatusMessageText.Text = _isWorkPhase
                ? "Wstrzymano czas pracy"
                : "Wstrzymano czas przerwy";
        }
        else
        {
            if (_remainingSeconds <= 0)
            {
                _remainingSeconds = (_isWorkPhase ? _workDurationMinutes : _breakDurationMinutes) * 60;
                _totalPhaseSeconds = _remainingSeconds;
            }

            _timer.Start();
            _isRunning = true;
            StartPauseButton.Content = "Pauza";
            StatusMessageText.Text = _isWorkPhase
                ? "Trwa czas pracy — pełne skupienie!"
                : "Trwa czas przerwy — zrelaksuj się!";
        }

        UpdateDisplay();
    }

    private void ResetButton_Click(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _isWorkPhase = true;
        _completedCycles = 0;

        if (WorkDurationInput.Value.HasValue)
        {
            _workDurationMinutes = Math.Max(1, (int)WorkDurationInput.Value.Value);
        }

        if (BreakDurationInput.Value.HasValue)
        {
            _breakDurationMinutes = Math.Max(1, (int)BreakDurationInput.Value.Value);
        }

        _remainingSeconds = _workDurationMinutes * 60;
        _totalPhaseSeconds = _remainingSeconds;

        StartPauseButton.Content = "Start";
        StatusMessageText.Text = "Zresetowano minutnik — gotowy do rozpoczęcia";

        UpdateDisplay();
    }

    private void WorkDurationInput_ValueChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        if (WorkDurationInput.Value.HasValue)
        {
            _workDurationMinutes = Math.Max(1, (int)WorkDurationInput.Value.Value);

            // If timer is not running and we are in Work phase, update display immediately
            if (!_isRunning && _isWorkPhase)
            {
                _remainingSeconds = _workDurationMinutes * 60;
                _totalPhaseSeconds = _remainingSeconds;
                UpdateDisplay();
            }
        }
    }

    private void BreakDurationInput_ValueChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        if (BreakDurationInput.Value.HasValue)
        {
            _breakDurationMinutes = Math.Max(1, (int)BreakDurationInput.Value.Value);

            // If timer is not running and we are in Break phase, update display immediately
            if (!_isRunning && !_isWorkPhase)
            {
                _remainingSeconds = _breakDurationMinutes * 60;
                _totalPhaseSeconds = _remainingSeconds;
                UpdateDisplay();
            }
        }
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        if (_remainingSeconds > 0)
        {
            _remainingSeconds--;
            UpdateDisplay();
            return;
        }

        // Current phase countdown reached 0:
        if (_isWorkPhase)
        {
            // Work finished -> Break starts automatically and continues counting down
            _isWorkPhase = false;
            _remainingSeconds = _breakDurationMinutes * 60;
            _totalPhaseSeconds = _remainingSeconds;
            StatusMessageText.Text = "Czas pracy minął! Rozpoczęto przerwę.";
        }
        else
        {
            // Break finished -> completed cycle incremented, Work starts automatically
            _completedCycles++;

            _history.Add($"{DateTime.Now:HH:mm} — cykl {_completedCycles}");
            HistoryList.ItemsSource = _history.ToArray();

            _isWorkPhase = true;
            _remainingSeconds = _workDurationMinutes * 60;
            _totalPhaseSeconds = _remainingSeconds;
            StatusMessageText.Text = $"Cykl ukończony! Rozpoczęto kolejny czas pracy (cykl {_completedCycles + 1}).";
        }

        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        int minutes = _remainingSeconds / 60;
        int seconds = _remainingSeconds % 60;

        TimeDisplay.Text = $"{minutes:D2}:{seconds:D2}";
        CyclesDisplay.Text = _completedCycles.ToString();

        PhaseProgressBar.Maximum = _totalPhaseSeconds > 0 ? _totalPhaseSeconds : 1;
        int elapsed = _totalPhaseSeconds - _remainingSeconds;
        PhaseProgressBar.Value = Math.Clamp(elapsed, 0, PhaseProgressBar.Maximum);

        if (_isWorkPhase)
        {
            PhaseText.Text = "TRYB: PRACA";
            PhaseText.Foreground = new SolidColorBrush(Color.Parse("#FDA4AF"));
            PhaseBadge.Background = new SolidColorBrush(Color.Parse("#3B1824"));
            PhaseBadge.BorderBrush = new SolidColorBrush(Color.Parse("#F43F5E"));
            PhaseIndicatorDot.Fill = new SolidColorBrush(Color.Parse("#F43F5E"));
            PhaseProgressBar.Foreground = new SolidColorBrush(Color.Parse("#F43F5E"));

            if (_isRunning)
            {
                StartPauseButton.Background = new SolidColorBrush(Color.Parse("#BE123C"));
            }
            else
            {
                StartPauseButton.Background = new SolidColorBrush(Color.Parse("#E11D48"));
            }
        }
        else
        {
            PhaseText.Text = "TRYB: PRZERWA";
            PhaseText.Foreground = new SolidColorBrush(Color.Parse("#6EE7B7"));
            PhaseBadge.Background = new SolidColorBrush(Color.Parse("#064E3B"));
            PhaseBadge.BorderBrush = new SolidColorBrush(Color.Parse("#10B981"));
            PhaseIndicatorDot.Fill = new SolidColorBrush(Color.Parse("#10B981"));
            PhaseProgressBar.Foreground = new SolidColorBrush(Color.Parse("#10B981"));

            if (_isRunning)
            {
                StartPauseButton.Background = new SolidColorBrush(Color.Parse("#047857"));
            }
            else
            {
                StartPauseButton.Background = new SolidColorBrush(Color.Parse("#059669"));
            }
        }
    }
}