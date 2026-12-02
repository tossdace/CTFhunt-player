namespace ProcessHuntCTF.Shared.Services;

using ProcessHuntCTF.Shared.Models;
using ProcessHuntCTF.Shared.Configuration;

/// <summary>
/// Manages the challenge timer and clue delivery schedule.
/// Uses a monotonic timer (Stopwatch) to ensure accuracy regardless of system clock changes.
/// </summary>
public class ChallengeTimerService : IDisposable
{
    private readonly System.Diagnostics.Stopwatch _stopwatch = new();
    private readonly Timer _timer;
    private readonly List<ClueSchedule> _clueSchedule;
    private readonly bool _isDemoMode;
    private readonly int _demoAccelerator;
    private readonly object _lock = new();
    
    private int _nextClueIndex = 0;
    private bool _isRunning = false;
    private double _totalDurationMinutes = 15;
    private double _elapsedAtPause = 0;

    public event Action<ClueDelivery>? ClueTriggered;
    public event Action? TimeExpired;
    public event Action<TimeSpan>? TimerTick;

    public ChallengeTimerService(PlayerConfig config)
    {
        _clueSchedule = config.ClueSchedule.OrderBy(c => c.TimeOffsetMinutes).ToList();
        _isDemoMode = config.EnableDemoMode;
        _demoAccelerator = config.DemoModeAccelerator > 0 ? config.DemoModeAccelerator : 1;
        _totalDurationMinutes = config.ChallengeDurationMinutes;
        
        _timer = new Timer(TimerCallback, null, Timeout.Infinite, Timeout.Infinite);
    }

    public ChallengeTimerService(double durationMinutes, List<ClueSchedule> clueSchedule, bool isDemoMode = false, int demoAccelerator = 15)
    {
        _clueSchedule = clueSchedule.OrderBy(c => c.TimeOffsetMinutes).ToList();
        _isDemoMode = isDemoMode;
        _demoAccelerator = demoAccelerator > 0 ? demoAccelerator : 1;
        _totalDurationMinutes = durationMinutes;
        
        _timer = new Timer(TimerCallback, null, Timeout.Infinite, Timeout.Infinite);
    }

    public void Start()
    {
        lock (_lock)
        {
            if (_isRunning) return;
            
            _stopwatch.Start();
            _isRunning = true;
            _nextClueIndex = 0;
            
            // Check for immediate clues (time offset 0)
            CheckAndDeliverClues();
            
            // Start timer with 100ms interval for smooth updates
            var interval = _isDemoMode ? 50 : 100;
            _timer.Change(interval, interval);
        }
    }

    public void Pause()
    {
        lock (_lock)
        {
            if (!_isRunning) return;
            
            _stopwatch.Stop();
            _elapsedAtPause = _stopwatch.Elapsed.TotalMinutes;
            _isRunning = false;
            _timer.Change(Timeout.Infinite, Timeout.Infinite);
        }
    }

    public void Resume()
    {
        lock (_lock)
        {
            if (_isRunning) return;
            
            _stopwatch.Start();
            _isRunning = true;
            var interval = _isDemoMode ? 50 : 100;
            _timer.Change(interval, interval);
        }
    }

    public void Stop()
    {
        lock (_lock)
        {
            _stopwatch.Stop();
            _isRunning = false;
            _timer.Change(Timeout.Infinite, Timeout.Infinite);
        }
    }

    public void Reset()
    {
        lock (_lock)
        {
            _stopwatch.Reset();
            _elapsedAtPause = 0;
            _nextClueIndex = 0;
            _isRunning = false;
            _timer.Change(Timeout.Infinite, Timeout.Infinite);
        }
    }

    public TimeSpan GetElapsedTime()
    {
        lock (_lock)
        {
            if (_isRunning)
                return _stopwatch.Elapsed;
            return TimeSpan.FromMinutes(_elapsedAtPause);
        }
    }

    public TimeSpan GetRemainingTime()
    {
        var elapsed = GetElapsedTime();
        var total = TimeSpan.FromMinutes(_totalDurationMinutes);
        var remaining = total - elapsed;
        return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
    }

    public double GetElapsedMinutes()
    {
        return GetElapsedTime().TotalMinutes;
    }

    public bool IsRunning => _isRunning;
    public bool IsExpired => GetRemainingTime() <= TimeSpan.Zero;

    private void TimerCallback(object? state)
    {
        lock (_lock)
        {
            if (!_isRunning) return;
            
            var elapsed = _stopwatch.Elapsed;
            TimerTick?.Invoke(elapsed);
            
            CheckAndDeliverClues();
            
            if (IsExpired)
            {
                _isRunning = false;
                _timer.Change(Timeout.Infinite, Timeout.Infinite);
                TimeExpired?.Invoke();
            }
        }
    }

    private void CheckAndDeliverClues()
    {
        var elapsedMinutes = GetElapsedMinutes();
        
        while (_nextClueIndex < _clueSchedule.Count)
        {
            var clue = _clueSchedule[_nextClueIndex];
            var triggerTime = _isDemoMode ? clue.TimeOffsetMinutes / _demoAccelerator : clue.TimeOffsetMinutes;
            
            if (elapsedMinutes >= triggerTime)
            {
                var delivery = new ClueDelivery
                {
                    ClueNumber = _nextClueIndex + 1,
                    Title = clue.Title,
                    Message = clue.Message,
                    DeliveredAt = DateTime.UtcNow,
                    IsDelivered = true
                };
                
                ClueTriggered?.Invoke(delivery);
                _nextClueIndex++;
            }
            else
            {
                break;
            }
        }
    }

    public List<ClueDelivery> GetDeliveredClues()
    {
        lock (_lock)
        {
            var delivered = new List<ClueDelivery>();
            var elapsedMinutes = GetElapsedMinutes();
            
            for (int i = 0; i < _nextClueIndex && i < _clueSchedule.Count; i++)
            {
                var clue = _clueSchedule[i];
                var triggerTime = _isDemoMode ? clue.TimeOffsetMinutes / _demoAccelerator : clue.TimeOffsetMinutes;
                
                delivered.Add(new ClueDelivery
                {
                    ClueNumber = i + 1,
                    Title = clue.Title,
                    Message = clue.Message,
                    DeliveredAt = DateTime.UtcNow, // Approximate
                    IsDelivered = true
                });
            }
            
            return delivered;
        }
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }
}