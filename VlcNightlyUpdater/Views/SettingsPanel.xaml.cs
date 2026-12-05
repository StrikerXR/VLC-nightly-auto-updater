using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using VlcNightlyUpdater.Services;

namespace VlcNightlyUpdater.Views;

/// <summary>
/// Reads/writes AppState for every setting. To add a setting: AppState property + a ToggleRow in the .xaml
/// + two lines here (load it, save it). Raises RecheckRequested when a change means "look for updates again".
/// </summary>
public sealed partial class SettingsPanel : UserControl
{
    private AppState _state = new();
    private bool _loading;
    private readonly string _diagnosticsLabel;

    public event EventHandler? RecheckRequested;
    public event EventHandler<string>? AccentChanged;
    public event EventHandler? WhatsNewRequested;
    public event EventHandler? DiagnosticsRequested;
    /// <summary>The "installers to keep" choice changed: the cache should be trimmed now.</summary>
    public event EventHandler? CacheKeepChanged;
    /// <summary>The "keep on top" switch was flipped by the user.</summary>
    public event EventHandler<bool>? AlwaysOnTopChanged;
    /// <summary>The check interval changed (hours).</summary>
    public event EventHandler<int>? CheckIntervalChanged;
    /// <summary>"Reset settings" was pressed (MainWindow asks first and does the work).</summary>
    public event EventHandler? ResetRequested;

    public SettingsPanel()
    {
        InitializeComponent();

        AutoRow.Toggled += (_, _) => Save(s => s.AutoUpdate = AutoRow.IsOn);
        LaunchRow.Toggled += (_, _) => Save(s => s.LaunchAfterUpdate = LaunchRow.IsOn);
        WaitRow.Toggled += (_, _) => Save(s => s.WaitForVlc = WaitRow.IsOn);
        _diagnosticsLabel = DiagnosticsLink.Content?.ToString() ?? "";
        SelfRow.Toggled += (_, _) => Save(s => s.AutoUpdateSelf = SelfRow.IsOn);
        WhatsNewRow.Toggled += (_, _) => Save(s => s.ShowWhatsNew = WhatsNewRow.IsOn);
        PreRow.Toggled += (_, _) =>
        {
            Save(s => s.AllowPreRelease = PreRow.IsOn);
            RecheckRequested?.Invoke(this, EventArgs.Empty); // new setting changes which updater version counts as "newest"
        };
        TopRow.Toggled += (_, _) =>
        {
            Save(s => s.AlwaysOnTop = TopRow.IsOn);
            AlwaysOnTopChanged?.Invoke(this, TopRow.IsOn);
        };
        BgRow.Toggled += async (_, _) => await ApplyBackgroundAsync(BgRow.IsOn);
    }

    public void Load(AppState state)
    {
        _state = state;
        _loading = true;
        AutoRow.IsOn = state.AutoUpdate;
        LaunchRow.IsOn = state.LaunchAfterUpdate;
        WaitRow.IsOn = state.WaitForVlc;
        SelfRow.IsOn = state.AutoUpdateSelf;
        PreRow.IsOn = state.AllowPreRelease;
        WhatsNewRow.IsOn = state.ShowWhatsNew;
        BgRow.IsOn = state.BackgroundCheck;
        TopRow.IsOn = state.AlwaysOnTop;
        BuildIntervalPicker();
        BuildArchPicker();
        BuildAccentPicker();
        BuildCachePicker();
        BuildPausePicker();
        _loading = false;

        ModeText.Text = Portable.IsPortable ? Strings.PortableNote : Strings.InstalledNote;
        RepoLink.NavigateUri = new Uri(AppConfig.RepoUrl);
        ReleasesLink.NavigateUri = new Uri(AppConfig.RepoUrl + "/releases");
        SyncBackground();
    }

    /// <summary>Disables the pickers while an action runs.</summary>
    public void SetBusy(bool busy)
    {
        ArchPicker.IsEnabled = !busy;
        AccentPicker.IsEnabled = !busy;
        CachePicker.IsEnabled = !busy;
        PausePicker.IsEnabled = !busy;
        IntervalPicker.IsEnabled = !busy;
        ResetLink.IsEnabled = !busy;
    }

