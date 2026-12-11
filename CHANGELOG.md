# What's new in 8.1.0

## New
- **Flat black window.** The window is plain black and looks the same whether it is focused or not. It replaces Mica Alt, which flipped between two different blacks.
- **Works from a private repository.** Save a read-only GitHub token in `github-token.txt` and the updater keeps updating itself. If GitHub refuses, it now says why.

## Improved
- **Windows 11 only.** The Windows 10 code paths are gone, and the app is always dark.
- **x64 by default.** Releases are 64-bit only unless you ask for ARM64, and the app is precompiled for a quicker start.
- **Simpler.** Copy diagnostics and the Verified check mark (which read a file from a GitHub gist) are gone.
- **Cleaner builds.** The six build warnings are fixed.

## Fixed
- **Stable releases.** The build workflow no longer follows the newest, untested version of GitHub's own actions.
