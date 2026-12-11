namespace VlcNightlyUpdater.Services;

/// <summary>
/// GitHub is rate-limiting us (60 checks an hour for an anonymous client). <see cref="ResetAt"/> is when it lifts,
/// so the UI can say "try again after 15:30" instead of a generic failure.
/// </summary>
public sealed class RateLimitedException : Exception
{
    public DateTimeOffset ResetAt { get; }

    public RateLimitedException(DateTimeOffset resetAt)
        : base($"GitHub's rate limit is reached until {resetAt.ToLocalTime():t}. Try again then.")
        => ResetAt = resetAt;
}

/// <summary>GitHub won't show the releases to this copy: no token (the repo is private) or a token it refuses.</summary>
public sealed class GitHubAccessException : Exception
{
    public GitHubAccessException(string message) : base(message) { }
}
