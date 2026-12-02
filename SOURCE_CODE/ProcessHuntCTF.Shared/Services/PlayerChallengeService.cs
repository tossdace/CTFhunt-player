namespace ProcessHuntCTF.Shared.Services;

using ProcessHuntCTF.Shared.Models;
using ProcessHuntCTF.Shared.Configuration;
using ProcessHuntCTF.Shared.Utilities;
using Newtonsoft.Json;

/// <summary>
/// Runs the challenge on the participant's computer (PLAYER application).
/// </summary>
public class PlayerChallengeService : IDisposable
{
    private readonly PlayerConfig _config;
    private readonly ChallengeInstance _challenge;
    private readonly ChallengeManager _challengeManager;
    private readonly ChallengeTimerService _timerService;
    private readonly string _playerDataDirectory;
    private bool _disposed = false;

    public event Action<string, string>? ClueReceived; // title, message
    public event Action<TimeSpan>? TimerUpdated;
    public event Action? ChallengeCompleted;
    public event Action<string>? ErrorOccurred;

    public PlayerChallengeService(PlayerConfig config, ChallengeInstance challenge, string playerDataDirectory)
    {
        _config = config;
        _challenge = challenge;
        _playerDataDirectory = playerDataDirectory;
        
        _challengeManager = new ChallengeManager(config, playerDataDirectory);
        _timerService = new ChallengeTimerService(config);
        
        _timerService.ClueTriggered += OnClueTriggered;
        _timerService.TimerTick += OnTimerTick;
        _timerService.TimeExpired += OnTimeExpired;
    }

    public ChallengeInstance Challenge => _challenge;

    public void StartChallenge(string workerExecutablePath)
    {
        try
        {
            // Deploy challenge files
            var deployResult = _challengeManager.DeployChallenge(_challenge, workerExecutablePath);
            if (!deployResult.Success)
            {
                ErrorOccurred?.Invoke($"Failed to deploy challenge: {deployResult.ErrorMessage}");
                return;
            }

            // Start worker process
            var startResult = _challengeManager.StartWorkerProcess(_challenge);
            if (!startResult.Success)
            {
                ErrorOccurred?.Invoke($"Failed to start worker process: {startResult.ErrorMessage}");
                return;
            }

            _challenge.Status = ChallengeStatus.Running;
            _challenge.StartedAt = DateTime.UtcNow;
            
            // Start timer
            _timerService.Start();
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"Error starting challenge: {ex.Message}");
        }
    }

    public void StopChallenge()
    {
        _timerService.Stop();
        _challengeManager.StopWorkerProcess(_challenge);
        _challenge.Status = ChallengeStatus.Completed;
        _challenge.CompletedAt = DateTime.UtcNow;
    }

    public void PauseChallenge()
    {
        _timerService.Pause();
    }

    public void ResumeChallenge()
    {
        _timerService.Resume();
    }

    public TimeSpan GetElapsedTime() => _timerService.GetElapsedTime();
    public TimeSpan GetRemainingTime() => _timerService.GetRemainingTime();
    public bool IsRunning => _timerService.IsRunning;
    public bool IsExpired => _timerService.IsExpired;

    private void OnClueTriggered(ClueDelivery clue)
    {
        ClueReceived?.Invoke(clue.Title, clue.Message);
    }

    private void OnTimerTick(TimeSpan elapsed)
    {
        TimerUpdated?.Invoke(elapsed);
    }

    private void OnTimeExpired()
    {
        ChallengeCompleted?.Invoke();
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _timerService.ClueTriggered -= OnClueTriggered;
            _timerService.TimerTick -= OnTimerTick;
            _timerService.TimeExpired -= OnTimeExpired;
            _timerService.Dispose();
            _disposed = true;
        }
    }
}

/// <summary>
/// Handles loading/saving player challenge state.
/// </summary>
public class PlayerStateManager
{
    private readonly string _stateFile;

    public PlayerStateManager(string playerDataDirectory)
    {
        _stateFile = Path.Combine(playerDataDirectory, "player_state.json");
    }

    public void SaveState(ChallengeInstance challenge, PlayerConfig config)
    {
        var state = new
        {
            Challenge = challenge,
            Config = config,
            SavedAt = DateTime.UtcNow
        };

        var json = JsonConvert.SerializeObject(state, Formatting.Indented);
        File.WriteAllText(_stateFile, json);
    }

    public (ChallengeInstance? challenge, PlayerConfig? config) LoadState()
    {
        if (!File.Exists(_stateFile))
            return (null, null);

        try
        {
            var json = File.ReadAllText(_stateFile);
            var state = JsonConvert.DeserializeAnonymousType(json, new { Challenge = (ChallengeInstance?)null, Config = (PlayerConfig?)null });
            return (state?.Challenge, state?.Config);
        }
        catch
        {
            return (null, null);
        }
    }

    public void ClearState()
    {
        if (File.Exists(_stateFile))
            File.Delete(_stateFile);
    }
}