    private void ResetLink_Click(object sender, RoutedEventArgs e) => ResetRequested?.Invoke(this, EventArgs.Empty);

    // ---------- check interval ----------

    private void BuildIntervalPicker()
    {
        IntervalPicker.Items.Clear();
        foreach (var h in AppConfig.AutoCheckChoices)
            IntervalPicker.Items.Add(new ComboBoxItem { Content = Strings.AutoCheckChoice(h), Tag = h });

        var items = IntervalPicker.Items.OfType<ComboBoxItem>().ToList();
        IntervalPicker.SelectedItem = items.FirstOrDefault(i => (int)i.Tag >= _state.AutoCheckHours) ?? items.Last();
    }

    private void IntervalPicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || IntervalPicker.SelectedItem is not ComboBoxItem { Tag: int h }) return;
        if (_state.AutoCheckHours == h) return;
        Save(s => s.AutoCheckHours = h);
        CheckIntervalChanged?.Invoke(this, h);
    }

    private void WhatsNewLink_Click(object sender, RoutedEventArgs e) => WhatsNewRequested?.Invoke(this, EventArgs.Empty);
    private void DiagnosticsLink_Click(object sender, RoutedEventArgs e) => DiagnosticsRequested?.Invoke(this, EventArgs.Empty);

    /// <summary>Shows "Copied" (or "Couldn't copy") on the diagnostics link for a moment, then puts the label back.</summary>
    public async Task ShowDiagnosticsResultAsync(bool ok)
    {
        DiagnosticsLink.Content = ok ? Strings.DiagnosticsCopied : Strings.DiagnosticsFailed;
        await Task.Delay(2500);
        DiagnosticsLink.Content = _diagnosticsLabel;
    }

    private void Save(Action<AppState> change)
    {
        if (_loading) return;
        change(_state);
        StateStore.Save(_state);
    }

    // ---------- pause automatic installs ----------

    private static string PauseHint(AppState s) =>
        s.IsAutoUpdatePaused() && s.AutoUpdatePausedUntil is { } until ? Strings.PausedUntil(until) : Strings.PauseOffHint;

    private void BuildPausePicker()
    {
        PausePicker.Items.Clear();
        PausePicker.Items.Add(new ComboBoxItem { Content = Strings.PauseOff, Tag = 0 });
        foreach (var d in AppConfig.PauseChoiceDays)
            PausePicker.Items.Add(new ComboBoxItem { Content = Strings.PauseChoice(d), Tag = d });

        // Still paused: select the shortest choice that covers the time left (rounded up).
        var items = PausePicker.Items.OfType<ComboBoxItem>().ToList();
        var daysLeft = _state.IsAutoUpdatePaused() && _state.AutoUpdatePausedUntil is { } until
            ? (int)Math.Ceiling((until - DateTime.Now).TotalDays)
            : 0;
        PausePicker.SelectedItem = daysLeft <= 0 ? items[0] : items.FirstOrDefault(i => (int)i.Tag >= daysLeft) ?? items[^1];
        PauseHintText.Text = PauseHint(_state);
    }

    private void PausePicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || PausePicker.SelectedItem is not ComboBoxItem { Tag: int days }) return;
        Save(s => s.AutoUpdatePausedUntil = days > 0 ? DateTime.Now.AddDays(days) : null);
        PauseHintText.Text = PauseHint(_state);
    }

    /// <summary>Called when a pause ran out while the window was open, so the picker goes back to "Not paused".</summary>
    public void RefreshPause()
    {
        _loading = true;
        BuildPausePicker();
        _loading = false;
    }

    // ---------- accent color ----------

    private void BuildAccentPicker()
    {
        AccentPicker.Items.Clear();
        foreach (var opt in ThemeService.Options)
        {
            var dot = new Border
            {
                Width = 14,
                Height = 14,
                CornerRadius = new CornerRadius(7),
                Background = new SolidColorBrush(opt.PreviewColor),
                VerticalAlignment = VerticalAlignment.Center
            };
            var label = new TextBlock
            {
                Text = opt.Name,
                VerticalAlignment = VerticalAlignment.Center
            };
            var panel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                Children = { dot, label }
            };
            AccentPicker.Items.Add(new ComboBoxItem { Content = panel, Tag = opt.Key });
        }

        var want = _state.AccentColor;
        AccentPicker.SelectedItem = AccentPicker.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag == want)
                                    ?? AccentPicker.Items[0];
    }

    private void AccentPicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || AccentPicker.SelectedItem is not ComboBoxItem { Tag: string key }) return;
        if (_state.AccentColor == key) return;
        Save(s => s.AccentColor = key);
        ThemeService.ApplyAccent(key);
        AccentChanged?.Invoke(this, key);
    }

    // ---------- installers kept (offline rollback / undo) ----------

    private void BuildCachePicker()
    {
        CachePicker.Items.Clear();
        foreach (var n in AppConfig.CacheKeepChoices)
            CachePicker.Items.Add(new ComboBoxItem { Content = Strings.CacheKeepChoice(n), Tag = n });

        // A hand-edited value that isn't in the list selects the next larger choice (never silently fewer).
        var want = _state.CacheKeep;
        var items = CachePicker.Items.OfType<ComboBoxItem>().ToList();
        CachePicker.SelectedItem = items.FirstOrDefault(i => (int)i.Tag >= want) ?? items.Last();
    }

    private void CachePicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || CachePicker.SelectedItem is not ComboBoxItem { Tag: int n }) return;
        if (_state.CacheKeep == n) return;
        Save(s => s.CacheKeep = n);
        CacheKeepChanged?.Invoke(this, EventArgs.Empty);
    }

    // ---------- VLC build (ARM64 PCs only) ----------

    private void BuildArchPicker()
    {
        ArchCard.Visibility = ArchInfo.Supported.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
        ArchPicker.Items.Clear();
        ArchPicker.Items.Add(new ComboBoxItem { Content = "Auto (match the installed VLC)", Tag = "auto" });
        foreach (var a in ArchInfo.Supported)
            ArchPicker.Items.Add(new ComboBoxItem { Content = a.Label(), Tag = a.Key() });

        var want = ArchInfo.ParseKey(_state.ArchOverride)?.Key() ?? "auto";
        ArchPicker.SelectedItem = ArchPicker.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag == want)
                                  ?? ArchPicker.Items[0];
    }

    private void ArchPicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || ArchPicker.SelectedItem is not ComboBoxItem { Tag: string key }) return;
        if (_state.ArchOverride == key) return;
        Save(s => s.ArchOverride = key);
        RecheckRequested?.Invoke(this, EventArgs.Empty); // different channel: look again
    }

    // ---------- optional background check ----------

    private string BackgroundNote(bool on) => on ? Strings.BackgroundOn : Strings.BackgroundOff;

    /// <summary>Makes Windows match the saved switch (OFF removes any leftover task/keys). Runs off the UI thread.</summary>
    private void SyncBackground()
    {
        if (!SelfUpdater.IsInstalledCopy())
        {
            // A build-folder copy can't own a scheduled task: it would point at a path that goes away.
            BgRow.IsEnabled = false;
            BgRow.Hint = Strings.BackgroundInstalledOnly;
            return;
        }

        BgRow.Hint = BackgroundNote(_state.BackgroundCheck);
        var on = _state.BackgroundCheck;
        _ = Task.Run(() =>
        {
            try { if (on) BackgroundCheck.Enable(); else BackgroundCheck.Disable(); }
            catch { /* best-effort refresh; the toggle itself reports errors */ }
        });
    }

    private async Task ApplyBackgroundAsync(bool on)
    {
        BgRow.IsEnabled = false;
        try
        {
            await Task.Run(() => { if (on) BackgroundCheck.Enable(); else BackgroundCheck.Disable(); });
            _state.BackgroundCheck = on;
            if (!on)
            {
                _state.LastNotifiedBuild = null;
                _state.LastNotifiedSelfVersion = null;
            }
            StateStore.Save(_state);
            BgRow.Hint = BackgroundNote(on);
        }
        catch (Exception ex)
        {
            BgRow.IsOn = !on; // quiet revert
            await new ContentDialog
            {
                XamlRoot = XamlRoot,
                Title = on ? Strings.BackgroundOnFailed : Strings.BackgroundOffFailed,
                Content = ex.Message,
                CloseButtonText = Strings.Ok
            }.ShowAsync();
        }
        finally
        {
            BgRow.IsEnabled = true;
        }
    }
}
