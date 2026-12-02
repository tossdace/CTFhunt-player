namespace ProcessHuntCTF.Shared.Models;

/// <summary>
/// Represents a CTF competition.
/// </summary>
public class Competition
{
    public string CompetitionId { get; set; } = Guid.NewGuid().ToString("N")[..12].ToUpper();
    public string Name { get; set; } = "PROCESS HUNT CTF 2.0";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public CompetitionStatus Status { get; set; } = CompetitionStatus.Created;
    public int DurationMinutes { get; set; } = 15;
    public bool IsDemoMode { get; set; } = false;
    public List<Participant> Participants { get; set; } = new();
    public string WinnerParticipantId { get; set; } = string.Empty;
}

/// <summary>
/// Competition status enumeration.
/// </summary>
public enum CompetitionStatus
{
    Created,
    Running,
    Completed,
    Cancelled
}

/// <summary>
/// Represents a participant in the competition.
/// </summary>
public class Participant
{
    public string ParticipantId { get; set; } = GenerateParticipantId();
    public string? Name { get; set; }
    public string ComputerIdentifier { get; set; } = Environment.MachineName;
    public ChallengeInstance? Challenge { get; set; }
    public ParticipantStatus Status { get; set; } = ParticipantStatus.Registered;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public string? SubmittedFlag { get; set; }
    public bool IsWinner { get; set; } = false;
    public int Rank { get; set; } = 0;

    private static string GenerateParticipantId()
    {
        return "PH" + Guid.NewGuid().ToString("N")[..8].ToUpper();
    }
}

/// <summary>
/// Participant status enumeration.
/// </summary>
public enum ParticipantStatus
{
    Registered,
    ChallengeGenerated,
    ChallengeDeployed,
    Running,
    Submitted,
    Completed,
    Disqualified
}

/// <summary>
/// Represents a unique challenge instance for a participant.
/// </summary>
public class ChallengeInstance
{
    public string ChallengeId { get; set; } = Guid.NewGuid().ToString("N")[..12].ToUpper();
    public string ParticipantId { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public string ChallengeDirectory { get; set; } = string.Empty;
    public string DatFileName { get; set; } = string.Empty;
    public string Flag { get; set; } = string.Empty;
    public string EncodedFlag { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public ChallengeStatus Status { get; set; } = ChallengeStatus.Generated;
    public List<ClueDelivery> DeliveredClues { get; set; } = new();
    public int WorkerProcessId { get; set; } = 0;
    public string WorkerExecutablePath { get; set; } = string.Empty;
}

/// <summary>
/// Challenge status enumeration.
/// </summary>
public enum ChallengeStatus
{
    Generated,
    Deployed,
    Running,
    Completed,
    Expired,
    Reset
}

/// <summary>
/// Represents a delivered clue.
/// </summary>
public class ClueDelivery
{
    public int ClueNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime DeliveredAt { get; set; } = DateTime.UtcNow;
    public bool IsDelivered { get; set; } = false;
}

/// <summary>
/// Represents a flag submission for verification.
/// </summary>
public class FlagSubmission
{
    public string ParticipantId { get; set; } = string.Empty;
    public string SubmittedFlag { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public bool IsValid { get; set; } = false;
    public string VerificationMessage { get; set; } = string.Empty;
}

/// <summary>
/// Scoreboard entry for export/display.
/// </summary>
public class ScoreboardEntry
{
    public int Rank { get; set; }
    public string ParticipantId { get; set; } = string.Empty;
    public string? ParticipantName { get; set; }
    public TimeSpan? CompletionTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? SubmittedAt { get; set; }
    public bool IsWinner { get; set; }
}