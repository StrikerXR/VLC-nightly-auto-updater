using System.Net.Http.Headers;

namespace VlcNightlyUpdater.Services;

/// <summary>
/// The repo is private, so GitHub only shows its releases to a request that carries a token. The token is one line in
/// <c>github-token.txt</c> next to state.json (%LOCALAPPDATA%\VlcNightlyUpdater): a fine-grained personal access token,
/// this repository only, "Contents: Read-only". Without the file nothing changes (a public repo needs no token).
/// The token is only ever sent to api.github.com, never to VideoLAN or anywhere else, and is never logged or shown.
/// </summary>
public static class GitHubAuth
{
    private const string ApiHost = "api.github.com";

    public static string TokenFile => Path.Combine(StateStore.Dir, AppConfig.GitHubTokenFile);

    /// <summary>The token (first non-empty line of the file), or null if there is none. Read fresh each time, so a new token works at once.</summary>
    public static string? Token()
    {
        try
        {
            if (!File.Exists(TokenFile)) return null;
            return File.ReadLines(TokenFile).Select(l => l.Trim()).FirstOrDefault(l => l.Length > 0);
        }
        catch { return null; }
    }

    public static bool HasToken => Token() is not null;

    private static bool IsApi(HttpRequestMessage req) =>
        string.Equals(req.RequestUri?.Host, ApiHost, StringComparison.OrdinalIgnoreCase);

    /// <summary>Adds the token to a request to api.github.com. Any other host, or no token: the request is left alone.</summary>
    public static void Apply(HttpRequestMessage req)
    {
        if (!IsApi(req) || Token() is not { } token) return;
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        req.Headers.TryAddWithoutValidation("X-GitHub-Api-Version", "2022-11-28");
    }

    /// <summary>For a release file: with a token the file is fetched through the API (the plain download link needs a browser login).</summary>
    public static void ApplyDownload(HttpRequestMessage req)
    {
        if (!IsApi(req)) return;
        Apply(req);
        req.Headers.Accept.ParseAdd("application/octet-stream");
    }
}
