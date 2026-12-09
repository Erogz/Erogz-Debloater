# Privacy

## Short version

Erogz Debloater collects nothing and sends nothing. There is no account, no
telemetry, no analytics and no network call at runtime.

## What is stored on your PC

| File | Location | Content |
|---|---|---|
| Settings | `%LOCALAPPDATA%\ErogzDebloater\settings.json` | language, theme, backup toggles |
| Journal | `%LOCALAPPDATA%\ErogzDebloater\journals\apply-*.jsonl` | one line per change: tweak id, time, before and after value |
| Journal info | `%LOCALAPPDATA%\ErogzDebloater\journals\apply-*.meta.json` | machine name, user name, Windows version, restore point status |
| Registry backups | `%LOCALAPPDATA%\ErogzDebloater\backups\<time>\*.reg` | exported registry keys |
| Crash log | `%LOCALAPPDATA%\ErogzDebloater\crash.log` | exception text, written only when the app crashes |

No file is uploaded anywhere. Nothing leaves the machine.

## Why the journal holds a machine and user name

The journal is an undo record. If it is copied between machines, the header
tells you which machine produced it. You can delete the whole folder at any
time. The app keeps working, only the history disappears.

## What the app reads

- Registry values for the tweaks in the catalog.
- The installed Appx package list.
- Scheduled task state for the tasks in the catalog.
- Windows and app version strings.

It does not read documents, browser history, accounts or anything outside the
paths a tweak declares.

## Third parties

None. No crash reporting service, no update server, no ads.

If a future version adds an update check, it will contact the public GitHub API
for this repository only, and this file will be updated first.
