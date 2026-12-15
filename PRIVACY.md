# <sub><img src="docs/icons/privacy.png" width="22" height="22" alt="" align="top"></sub> Privacy

## <sub><img src="docs/icons/info.png" width="22" height="22" alt="" align="top"></sub> Short version

Erogz Debloater collects nothing and sends no usage data. There is no account,
no telemetry, no analytics and no ads. Settings, journals and backups stay on
your PC. The portable build asks the public GitHub API once a day whether a newer
release exists; the Microsoft Store build skips that check and updates through
the Store.

## <sub><img src="docs/icons/floppy.png" width="22" height="22" alt="" align="top"></sub> What is stored on your PC

| File | Location | Content |
|---|---|---|
| Settings | `%LOCALAPPDATA%\ErogzDebloater\settings.json` | language, theme, backup toggles |
| Journal | `%LOCALAPPDATA%\ErogzDebloater\journals\apply-*.jsonl` | one line per change: tweak id, time, before and after value |
| Journal info | `%LOCALAPPDATA%\ErogzDebloater\journals\apply-*.meta.json` | machine name, user name, Windows version, restore point status |
| Registry backups | `%LOCALAPPDATA%\ErogzDebloater\backups\<time>\*.reg` | exported registry keys |
| Crash log | `%LOCALAPPDATA%\ErogzDebloater\crash.log` | exception text, written only when the app crashes |

No file is uploaded anywhere, and no account, device or usage data is sent. The
portable build's daily release check is one HTTPS request to the public GitHub
API. Like any HTTPS request, GitHub sees the connection's IP address; the app
sends no account, device or usage data with it.

## <sub><img src="docs/icons/journal.png" width="22" height="22" alt="" align="top"></sub> Why the journal holds a machine and user name

The journal is an undo record. If it is copied between machines, the header
tells you which machine produced it. You can delete the whole folder at any
time. The app keeps working, only the history disappears.

## <sub><img src="docs/icons/eye.png" width="22" height="22" alt="" align="top"></sub> What the app reads

- Registry values for the tweaks in the catalog.
- The installed Appx package list.
- Scheduled task state for the tasks in the catalog.
- Windows and app version strings.

It does not read documents, browser history, accounts or anything outside the
paths a tweak declares.

## <sub><img src="docs/icons/languages.png" width="22" height="22" alt="" align="top"></sub> Third parties

The portable build uses the public GitHub API for its daily release check. There
is no crash reporting service, no analytics service, no ads and no account. The
Microsoft Store build makes no update request; Store delivery is handled by
Microsoft.
