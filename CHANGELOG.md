# What's new in 6.1.0

## New
- **Background checks you can steer.** Turn them on and pick how often: every hour, 3, 6, 12 or 24 hours. The card under Settings shows when the last check ran and what it found, and *Run a check now* does the same check on the spot so you can see it work.
- **Remind me later.** The nightly notification now has a third button. It stays quiet for a day instead of asking again.
- **Quieter nights.** No notification between 23:00 and 07:00. Nothing is lost: the next check after that tells you.
- **One notification instead of two.** When a new nightly and a new updater version are both waiting, you get a single notification that says so.
- **A real update banner.** A newer updater version now shows a card with its size, release date and a *What's new* link. *Later* stops the question for that version without hiding the update.

## Improved
- **The updater's own updates are faster to install.** The background check can fetch and verify the setup while you're away, so *Update and restart* has nothing left to download. A setup that was already downloaded is reused instead of fetched again.
- **GitHub rate limits are explained.** Instead of a generic failure, the banner says when GitHub will answer again.
- **A clearer window.** The status card is bigger and calmer, with the download percentage next to the bar instead of in the title. Tiles respond to the pointer, build labels are shorter, and the accent color is now a row of swatches you can click.
- **Lists that read like lists.** Your install history and the activity log are proper rows instead of one block of text, and *Clear activity* is a button next to the heading.
- **The scheduled task repairs itself.** If the interval, the install folder or the app version changed, the task is rebuilt on the next start, so it always runs the updater you actually have.

## Fixed
- Turning on background checks and closing the window straight away could leave the task pointing at an old interval. It is now re-created as soon as the choice changes.
