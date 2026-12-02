namespace ProcessHuntCTF.Shared.Services;

using ProcessHuntCTF.Shared.Models;
using ProcessHuntCTF.Shared.Configuration;
using ProcessHuntCTF.Shared.Utilities;
using Newtonsoft.Json;
using System.Diagnostics;

/// <summary>
/// Manages challenge instance generation, deployment, and cleanup.
/// </summary>
public class ChallengeManager
{
    private readonly PlayerConfig _config;
    private readonly string _baseChallengeDirectory;

    public ChallengeManager(PlayerConfig config, string? baseChallengeDirectory = null)
    {
        _config = config;
        _baseChallengeDirectory = baseChallengeDirectory ?? GetDefaultChallengeBaseDirectory();
    }

    /// <summary>
    /// Generates a complete challenge instance for a participant.
    /// </summary>
    public ChallengeInstance GenerateChallenge(string participantId, string? customProcessName = null)
    {
        var challenge = new ChallengeInstance
        {
            ParticipantId = participantId,
            ProcessName = customProcessName ?? CryptoUtilities.SelectRandomProcessName(_config.FictionalProcessNames),
            ChallengeDirectory = CryptoUtilities.GenerateChallengeDirectoryName(_config.ChallengeDirectoryPrefix),
            DatFileName = CryptoUtilities.GenerateDatFileName(),
            Flag = CryptoUtilities.GenerateFlag(),
            Status = ChallengeStatus.Generated
        };

        challenge.EncodedFlag = CryptoUtilities.EncodeFlagToBase64(challenge.Flag);
        
        return challenge;
    }

    /// <summary>
    /// Deploys the challenge to the filesystem: creates directory, writes .dat file, copies worker executable.
    /// </summary>
    public ChallengeDeploymentResult DeployChallenge(ChallengeInstance challenge, string workerExecutablePath)
    {
        try
        {
            var challengeDir = Path.Combine(_baseChallengeDirectory, challenge.ChallengeDirectory);
            Directory.CreateDirectory(challengeDir);

            // Write the .dat file with the encoded flag
            var datFilePath = Path.Combine(challengeDir, challenge.DatFileName);
            File.WriteAllText(datFilePath, challenge.EncodedFlag);

            // Copy worker executable with the fictional process name
            var workerFileName = $"{challenge.ProcessName}.exe";
            var workerDestPath = Path.Combine(challengeDir, workerFileName);
            File.Copy(workerExecutablePath, workerDestPath, true);

            challenge.ChallengeDirectory = challengeDir;
            challenge.WorkerExecutablePath = workerDestPath;
            challenge.Status = ChallengeStatus.Deployed;

            return new ChallengeDeploymentResult
            {
                Success = true,
                ChallengeDirectory = challengeDir,
                WorkerExecutablePath = workerDestPath,
                DatFilePath = datFilePath
            };
        }
        catch (Exception ex)
        {
            return new ChallengeDeploymentResult
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    /// <summary>
    /// Starts the worker process for a challenge.
    /// </summary>
    public ProcessStartResult StartWorkerProcess(ChallengeInstance challenge)
    {
        try
        {
            if (!File.Exists(challenge.WorkerExecutablePath))
            {
                return new ProcessStartResult
                {
                    Success = false,
                    ErrorMessage = "Worker executable not found"
                };
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = challenge.WorkerExecutablePath,
                WorkingDirectory = Path.GetDirectoryName(challenge.WorkerExecutablePath),
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };

            var process = Process.Start(startInfo);
            
            if (process == null)
            {
                return new ProcessStartResult
                {
                    Success = false,
                    ErrorMessage = "Failed to start worker process"
                };
            }

            challenge.WorkerProcessId = process.Id;
            challenge.Status = ChallengeStatus.Running;
            challenge.StartedAt = DateTime.UtcNow;

            return new ProcessStartResult
            {
                Success = true,
                ProcessId = process.Id
            };
        }
        catch (Exception ex)
        {
            return new ProcessStartResult
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    /// <summary>
    /// Stops the worker process for a challenge.
    /// </summary>
    public bool StopWorkerProcess(ChallengeInstance challenge)
    {
        try
        {
            if (challenge.WorkerProcessId > 0)
            {
                var process = Process.GetProcessById(challenge.WorkerProcessId);
                
                // Verify it's our process by checking executable path
                try
                {
                    var processPath = process.MainModule?.FileName;
                    if (processPath != null && 
                        processPath.Equals(challenge.WorkerExecutablePath, StringComparison.OrdinalIgnoreCase))
                    {
                        process.Kill(true);
                        process.WaitForExit(5000);
                    }
                }
                catch
                {
                    // Process might have already exited
                }
            }
            
            challenge.Status = ChallengeStatus.Completed;
            challenge.CompletedAt = DateTime.UtcNow;
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Cleans up all challenge files and stops the worker process.
    /// </summary>
    public CleanupResult CleanupChallenge(ChallengeInstance challenge)
    {
        var result = new CleanupResult();
        
        try
        {
            // Stop worker process
            StopWorkerProcess(challenge);
            result.WorkerStopped = true;
        }
        catch (Exception ex)
        {
            result.Errors.Add($"Failed to stop worker: {ex.Message}");
        }

        try
        {
            // Remove challenge directory
            if (Directory.Exists(challenge.ChallengeDirectory))
            {
                Directory.Delete(challenge.ChallengeDirectory, true);
                result.DirectoryRemoved = true;
            }
        }
        catch (Exception ex)
        {
            result.Errors.Add($"Failed to remove directory: {ex.Message}");
        }

        result.Success = result.WorkerStopped && result.DirectoryRemoved && result.Errors.Count == 0;
        return result;
    }

    /// <summary>
    /// Resets a challenge: cleans up old instance and generates a fresh one.
    /// </summary>
    public ChallengeInstance ResetChallenge(ChallengeInstance oldChallenge, string workerExecutablePath)
    {
        CleanupChallenge(oldChallenge);
        return GenerateChallenge(oldChallenge.ParticipantId);
    }

    private string GetDefaultChallengeBaseDirectory()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(localAppData, "ProcessHuntCTF", "Challenges");
    }
}

/// <summary>
/// Result of challenge deployment.
/// </summary>
public class ChallengeDeploymentResult
{
    public bool Success { get; set; }
    public string? ChallengeDirectory { get; set; }
    public string? WorkerExecutablePath { get; set; }
    public string? DatFilePath { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Result of starting a worker process.
/// </summary>
public class ProcessStartResult
{
    public bool Success { get; set; }
    public int ProcessId { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Result of cleanup operation.
/// </summary>
public class CleanupResult
{
    public bool Success { get; set; }
    public bool WorkerStopped { get; set; }
    public bool DirectoryRemoved { get; set; }
    public List<string> Errors { get; set; } = new();
}