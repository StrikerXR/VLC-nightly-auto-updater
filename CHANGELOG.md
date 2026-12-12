# What's new in 8.1.0

## New
- **Flat black window.** The window is plain black and looks the same whether it is focused or not. It replaces Mica Alt, which flipped between two different blacks.
- **Works from a private repository.** Save a read-only GitHub token in `github-token.txt` and the updater keeps updating itself. If GitHub refuses, it now says why.

## Improved
- **Windows 11 24H2 or newer only.** Older Windows, including Windows 11 23H2, is no longer supported. The Windows 10 code paths are gone, and the app is always dark.
- **Renamed to VLC Updater.** The app, installer and files now all say VLC Updater. Your settings move across automatically, and the old background task is cleaned up. The setup file is now `VlcUpdater-Setup-…`, so a copy of 8.0.0 or older needs this one installed by hand once.
- **x64 by default.** Releases are 64-bit only unless you ask for ARM64, and the app is precompiled for a quicker start.
- **Simpler.** Copy diagnostics and the Verified check mark (which read a file from a GitHub gist) are gone.
- **Cleaner builds.** The six build warnings are fixed.
