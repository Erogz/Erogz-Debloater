# <sub><img src="docs/icons/access.png" width="22" height="22" alt="" align="top"></sub> Accessibility statement

Erogz Debloater is a tool for cleaning up Windows 11. It should be usable by
people who navigate with a keyboard, a screen reader, a magnifier or a high
contrast theme. This page states what is supported, what is not verified yet,
and how to report a barrier.

Last reviewed: 2026-12-09.

## <sub><img src="docs/icons/heart.png" width="22" height="22" alt="" align="top"></sub> Commitment

- Every action is reachable with the keyboard. No task requires a mouse.
- Controls expose names to screen readers, and status changes are written as
  text, not only as colour.
- Focus is visible on every interactive element.
- Risk levels and states use words as well as colour.
- The interface respects the Windows light and dark theme and reduced motion.
- The site and the app are available in English, Turkish, French, Spanish and
  German.

## <sub><img src="docs/icons/monitor.png" width="22" height="22" alt="" align="top"></sub> Supported environments

| Area | Supported |
|---|---|
| Operating system | Windows 11 x64, version 24H2 and newer |
| Display scaling | 100% to 200% |
| Theme | Windows light and dark |
| Keyboard | Full navigation, Space toggles a card, Ctrl+K focuses search |
| Screen reader | Designed for Narrator. A full Narrator, NVDA and JAWS pass is still pending |
| Magnifier | Supported through Windows Magnifier; no custom magnifier mode |
| Languages | English, Turkish, French, Spanish, German |

## <sub><img src="docs/icons/check.png" width="22" height="22" alt="" align="top"></sub> What is in place

- Buttons, checkboxes, combo boxes and the search field have accessible names.
- The tweak list is a list of buttons, so a screen reader can move card by card
  and read the state, the risk badges and the finding.
- The plan dialog lists every change before it runs. The apply confirmation and
  the summary after a run are plain text.
- The update notice and the drift notice are InfoBars. They do not steal focus
  and can be dismissed.
- The site uses real text for the app mock, hides decorative SVG from screen
  readers, and disables the hero animation when reduced motion is requested.
- The SHA-256 value has a Copy button, so the string does not have to be read
  character by character.

## <sub><img src="docs/icons/alert.png" width="22" height="22" alt="" align="top"></sub> Known limitations

- The app requires administrator rights. The Windows elevation dialog is part
  of Windows, not part of this app, and its behaviour depends on the system
  settings.
- The custom title bar keeps the system caption buttons, but the drag area and
  the app title are drawn by the app. Keyboard users should use Alt+Space for
  the window menu.
- High contrast themes are not fully verified. The app uses theme resources, but
  some badge colours are set by the catalog and may need adjustment in a high
  contrast theme.
- Screen reader testing is incomplete. The controls have names and the list is
  navigable, but full Narrator, NVDA and JAWS passes are still pending.
- Display scaling above 150% is not fully verified. The settings page and the
  tweak cards are checked at 100%; 150% and 200% are still manual checks in
  progress.
- Long registry paths and package names are hard to read in one pass. The
  detail panel keeps them short where possible, and the hash has a copy button.
- The site's app window is an illustration built from HTML. It is marked as
  decorative, and the same information is available in the page text.
- The app cannot be used without elevation, so a standard user account cannot
  complete a run.

## <sub><img src="docs/icons/flag.png" width="22" height="22" alt="" align="top"></sub> Reporting a barrier

Open an accessibility issue:

<https://github.com/Erogz/Erogz-Debloater/issues/new?template=accessibility.yml>

Please include:

- What you tried to do.
- Where it happened: tweak list, detail panel, settings, a dialog, the update
  notice, or the site.
- The assistive technology and version you used.
- Your Windows version and build, the app version from the bottom left corner,
  and the interface language.
- What you expected and what happened instead.

Do not include personal data, a full journal file, or a screenshot with your
user name. A cropped screenshot of the control is enough.

Security problems do not belong in this form. Use [SECURITY.md](SECURITY.md).

## <sub><img src="docs/icons/research.png" width="22" height="22" alt="" align="top"></sub> How accessibility is checked

- Keyboard-only pass through the main flow: list, filter, select, plan, apply,
  settings, update notice.
- Light and dark theme at 100% scaling.
- Contrast spot checks on text and the risk badges.
- Reduced motion checked on the site and in the app.
- A full screen reader pass with Narrator is planned. Reports from Narrator,
  NVDA and JAWS users are welcome and take priority while that pass is pending.

## <sub><img src="docs/icons/document.png" width="22" height="22" alt="" align="top"></sub> Standards

The app aims to meet WCAG 2.2 level AA where the criteria apply to a Windows
desktop application, together with the Microsoft Windows accessibility
guidelines and Fluent 2 interaction patterns. This is a target, not a
certification. Gaps are listed above and fixed in order of impact.

## <sub><img src="docs/icons/clock.png" width="22" height="22" alt="" align="top"></sub> Response

Barriers are reviewed as time allows. There is no service level agreement. A
report that blocks a task is handled before a cosmetic one.
