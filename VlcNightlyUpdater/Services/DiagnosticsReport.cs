using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace VlcNightlyUpdater.Services;

/// <summary>
/// The "Copy diagnostics" report: only what helps with a bug. Settings are listed only when changed from default.
/// No UI, no network, nothing secret; paths under the user's profile are shortened.
/// </summary>
public static class DiagnosticsReport
{
    public static string Build(AppState s, VlcArch target, string? latestFolder, string statusTitle, string? statusDetail, string phase)
    {
        var sb = new StringBuilder();
        void Line(string label, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value)) sb.AppendLine($"{label,-11}{value}");
        }

        var mode = Portable.IsPortable ? "portable" : SelfUpdater.IsInstalledCopy() ? "installed" : "build folder";
        sb.AppendLine($"{AppConfig.AppName} {Net.CurrentVersion} · {mode} · {ArchInfo.ProcessArch.Label()} · admin {(Elevation.IsElevated ? "yes" : "no")}");
        Line("Windows", $"{WindowsInfo.Describe()} · {RuntimeInformation.OSArchitecture}");

        var vlc = VlcLocator.Find();
        Line("VLC", vlc is null ? "not found" : $"{VlcVersion(vlc.Exe)} {vlc.Arch?.Label()}".Trim());
        Line("Installed", Describe(s.InstalledBuild, s.InstalledHash, s.InstalledArch));
        Line("Newest", latestFolder is null ? "not checked" : $"{latestFolder} · {target.Label()}");
        Line("Skipped", s.SkippedBuild);
        Line("Checked", s.LastChecked?.ToString("yyyy-MM-dd HH:mm"));
        Line("Status", $"{phase} · {statusTitle}");
        Line("", statusDetail);
        Line("Changed", Changed(s));

        var (count, bytes) = InstallerCache.Stats();
        Line("Cache", $"{count} · {Format.Bytes(bytes)}");
        Line("Last crash", CrashLog.Last());

        return Shorten(sb.ToString().TrimEnd());
    }

    /// <summary>"AutoUpdate=off, AlwaysOnTop=on" for every setting that isn't at its default.</summary>
    private static string Changed(AppState s)
    {
        var d = new AppState();
        var list = new List<string>();
        void Flag(string name, bool now, bool normal) { if (now != normal) list.Add($"{name} {(now ? "on" : "off")}"); }
        void Value<T>(string name, T now, T normal) { if (!Equals(now, normal)) list.Add($"{name} {now}"); }

        Flag("auto-update", s.AutoUpdate, d.AutoUpdate);
        Flag("open-VLC-after", s.LaunchAfterUpdate, d.LaunchAfterUpdate);
        Flag("wait-for-VLC", s.WaitForVlc, d.WaitForVlc);
        Flag("self-update", s.AutoUpdateSelf, d.AutoUpdateSelf);
        Flag("whats-new", s.ShowWhatsNew, d.ShowWhatsNew);
        Flag("pre-releases", s.AllowPreRelease, d.AllowPreRelease);
        Flag("background", s.BackgroundCheck, d.BackgroundCheck);
        Flag("highlight", s.HighlightChanges, d.HighlightChanges);
        Flag("remove-shortcut", s.RemoveVlcShortcut, d.RemoveVlcShortcut);
        Flag("on-top", s.AlwaysOnTop, d.AlwaysOnTop);
        Value("cpu", s.ArchOverride, d.ArchOverride);
        Value("cache-keep", s.CacheKeep, d.CacheKeep);
        Value("check-hours", s.AutoCheckHours, d.AutoCheckHours);
        Value("background-hours", s.BackgroundEveryHours, d.BackgroundEveryHours);
        if (s.IsAutoUpdatePaused()) list.Add($"paused until {s.AutoUpdatePausedUntil:yyyy-MM-dd HH:mm}");
        return list.Count == 0 ? "defaults" : string.Join(", ", list);
    }

    private static string Describe(string? build, string? hash, string? arch) =>
        build is null ? "" : Format.Join(build, hash, ArchInfo.ParseKey(arch)?.Label()).Replace("  ·  ", " · ");

    private static string? VlcVersion(string exe)
    {
        try { return FileVersionInfo.GetVersionInfo(exe).ProductVersion; }
        catch { return null; }
    }

    /// <summary>Replaces the profile folder (and a user name of 3+ letters) so error messages don't leak it.</summary>
    private static string Shorten(string text)
    {
        var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (!string.IsNullOrEmpty(profile)) text = text.Replace(profile, "%USERPROFILE%", StringComparison.OrdinalIgnoreCase);
        if (Environment.UserName.Length >= 3) text = text.Replace(Environment.UserName, "<user>", StringComparison.OrdinalIgnoreCase);
        return text;
    }
}
