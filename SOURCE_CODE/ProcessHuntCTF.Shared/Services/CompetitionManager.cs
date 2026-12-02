namespace ProcessHuntCTF.Shared.Services;

using ProcessHuntCTF.Shared.Models;
using ProcessHuntCTF.Shared.Configuration;
using ProcessHuntCTF.Shared.Utilities;
using Newtonsoft.Json;
using CsvHelper;
using System.Globalization;

/// <summary>
/// Manages the competition lifecycle from the HOST perspective.
/// </summary>
public class CompetitionManager
{
    private readonly HostConfig _config;
    private readonly string _dataDirectory;
    private readonly string _answerKeysDirectory;
    private readonly string _scoreboardDirectory;
    private readonly string _logsDirectory;
    private Competition? _currentCompetition;
    private readonly object _lock = new();

    public CompetitionManager(HostConfig config, string baseDirectory)
    {
        _config = config;
        _dataDirectory = Path.Combine(baseDirectory, config.DataDirectory);
        _answerKeysDirectory = Path.Combine(baseDirectory, config.AnswerKeysDirectory);
        _scoreboardDirectory = Path.Combine(baseDirectory, config.ScoreboardDirectory);
        _logsDirectory = Path.Combine(baseDirectory, config.LogsDirectory);

        EnsureDirectories();
    }

    public Competition? CurrentCompetition => _currentCompetition;

    public Competition CreateCompetition(string name = "PROCESS HUNT CTF 2.0", int durationMinutes = 15, bool isDemoMode = false)
    {
        lock (_lock)
        {
            _currentCompetition = new Competition
            {
                Name = name,
                DurationMinutes = durationMinutes,
                IsDemoMode = isDemoMode,
                Status = CompetitionStatus.Created
            };

            SaveCompetition();
            LogEvent($"Competition created: {_currentCompetition.CompetitionId}");
            return _currentCompetition;
        }
    }

    public Participant AddParticipant(string? name = null, string? computerId = null)
    {
        lock (_lock)
        {
            if (_currentCompetition == null)
                throw new InvalidOperationException("No active competition");

            var participant = new Participant
            {
                Name = name,
                ComputerIdentifier = computerId ?? Environment.MachineName
            };

            _currentCompetition.Participants.Add(participant);
            SaveCompetition();
            LogEvent($"Participant added: {participant.ParticipantId} ({participant.Name ?? "unnamed"})");
            return participant;
        }
    }

    public ChallengeInstance GenerateChallengeForParticipant(string participantId, PlayerConfig playerConfig)
    {
        lock (_lock)
        {
            if (_currentCompetition == null)
                throw new InvalidOperationException("No active competition");

            var participant = _currentCompetition.Participants.FirstOrDefault(p => p.ParticipantId == participantId);
            if (participant == null)
                throw new ArgumentException($"Participant {participantId} not found");

            var challengeManager = new ChallengeManager(playerConfig);
            var challenge = challengeManager.GenerateChallenge(participantId);
            
            participant.Challenge = challenge;
            participant.Status = ParticipantStatus.ChallengeGenerated;
            
            // Save answer key to private directory
            SaveAnswerKey(participantId, challenge);
            
            SaveCompetition();
            LogEvent($"Challenge generated for participant: {participantId}");
            return challenge;
        }
    }

    public void StartCompetition()
    {
        lock (_lock)
        {
            if (_currentCompetition == null)
                throw new InvalidOperationException("No active competition");

            _currentCompetition.Status = CompetitionStatus.Running;
            _currentCompetition.StartedAt = DateTime.UtcNow;
            
            foreach (var p in _currentCompetition.Participants)
            {
                if (p.Status == ParticipantStatus.ChallengeGenerated || p.Status == ParticipantStatus.ChallengeDeployed)
                {
                    p.Status = ParticipantStatus.Running;
                    p.StartedAt = DateTime.UtcNow;
                }
            }
            
            SaveCompetition();
            LogEvent($"Competition started: {_currentCompetition.CompetitionId}");
        }
    }

    public void EndCompetition()
    {
        lock (_lock)
        {
            if (_currentCompetition == null)
                return;

            _currentCompetition.Status = CompetitionStatus.Completed;
            _currentCompetition.EndedAt = DateTime.UtcNow;
            
            // Finalize rankings
            FinalizeRankings();
            
            SaveCompetition();
            ExportScoreboard();
            LogEvent($"Competition ended: {_currentCompetition.CompetitionId}");
        }
    }

