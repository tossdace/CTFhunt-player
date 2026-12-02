namespace ProcessHuntCTF.Shared.Utilities;

/// <summary>
/// Cryptographic utilities for flag generation and encoding.
/// </summary>
public static class CryptoUtilities
{
    private const string FlagPrefix = "CTF{";
    private const string FlagSuffix = "}";
    private const int FlagRandomBytes = 16; // 16 bytes = 128 bits of entropy

    /// <summary>
    /// Generates a cryptographically secure random flag.
    /// Format: CTF{base64url_encoded_random_bytes}
    /// </summary>
    public static string GenerateFlag()
    {
        var randomBytes = new byte[FlagRandomBytes];
        using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        
        // Use Base64Url encoding (no padding, URL-safe)
        var encoded = Convert.ToBase64String(randomBytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
        
        return $"{FlagPrefix}{encoded}{FlagSuffix}";
    }

    /// <summary>
    /// Encodes a flag string to Base64 (standard, with padding).
    /// This is what gets written to the .dat file.
    /// </summary>
    public static string EncodeFlagToBase64(string flag)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes(flag);
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Decodes a Base64 string back to the flag.
    /// </summary>
    public static string DecodeFlagFromBase64(string base64)
    {
        try
        {
            var bytes = Convert.FromBase64String(base64);
            return System.Text.Encoding.UTF8.GetString(bytes);
        }
        catch
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// Validates a flag format.
    /// </summary>
    public static bool IsValidFlagFormat(string flag)
    {
        if (string.IsNullOrWhiteSpace(flag))
            return false;
        
        return flag.StartsWith(FlagPrefix, StringComparison.Ordinal) 
            && flag.EndsWith(FlagSuffix, StringComparison.Ordinal)
            && flag.Length > FlagPrefix.Length + FlagSuffix.Length;
    }

    /// <summary>
    /// Generates a random challenge directory name.
    /// </summary>
    public static string GenerateChallengeDirectoryName(string prefix = "GameCache_")
    {
        var randomPart = Guid.NewGuid().ToString("N")[..12].ToLower();
        return $"{prefix}{randomPart}";
    }

    /// <summary>
    /// Generates a random .dat filename.
    /// </summary>
    public static string GenerateDatFileName()
    {
        var prefixes = new[] { "cache", "data", "config", "temp", "buffer", "index", "log", "state" };
        var extensions = new[] { "dat", "bin", "tmp", "cache", "idx" };
        
        var random = new Random();
        var prefix = prefixes[random.Next(prefixes.Length)];
        var ext = extensions[random.Next(extensions.Length)];
        var randomPart = Guid.NewGuid().ToString("N")[..8];
        
        return $"{prefix}_{randomPart}.{ext}";
    }

    /// <summary>
    /// Selects a random fictional process name.
    /// </summary>
    public static string SelectRandomProcessName(List<string> availableNames)
    {
        if (availableNames == null || availableNames.Count == 0)
            return "GameCacheWorker";
        
        var random = new Random();
        return availableNames[random.Next(availableNames.Count)];
    }
}