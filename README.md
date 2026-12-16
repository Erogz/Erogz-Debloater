<p align="center">
  <img src="docs/banner.svg" alt="Erogz Debloater: Windows 11, cleaned up." width="100%">
</p>

<p align="center">
  <a href="https://erogz.github.io/Erogz-Debloater/"><sub><img src="docs/icons/site.svg" width="20" height="20" alt="" align="top"></sub> <b>Website</b></a>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/platform-Windows%2011-0078D4?style=flat-square" alt="Windows 11">
  <img src="https://img.shields.io/badge/.NET-11-512BD4?style=flat-square" alt=".NET 11">
  <img src="https://img.shields.io/badge/WinUI%203-2.7-0067C0?style=flat-square" alt="WinUI 3">
  <img src="https://img.shields.io/badge/tweaks-90-2EA043?style=flat-square" alt="90 tweaks">
  <img src="https://img.shields.io/badge/languages-5-2EA043?style=flat-square" alt="5 languages">
  <img src="https://img.shields.io/badge/undo-journal-8B5CF6?style=flat-square" alt="Undo journal">
</p>

<p align="center">
  <b>Reversible Windows 11 debloat with a dry-run plan, a restore point and an undo journal.</b><br>
  <sub>Not a script you paste into PowerShell. A tool that shows you what will change, backs it up, and can take it all back.</sub>
</p>

---

## <sub><img src="docs/icons/eye.svg" width="22" height="22" alt="" align="top"></sub> Watch the overview

https://github.com/user-attachments/assets/55932bfd-65bf-4081-935f-9219e2bab806

## <sub><img src="docs/icons/shield.svg" width="22" height="22" alt="" align="top"></sub> Scanned and clean

<p align="center"><img src="docs/virustotal.png" alt="VirusTotal: no detections reported for the 1.5.0 release" width="100%"></p>

The 1.5.0 release asset was scanned on VirusTotal. **No detections were reported.**
The report lists no detections for the asset you download from the release page.

