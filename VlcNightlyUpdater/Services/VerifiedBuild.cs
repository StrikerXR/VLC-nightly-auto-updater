using System.Text.RegularExpressions;

namespace VlcNightlyUpdater.Services;

/// <summary>
/// Reads the one build name that is known to work from a plain text file (AppConfig.VerifiedBuildUrl).
/// It is a quiet extra: any failure, odd content or timeout gives null, nothing is logged or shown, and no install
/// ever depends on it. Only text that looks like yyyyMMdd-HHmm is accepted.
/// </summary>
public static partial class VerifiedBuild
{
    [GeneratedRegex(@"^\d{8}-\d{4}$")]
    private static partial Regex BuildName();

    public static async Task<string?> FetchAsync(CancellationToken ct)
    {
        try
        {
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
            limit.CancelAfter(AppConfig.VerifiedBuildTimeout);
            var text = await Net.Http.GetStringAsync(AppConfig.VerifiedBuildUrl, limit.Token);
            var first = text.Trim().Split('\n', 2)[0].Trim();
            return BuildName().IsMatch(first) ? first : null;
        }
        catch
        {
            return null;
        }
    }
}
