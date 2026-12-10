/// <summary>crash.log next to state.json: one line per unexpected error, so diagnostics can show the last one.</summary>
namespace VlcNightlyUpdater.Services;

public static class CrashLog
{
    private static string FilePath => Path.Combine(StateStore.Dir, "crash.log");

    public static void Write(Exception? ex)
    {
        if (ex is null) return;
        try
        {
            Directory.CreateDirectory(StateStore.Dir);
            if (File.Exists(FilePath) && new FileInfo(FilePath).Length > 64 * 1024) File.Delete(FilePath);
            var message = ex.Message.ReplaceLineEndings(" ");
            File.AppendAllText(FilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm} {ex.GetType().Name}: {message}{Environment.NewLine}");
        }
        catch { /* logging must never throw */ }
    }

    public static string? Last()
    {
        try { return File.Exists(FilePath) ? File.ReadLines(FilePath).LastOrDefault() : null; }
        catch { return null; }
    }
}
