namespace ProcessHuntCTF.Shared.Configuration;

/// <summary>
/// HOST application configuration.
/// </summary>
public class HostConfig
{
    public string CompetitionName { get; set; } = "PROCESS HUNT CTF 2.0";
    public int DefaultDurationMinutes { get; set; } = 15;
    public string DataDirectory { get; set; } = "Data";
    public string AnswerKeysDirectory { get; set; } = "AnswerKeys";
    public string ScoreboardDirectory { get; set; } = "Scoreboard";
    public string LogsDirectory { get; set; } = "Logs";
    public bool EnableNetworkVerification { get; set; } = false;
    public string NetworkHost { get; set; } = "127.0.0.1";
    public int NetworkPort { get; set; } = 8080;
    public bool AutoSaveResults { get; set; } = true;
    public int DemoModeAccelerator { get; set; } = 15; // 15x speed for demo
}

/// <summary>
/// PLAYER application configuration.
/// </summary>
public class PlayerConfig
{
    public string ApplicationName { get; set; } = "ProcessHunt";
    public int ChallengeDurationMinutes { get; set; } = 15;
    public string ChallengeDirectoryPrefix { get; set; } = "GameCache_";
    public List<string> FictionalProcessNames { get; set; } = new()
    {
        "GameCacheWorker",
        "PixelShaderHelper",
        "TextureIndexDemo",
        "FrameSyncWorker",
        "RenderCacheDemo",
        "AudioCacheHelper",
        "AssetLoaderDemo",
        "GameTelemetryDemo",
        "ShaderCompileWorker",
        "LauncherCacheHelper"
    };
    public List<ClueSchedule> ClueSchedule { get; set; } = new()
    {
        new ClueSchedule { TimeOffsetMinutes = 0, Title = "CTF HAS STARTED!", Message = "A suspicious process has appeared on this computer.\n\nYou have 15 minutes to identify it, trace its executable location, investigate the evidence file and recover your unique CTF flag.\n\nYou may use Task Manager, File Explorer and built-in Windows tools.\n\nInvestigate. Trace. Recover.\n\nYour timer starts now.", IsOpeningPopup = true },
        new ClueSchedule { TimeOffsetMinutes = 5, Title = "INVESTIGATION CLUE 1", Message = "Your first step is to investigate what is currently running on this computer.\n\nHave you checked Task Manager?" },
        new ClueSchedule { TimeOffsetMinutes = 10, Title = "INVESTIGATION CLUE 2", Message = "Not every process has an obvious name.\n\nLook for something unfamiliar that appeared when the challenge started." },
        new ClueSchedule { TimeOffsetMinutes = 12, Title = "INVESTIGATION CLUE 3", Message = "Maybe you can right-click the suspicious program and find where it is located?" },
        new ClueSchedule { TimeOffsetMinutes = 13.5, Title = "INVESTIGATION CLUE 4", Message = "The flag code might be hiding inside a file with the .dat extension.\n\nHave you investigated the files near the suspicious program?" },
        new ClueSchedule { TimeOffsetMinutes = 15, Title = "CHALLENGE COMPLETED", Message = "Time is up!\n\nThe intended investigation route was:\n\nTask Manager → Details → Identify suspicious process → Right-click → Open file location → Find the .dat file → Decode the flag.\n\nSubmit any recovered flag to the presenter if submissions are still being accepted.\n\nThe challenge is now closed.", IsClosingPopup = true }
    };
    public bool EnableDemoMode { get; set; } = false;
    public int DemoModeAccelerator { get; set; } = 15;
}

/// <summary>
/// Individual clue schedule entry.
/// </summary>
public class ClueSchedule
{
    public double TimeOffsetMinutes { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsOpeningPopup { get; set; } = false;
    public bool IsClosingPopup { get; set; } = false;
}