    public FlagSubmission VerifyFlag(string participantId, string submittedFlag)
    {
        lock (_lock)
        {
            if (_currentCompetition == null)
                throw new InvalidOperationException("No active competition");

            var participant = _currentCompetition.Participants.FirstOrDefault(p => p.ParticipantId == participantId);
            if (participant == null)
            {
                return new FlagSubmission
                {
                    ParticipantId = participantId,
                    SubmittedFlag = submittedFlag,
                    IsValid = false,
                    VerificationMessage = "Participant not found"
                };
            }

            if (participant.Challenge == null)
            {
                return new FlagSubmission
                {
                    ParticipantId = participantId,
                    SubmittedFlag = submittedFlag,
                    IsValid = false,
                    VerificationMessage = "No challenge assigned to participant"
                };
            }

            // Check for duplicate submission
            if (!string.IsNullOrEmpty(participant.SubmittedFlag))
            {
                return new FlagSubmission
                {
                    ParticipantId = participantId,
                    SubmittedFlag = submittedFlag,
                    IsValid = false,
                    VerificationMessage = "Flag already submitted for this participant"
                };
            }

            var isValid = CryptoUtilities.IsValidFlagFormat(submittedFlag) && 
                         submittedFlag.Equals(participant.Challenge.Flag, StringComparison.Ordinal);

            var submission = new FlagSubmission
            {
                ParticipantId = participantId,
                SubmittedFlag = submittedFlag,
                IsValid = isValid,
                VerificationMessage = isValid ? "Valid flag!" : "Invalid flag"
            };

            if (isValid)
            {
                participant.SubmittedFlag = submittedFlag;
                participant.SubmittedAt = DateTime.UtcNow;
                participant.Status = ParticipantStatus.Submitted;
                
                // Check if this is the first valid submission (winner)
                var existingWinner = _currentCompetition.Participants.FirstOrDefault(p => p.IsWinner);
                if (existingWinner == null)
                {
                    participant.IsWinner = true;
                    participant.Rank = 1;
                    _currentCompetition.WinnerParticipantId = participantId;
                    submission.VerificationMessage = "Valid flag! WINNER!";
                }
                else
                {
                    // Determine rank based on submission time
                    var earlierSubmissions = _currentCompetition.Participants
                        .Where(p => p.IsWinner || (p.SubmittedAt.HasValue && p.SubmittedAt < participant.SubmittedAt))
                        .Count();
                    participant.Rank = earlierSubmissions + 1;
                }
            }
            else
            {
                participant.Status = ParticipantStatus.Completed;
            }

            SaveCompetition();
            LogEvent($"Flag verification for {participantId}: {(isValid ? "VALID" : "INVALID")}");
            return submission;
        }
    }

    public void ResetParticipantChallenge(string participantId, PlayerConfig playerConfig)
    {
        lock (_lock)
        {
            if (_currentCompetition == null)
                throw new InvalidOperationException("No active competition");

            var participant = _currentCompetition.Participants.FirstOrDefault(p => p.ParticipantId == participantId);
            if (participant == null || participant.Challenge == null)
                throw new ArgumentException($"Participant {participantId} not found or has no challenge");

            var challengeManager = new ChallengeManager(playerConfig);
            var newChallenge = challengeManager.ResetChallenge(participant.Challenge, ""); // Worker path not needed for reset
            
            participant.Challenge = newChallenge;
            participant.Status = ParticipantStatus.ChallengeGenerated;
            participant.SubmittedFlag = null;
            participant.SubmittedAt = null;
            participant.IsWinner = false;
            participant.Rank = 0;
            
            // Save new answer key
            SaveAnswerKey(participantId, newChallenge);
            
            SaveCompetition();
            LogEvent($"Challenge reset for participant: {participantId}");
        }
    }

    public void RemoveParticipant(string participantId)
    {
        lock (_lock)
        {
            if (_currentCompetition == null)
                return;

            var participant = _currentCompetition.Participants.FirstOrDefault(p => p.ParticipantId == participantId);
            if (participant != null)
            {
                _currentCompetition.Participants.Remove(participant);
                SaveCompetition();
                LogEvent($"Participant removed: {participantId}");
            }
        }
    }

