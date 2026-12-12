# AGENTS.md — read this first, it is the base for every change

WinUI 3 app (.NET 11, Windows 11 24H2 (build 26100) or newer only, x64; ARM64 only when asked for) that keeps VLC's nightly build current.
Personal tool for 1-2 PCs in a private repo: keep it small, stable and quiet. Do not add features nobody asked for.
This file is deliberately short. Open only the file you need (see the map); never read the whole repo.

## 1. Hard rules (never break)
* **Workflows:** do not modify `.github/workflows/` unless explicitly told to. (5.0.0 was told to: portable zip + release notes. 5.1.0 and 5.2.1 did not touch them. 5.2.2 was told to: pin the .NET 11 SDK. 7.0.0 was told to: draw the icons in CI, take the release notes from CHANGELOG.md with the end marker, and check the changelog heading before releasing. 8.1.0 was told to: publish by default with no confirm box, build ARM64 only on request, pin the actions to major versions. The 8.1.0 rename release was told to: unpin the actions (`@main`) and the .NET SDK patch (`11.x`).)
* **Dependencies:** do not upgrade, downgrade or re-pin existing packages unless told to.
* **New packages:** look up the exact latest version first. Never guess a version string.
* **Never touch** `%APPDATA%\vlc` (the user's VLC settings) from code.
* **The GitHub token** (`github-token.txt`, `Services/GitHubAuth.cs`) is only ever sent to `api.github.com`. Never log it, show it, or send it to VideoLAN or anywhere else.
* **Launch links are untrusted input.** Anything can open `vlcupdater:...`. `LaunchIntent` accepts only known actions and a build
  name that looks like `yyyyMMdd-HHmm`; keep it that way, and never let a link do more than the app would do when opened normally.
* **Undo needs the previous installer.** `AppConfig.CacheKeepChoices` never goes below 2 and `PruneCache` protects the current and
  previous build's installers. Keep both if you touch the cache.
* **Installer sync:** names in `Config/AppConfig.cs` marked "keep in sync with installer.iss" must match `installer/installer.iss`.
* **Version:** the single source is `VERSION`. Do not bump it unless asked.
* **CHANGELOG.md (every agent, every release):** it holds ONLY the notes of the version in `VERSION`. When you ship a change
  users can notice, write `CHANGELOG.md`. If `VERSION` was bumped, **overwrite the whole file** (never keep old versions in it);
  if it was not bumped, edit the notes for the same unreleased version. First line: `# What's new in X.Y.Z`; then `## New`,
  `## Improved`, `## Fixed` (skip empty ones), short plain-English bullets, `**bold**` for the feature name. It is shown in the
  in-app "What's new" dialog and is the top of the GitHub release, so write it for users, not for developers.
  The dialog exists from 5.0.0: a 4.x updater cannot show it, so the first release that can display notes is 5.0.1.

## 2. Where to change things (the map)
| I want to…                                   | Edit only this                              |
|----------------------------------------------|---------------------------------------------|
| Change a URL, size, count, timeout, task name | `VlcUpdater/Config/AppConfig.cs`    |
| Reword a status line, dialog or note          | `Config/Strings.cs`                         |
| Change a color, radius or opacity             | `Theme/Tokens.xaml`                         |
| Change a shared look (card, label, mono)      | `Theme/Styles.xaml`                         |
| Change a glyph used in code                   | `Config/Icons.cs`                           |
| Change how dates/sizes/times display          | `Config/Format.cs`                          |
| Add or change a setting                       | `Services/AppState.cs` + `Views/SettingsPanel.xaml(.cs)` |
| Change the status card                        | `Views/StatusCard.xaml(.cs)`                |
| Change the 3 tiles                            | `Views/BuildTiles.xaml(.cs)`, `Views/Tile.xaml(.cs)` |
| Change the commits list                       | `Views/ChangesPanel.xaml(.cs)` + `MainWindow.Changes.cs`; area grouping in `Services/CommitGroups.cs` |
| Change the Builds tab (rollback, cache)       | `Views/BuildsPanel.xaml(.cs)`               |
| Change bottom buttons                         | `Views/ActionBar.xaml(.cs)`                 |
| Add a tab                                     | `MainWindow.xaml` (SelectorBarItem + panel) + one line in `Tabs_SelectionChanged` |
| Change the check / install / self-update flow | `MainWindow.Check.cs` / `.Install.cs` / `.SelfUpdate.cs` |
| Change window look, size, icon choice         | `MainWindow.Chrome.cs`                      |
| Change VLC channel discovery / download       | `Services/UpdateService.cs`, `Downloader.cs`|
| Change updater self-update (incl. pre-releases) | `Services/SelfUpdater.cs`                 |
| Change how the updater talks to the private repo (token) | `Services/GitHubAuth.cs`, `Services/GitHubExceptions.cs`, `AppConfig.GitHubTokenFile` |
| Change the "updater is ready" banner          | `Views/UpdateBanner.xaml(.cs)`, `MainWindow.SelfUpdate.cs` |
| Change the background notification            | `Services/BackgroundRun.cs` (what it says), `Services/Toast.cs` (toast XML) |
| Change the background schedule / task         | `Services/ScheduledTask.cs`, `AppConfig.Background*` |
| Redraw the app icon                           | `tools/make_icons.py`, then run it          |
| Reword the release notes / what's new dialog  | `CHANGELOG.md` (text), `Views/WhatsNewDialog.xaml(.cs)`, `Views/ChangelogRenderer.cs` (Markdown subset) |
| Change when the what's new dialogs appear     | `MainWindow.WhatsNew.cs`, `MainWindow.SelfUpdate.cs` |
| Change portable behaviour                     | `Services/Portable.cs` (marker file, data folder); CI "Package portable zip" step |
| Change skip-build / install history           | `MainWindow.Check.cs`, `MainWindow.Install.cs`, `Views/ActionBar.xaml(.cs)`, `Views/BuildsPanel.xaml(.cs)` |
| Change "Undo last update"                     | `MainWindow.Undo.cs`, `Views/ActionBar.xaml(.cs)` (needs `PreviousBuild/Hash/Arch` in `AppState`) |
| Change "wait for VLC to close" / the VLC-running dialog | `MainWindow.Vlc.cs`; poll/grace times in `Config/AppConfig.cs` |
| Change the first-run "Is this the latest?" question | `MainWindow.FirstRun.cs`, `MainWindow.Check.cs`; date help in `Views/BuildDateDialog.xaml(.cs)`, `Config/BuildDate.cs` |
| Change the red/green changed digits            | `MainWindow.Highlight.cs`, `Config/BuildDiff.cs`, `Views/BuildTiles.xaml.cs` |
| Change administrator-only tools                | `Services/AdminTools.cs`, `Services/Elevation.cs`, `Views/AdminCard.xaml(.cs)`, `MainWindow.Admin.cs` |
| Show a dialog                                  | always through `ShowDialogAsync` (`MainWindow.Dialogs.cs`) |
| Change notification buttons / launch links    | `Services/BackgroundRun.cs` (buttons), `Services/LaunchIntent.cs` (links), `App.xaml.cs`, `MainWindow.xaml.cs` |
| Change the Changes filter                     | `Services/CommitFilter.cs` (rules), `Views/ChangesPanel.xaml(.cs)` |
| Change the activity log (Builds tab list)     | `Services/ActivityLog.cs` (file + list), `MainWindow.Activity.cs` (what gets logged), `Views/StatusCard.xaml.cs` (`Settled` event), `Views/BuildsPanel.xaml(.cs)` |
| Change "Pause automatic installs"             | `Services/AppState.cs` (`AutoUpdatePausedUntil`), `MainWindow.Check.cs`, `Views/SettingsPanel.xaml(.cs)`, `MainWindow.Comfort.cs` (reset); choices in `AppConfig.PauseChoiceDays` |
| Change the background check's etiquette (quiet hours, snooze, one toast) | `Services/BackgroundCheck.cs` (quiet/snooze), `Services/BackgroundRun.cs` (`Announce`), `AppConfig.Background*` |
| Change keyboard shortcuts                     | `MainWindow.Shortcuts.cs`                   |
| Change keep-on-top, check interval, reset settings, stop skipping | `MainWindow.Comfort.cs`, `Views/SettingsPanel.xaml(.cs)`, `Views/BuildsPanel.xaml(.cs)` |
| Change how many installers are cached         | `AppConfig.CacheKeepChoices`, `Views/SettingsPanel.xaml(.cs)`, `MainWindow.Install.cs` (`PruneCache`) |

## 3. Structure rules (keep it cheap for the next agent)
* **Small files.** Aim for under ~150 lines, hard cap ~250. (6.1.0 split `BackgroundCheck.cs` into the switch
  (`BackgroundCheck`), the run (`BackgroundRun`) and the notification (`Toast`) — keep it that way.) One topic per file.
  If a file grows, split it (partial class for `MainWindow`, new `UserControl` for UI).
* **Views are dumb.** A view exposes a few public methods/events (`Set…`, `Show…`, `…Clicked`). It never reaches into another view's controls. `MainWindow` is the only place that connects views.
* **No logic in XAML code-behind beyond wiring.** Network, files, registry, processes live in `Services/`.
* **No magic values inline.** URLs and numbers → `AppConfig`. Runtime messages → `Strings`. Colors → `Tokens.xaml`. Static labels (button text, tab names, setting titles) stay in the `.xaml` next to the control.
* **Services have no UI.** They take a `CancellationToken` and `IProgress<T>`; they never show dialogs.
* **Every file starts with a `///` or `<!-- -->` header** saying what it is and how to extend it. Keep it true when you edit.
* **Settings:** add a property with a default to `AppState` (old state.json files keep working). Prefer fewer settings; justify each new one.
* **Errors:** user-facing failures go through `Status.Set(..., Phase.Bad)` via `RunGuardedAsync`; don't add new try/catch dialogs.
* Use `ImplicitUsings`; `Nullable` is on. No new warnings.

## 3b. Verify
* Build: `dotnet build VlcUpdater -c Release -p:Platform=x64` (needs the Windows SDK; Windows only).
* If you cannot build, say so; do not claim it compiles. Check XAML is well-formed and every `x:Name`/handler you used exists.
* Smoke test by eye: opens, checks, tiles fill, all 3 tabs switch, Settings toggles persist across restart.
* Portable: create `portable.flag` next to the exe; state must then appear in `Data\`, and no scheduled task may be created.
* What's new: with an older `LastSeenVersion` in state.json the post-update dialog shows once; "What's new in this version" in Settings always opens it.

## 4. Design language (follow it for every pixel)
**Feel:** calm, dark-friendly Windows 11 utility. Native controls, one warm accent, generous space, no decoration that doesn't carry information.

**Color** (all in `Theme/Tokens.xaml`; never hard-code)
* Brand orange `#FF8800` = the only accent: progress bar, working/download icon, title badge, primary button (system accent button).
* Phases: working/download = orange, good = green `#6CCB5F`, warn = yellow `#FCE100`, bad = red `#FF6B6B`. The badge behind the icon uses the same color at 20% (`…TintBrush`).
* The window is flat OLED black (`VnuWindowBackgroundBrush`, set on the root grid) and the app is always dark (`RequestedTheme="Dark"` in `App.xaml`). No Mica: it switches between two blacks when focus changes. Cards and controls still take their fills from Windows theme resources (`CardBackgroundFillColorDefaultBrush`, etc.); don't paint other backgrounds.

**Shape & space**
* Cards: `VnuCard` (radius 12, 1px card stroke, padding 16; status card 20; tiles 16,12).
* Page padding 24 sides / 20 bottom; 12 between blocks; 8 between buttons; 10–14 inside cards.
* Window 680×800 DIP, resizable, not maximizable; never taller than the screen.

**Type**
* Headline: `SubtitleTextBlockStyle`. Body: default. Meta/hints: `VnuLabel` (12px, 60% opacity). Build numbers: `VnuMono` (Consolas 16).
* Section labels in tiles are UPPERCASE `VnuLabel`; everything else is sentence case. Use `…` (not `...`) and `→` for "from → to". Join meta with ` · ` (`Format.Join`).

**Layout**
* Top to bottom: banner (only when needed) → status card → tiles → tabs (Changes · Settings · Builds) → active panel (fills space, scrolls inside) → action bar.
* One primary (accent) button on screen: "Check again" / "Update now". Secondary buttons are default style. Icon buttons carry a tooltip.
* Settings are plain toggles with a short title; add a one-line hint only when the consequence isn't obvious. Hide controls that don't apply (e.g. build picker on x64 PCs).

**Voice**
* Short, calm, plain English. Say what happened and what to do next. No exclamation marks, no jargon, no blame. Errors show the real reason in the detail line.

**Motion:** built-in control transitions plus one staggered entrance on the main blocks when the window opens. Nothing loops or bounces. Progress is a bar plus a text line (`12 MB of 40 MB · 6 MB/s · 8s left`).

**Depth (6.1):** the status card is a hero card (`VnuHero`, radius 16) with a soft diagonal wash in the phase color
(built in `StatusCard.xaml.cs` from the phase brush, so it follows the accent) and the download percentage on the bar
row. The updater banner (`Views/UpdateBanner.xaml`) is a card too, not an info bar, and the
accent picker is a row of swatches. Tiles and settings rows carry a small tinted icon chip (`VnuIconChip`). Settings are
grouped under `VnuSectionTitle` headings with `VnuDivider` between rows. The window is flat OLED black.

**Icons:** Segoe Fluent Icons glyphs only (`FontIcon`), 14px in buttons, 24px in the status badge. The app icon is generated by `tools/make_icons.py`: a flat Fluent-style orange squircle (soft gradient, no glossy rim, very light shadow), white rounded arrow into a tray, small crescent moon ("nightly") at ≥64px; December swaps in a Santa-hat variant. The script also writes `Assets/app-logo.png` (title bar and dialogs). Keep file names `app.ico` / `app-christmas.ico` / `app-logo.png` (CI, installer and the app reference them).

**Accessibility:** every interactive control is reachable by keyboard and has visible text or a tooltip; never convey state by color alone (the status icon glyph changes with the phase too).