[Open the report](https://www.virustotal.com/gui/url/c07512332779194d0276731af298ea9e5039e305ae161f7a44fe35e696b70903)

The report is a URL scan of the release asset. The binary is unsigned, so
SmartScreen may still show a warning. Check the SHA-256 from the release page if
you want to compare the file you downloaded.

## <sub><img src="docs/icons/sparkles.svg" width="22" height="22" alt="" align="top"></sub> What it does

| | |
|---|---|
| <sub><img src="docs/icons/eye.svg" width="18" height="18" alt="" align="top"></sub> **Plan first** | Every action shows its current value and its target (`TaskbarAl: 1 → 0`) before anything is touched. |
| <sub><img src="docs/icons/floppy.svg" width="18" height="18" alt="" align="top"></sub> **Back up** | A restore point is requested, and the registry keys you are about to change are exported. |
| <sub><img src="docs/icons/journal.svg" width="18" height="18" alt="" align="top"></sub> **Journal** | Each change writes a line with its before/after state. A crash still leaves usable undo data. |
| <sub><img src="docs/icons/undo.svg" width="18" height="18" alt="" align="top"></sub> **Undo** | One click replays the journal in reverse. Removed apps are re-registered from their original folder. |
| <sub><img src="docs/icons/lock.svg" width="18" height="18" alt="" align="top"></sub> **No silent security changes** | UAC, SmartScreen, and the update-disable profile live in Advanced, warn explicitly, and are never preselected. |
| <sub><img src="docs/icons/refresh.svg" width="18" height="18" alt="" align="top"></sub> **Update profiles** | Balanced, Windows default, or disabled. Only one can be active, and each one has a revert path. |
| <sub><img src="docs/icons/sliders.svg" width="18" height="18" alt="" align="top"></sub> **Intent filters** | Essentials, Preferences, and Advanced turn the catalog into a short list. |

<p align="center">
  <img src="docs/screenshot.png" alt="Erogz Debloater: search, sections, recommended badges, risk labels" width="100%">
  <br>
  <sub>The list is split into what is worth applying, personal choices, experimental tweaks, and what is already set.</sub>
</p>

<p align="center"><img src="docs/feature-plan.svg" alt="Dry-run plan: current value to target" width="100%"></p>

## <sub><img src="docs/icons/sections.svg" width="22" height="22" alt="" align="top"></sub> Sections, not one long list

- <sub><img src="docs/icons/check.svg" width="18" height="18" alt="" align="top"></sub> **Changes to apply**: evidence-backed, safe by default.
- <sub><img src="docs/icons/sliders.svg" width="18" height="18" alt="" align="top"></sub> **Personal choices**: taskbar alignment, hidden files, context menu. Marked *personal choice*, never recommended.
- <sub><img src="docs/icons/flask.svg" width="18" height="18" alt="" align="top"></sub> **Experimental**: tweaks with no solid public measurement (menu delay, GPU scheduling). Hidden from the default flow.
- <sub><img src="docs/icons/check.svg" width="18" height="18" alt="" align="top"></sub> **Already applied**: detected at startup, not selectable.

Each card explains **why** in plain language, what it costs, and: if it is not recommended: **why it is not**.

<p align="center"><img src="docs/feature-sections.svg" alt="Sections: apply, personal choices, experimental" width="100%"></p>

## <sub><img src="docs/icons/research.svg" width="22" height="22" alt="" align="top"></sub> Research, not folklore

Every tweak carries an evidence level: **documented**, **mechanism**, **community** or **unverified**. A tweak only gets the green *Recommended* badge when the evidence supports it and the risk is low. Unproven "optimizations" (TCP tweaks, service stripping) are not in the catalog.

Preference is not evidence: moving the taskbar icons left does not make Windows faster, so it is offered without a recommendation.

<p align="center"><img src="docs/feature-undo.svg" alt="Undo journal and per-tweak revert" width="100%"></p>

<p align="center"><img src="docs/feature-safety.svg" alt="Restore point and registry backups" width="100%"></p>

## <sub><img src="docs/icons/package.svg" width="22" height="22" alt="" align="top"></sub> The catalog

Tweaks are data, not code: `tweaks/*.json`.

```json
{
  "id": "explorer.taskbar-align-left",
  "name": "Align the taskbar to the left",
  "description": "Moves taskbar icons from the center to the classic left alignment.",
  "finding": "Icon position is a matter of taste: left is the old Windows look, centre is the Windows 11 default.",
  "category": "Explorer",
  "risk": "Safe",
  "evidence": "Mechanism",
  "recommended": false,
  "preference": true,
  "actions": [ … ]
}
```

Action types: `registry`, `registry-delete`, `service`, `task`, `appx`, `command`. Commands are limited to whitelisted Windows tools (`reg.exe`, `sc.exe`, `schtasks.exe`, `powercfg.exe`, …). The catalog is validated on load; an invalid entry stops the app instead of half-applying.

## <sub><img src="docs/icons/languages.svg" width="22" height="22" alt="" align="top"></sub> Languages

<p>
  <kbd>English</kbd> <kbd>Türkçe</kbd> <kbd>Français</kbd> <kbd>Español</kbd> <kbd>Deutsch</kbd>
</p>

The first launch follows your Windows display language; unsupported languages fall back to English. A language chosen in Settings is remembered.

<p align="center"><img src="docs/feature-languages.svg" alt="Five languages" width="100%"></p>

## <sub><img src="docs/icons/gear.svg" width="22" height="22" alt="" align="top"></sub> Settings

<p align="center">
  <img src="docs/screenshot-settings.png" alt="Settings: language, theme, restore point and registry backup defaults" width="100%">
</p>

## <sub><img src="docs/icons/hammer.svg" width="22" height="22" alt="" align="top"></sub> Build

```pwsh
dotnet build
dotnet test
dotnet run --project src/ErogzDebloater.App
```

Self-contained build (no .NET or Windows App SDK needed on the target):

```pwsh
dotnet publish src/ErogzDebloater.App -c Release -o dist -p:PublishReadyToRun=true
dist\ErogzDebloater.exe
```

The app requests administrator rights at launch: registry, services, scheduled tasks and Appx packages need it.

<p align="center"><img src="docs/feature-cli.svg" alt="Command line interface" width="100%"></p>

## <sub><img src="docs/icons/terminal.svg" width="22" height="22" alt="" align="top"></sub> CLI

```pwsh
erogz list
erogz plan --category Privacy
erogz status --safe
erogz apply --safe --yes          # elevated terminal
erogz revert --latest
```

## <sub><img src="docs/icons/folder.svg" width="22" height="22" alt="" align="top"></sub> Repository

```
src/ErogzDebloater.Core/        engine: model, detection, apply/revert, journal, backup
src/ErogzDebloater.App/         WinUI 3 app (Mica, Fluent 2)
src/ErogzDebloater.Cli/         terminal interface
src/ErogzDebloater.Core.Tests/  xUnit tests
tweaks/                         90 tweak definitions
locales/                        en · tr · fr · es · de
docs/                           banners and screenshots
```

## <sub><img src="docs/icons/download.svg" width="22" height="22" alt="" align="top"></sub> Portable release

There is no installer. Download `ErogzDebloater-win-x64.zip`, unpack it
anywhere, and run `ErogzDebloater.exe`. Nothing is written to Program Files, no
service is registered, and deleting the folder removes the app. Settings and
journals stay in `%LOCALAPPDATA%\ErogzDebloater`.

Every release ships `SHA256SUMS.txt` next to the zip. Compare the hash before
you run an unsigned binary. [VERIFYING.md](VERIFYING.md) shows the check and
says plainly what it proves.

### Run it from a terminal

The same zip contains `erogz.exe`, the command line interface. Add the folder to
your PATH once, then from any terminal:

```pwsh
erogz list
erogz plan --safe
erogz --version
```

This is the safe version of the "paste one command" trick: the archive comes
from the release page, you can check its hash, and nothing downloads and runs a
remote script.

Maintainers produce the zip from the same publish output, then attach it with
`SHA256SUMS.txt` and the hash in the release notes.

Every registry path, Appx package, service and scheduled task the app can touch
is listed in [CATALOG.md](CATALOG.md). It is generated from the catalog, so the
list cannot drift from what the app actually does.

## <sub><img src="docs/icons/document.svg" width="22" height="22" alt="" align="top"></sub> License, security, privacy

- <sub><img src="docs/icons/document.svg" width="18" height="18" alt="" align="top"></sub> License: [MIT](LICENSE).
- <sub><img src="docs/icons/key.svg" width="18" height="18" alt="" align="top"></sub> Vulnerability reports: [SECURITY.md](SECURITY.md).
- <sub><img src="docs/icons/privacy.svg" width="18" height="18" alt="" align="top"></sub> What is stored on your PC: [PRIVACY.md](PRIVACY.md).
- <sub><img src="docs/icons/document.svg" width="18" height="18" alt="" align="top"></sub> Every path it writes: [CATALOG.md](CATALOG.md).
- <sub><img src="docs/icons/check.svg" width="18" height="18" alt="" align="top"></sub> Verify a download: [VERIFYING.md](VERIFYING.md).

## <sub><img src="docs/icons/heart.svg" width="22" height="22" alt="" align="top"></sub> Contributing

Read [CONTRIBUTING.md](CONTRIBUTING.md) before you start. It covers the build, the catalog rules, the research entry and the revert requirement.

- [Code of Conduct](CODE_OF_CONDUCT.md)
- [Accessibility statement](ACCESSIBILITY.md)
- [Security policy](SECURITY.md)
- [Privacy](PRIVACY.md)

A tweak without a tested revert path is not accepted.

---

<p align="center">
  <sub><b>Erogz Debloater</b> · reversible by design · <a href="docs/banner.svg">light banner</a></sub>
</p>