    public List<ScoreboardEntry> GetScoreboard()
    {
        lock (_lock)
        {
            if (_currentCompetition == null)
                return new List<ScoreboardEntry>();

            var entries = _currentCompetition.Participants
                .OrderBy(p => p.Rank > 0 ? p.Rank : int.MaxValue)
                .ThenBy(p => p.SubmittedAt ?? DateTime.MaxValue)
                .Select((p, index) => new ScoreboardEntry
                {
                    Rank = p.Rank > 0 ? p.Rank : index + 1,
                    ParticipantId = p.ParticipantId,
                    ParticipantName = p.Name,
                    CompletionTime = p.SubmittedAt.HasValue && p.StartedAt.HasValue 
                        ? p.SubmittedAt.Value - p.StartedAt.Value 
                        : null,
                    Status = p.IsWinner ? "WINNER" : (p.SubmittedAt.HasValue ? "SUBMITTED" : "NO SUBMISSION"),
                    SubmittedAt = p.SubmittedAt,
                    IsWinner = p.IsWinner
                })
                .ToList();

            return entries;
        }
    }

    public void ExportScoreboard()
    {
        lock (_lock)
        {
            if (_currentCompetition == null)
                return;

            var entries = GetScoreboard();
            var csvPath = Path.Combine(_scoreboardDirectory, $"Results_{_currentCompetition.CompetitionId}.csv");
            
            using var writer = new StreamWriter(csvPath);
            using var csv = new CsvHelper.CsvWriter(writer, CultureInfo.InvariantCulture);
            
            csv.WriteRecords(entries);
            
            LogEvent($"Scoreboard exported to: {csvPath}");
        }
    }

    public void LoadCompetition(string competitionId)
    {
        lock (_lock)
        {
            var filePath = Path.Combine(_dataDirectory, $"Competition_{competitionId}.json");
            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                _currentCompetition = JsonConvert.DeserializeObject<Competition>(json);
                LogEvent($"Competition loaded: {competitionId}");
            }
        }
    }

    public List<string> GetSavedCompetitions()
    {
        var files = Directory.GetFiles(_dataDirectory, "Competition_*.json");
        return files.Select(f => Path.GetFileNameWithoutExtension(f).Replace("Competition_", "")).ToList();
    }

    private void SaveCompetition()
    {
        if (_currentCompetition == null) return;

        var filePath = Path.Combine(_dataDirectory, $"Competition_{_currentCompetition.CompetitionId}.json");
        var json = JsonConvert.SerializeObject(_currentCompetition, Formatting.Indented);
        File.WriteAllText(filePath, json);
    }

    private void SaveAnswerKey(string participantId, ChallengeInstance challenge)
    {
        var answerKey = new
        {
            ParticipantId = participantId,
            ChallengeId = challenge.ChallengeId,
            ProcessName = challenge.ProcessName,
            ChallengeDirectory = challenge.ChallengeDirectory,
            DatFileName = challenge.DatFileName,
            Flag = challenge.Flag,
            EncodedFlag = challenge.EncodedFlag,
            GeneratedAt = DateTime.UtcNow
        };

        var filePath = Path.Combine(_answerKeysDirectory, $"AnswerKey_{participantId}.json");
        var json = JsonConvert.SerializeObject(answerKey, Formatting.Indented);
        File.WriteAllText(filePath, json);
    }

    public Dictionary<string, object>? GetAnswerKey(string participantId)
    {
        var filePath = Path.Combine(_answerKeysDirectory, $"AnswerKey_{participantId}.json");
        if (File.Exists(filePath))
        {
            var json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<Dictionary<string, object>>(json);
        }
        return null;
    }

    private void FinalizeRankings()
    {
        if (_currentCompetition == null) return;

        var submittedParticipants = _currentCompetition.Participants
            .Where(p => p.SubmittedAt.HasValue)
            .OrderBy(p => p.SubmittedAt)
            .ToList();

        for (int i = 0; i < submittedParticipants.Count; i++)
        {
            if (!submittedParticipants[i].IsWinner)
            {
                submittedParticipants[i].Rank = i + 1;
            }
        }

        var nonSubmitted = _currentCompetition.Participants
            .Where(p => !p.SubmittedAt.HasValue)
            .ToList();

        for (int i = 0; i < nonSubmitted.Count; i++)
        {
            nonSubmitted[i].Rank = submittedParticipants.Count + i + 1;
        }
    }

    private void EnsureDirectories()
    {
        Directory.CreateDirectory(_dataDirectory);
        Directory.CreateDirectory(_answerKeysDirectory);
        Directory.CreateDirectory(_scoreboardDirectory);
        Directory.CreateDirectory(_logsDirectory);
    }

    private void LogEvent(string message)
    {
        var logPath = Path.Combine(_logsDirectory, $"HostLog_{DateTime.UtcNow:yyyyMMdd}.txt");
        var logEntry = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] {message}";
        File.AppendAllText(logPath, logEntry + Environment.NewLine);
    }
}