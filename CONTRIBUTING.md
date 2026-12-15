# <sub><img src="docs/icons/heart.png" width="22" height="22" alt="" align="top"></sub> Contributing to Erogz Debloater

Thanks for taking the time to improve the tool. This project changes a real
Windows machine, so the safety rules below matter more than speed.

## <sub><img src="docs/icons/info.png" width="22" height="22" alt="" align="top"></sub> Before you start

- For a new tweak, a new screen, or anything that changes behaviour, open a
  Discussion or an issue first. It saves you from building something that does
  not fit the catalog.
- Small fixes, documentation and translations can go straight to a pull
  request.
- Read [ACCESSIBILITY.md](ACCESSIBILITY.md) if your change touches the UI.

## <sub><img src="docs/icons/list.png" width="22" height="22" alt="" align="top"></sub> Requirements

- Windows 11 x64, version 24H2 or newer for a clean test.
- .NET 11 SDK.
- The Windows App SDK comes through NuGet; no separate installer is needed.
- Visual Studio is optional. The `dotnet` CLI is enough.

## <sub><img src="docs/icons/hammer.png" width="22" height="22" alt="" align="top"></sub> Build and test

```pwsh
dotnet build
dotnet test
dotnet run --project src/ErogzDebloater.App
```

The app asks for administrator rights at launch. Do not test destructive tweaks
on your main machine. Use a virtual machine, a spare PC, or a throwaway Windows
profile. The automated tests use fakes and never touch the host.

## <sub><img src="docs/icons/folder.png" width="22" height="22" alt="" align="top"></sub> Project layout

```
src/ErogzDebloater.Core/        engine: catalog, detection, apply, revert, backup, journal
src/ErogzDebloater.App/         WinUI 3 interface
src/ErogzDebloater.Cli/         command line over the same engine
src/ErogzDebloater.Core.Tests/  xUnit tests
tweaks/                         JSON tweak definitions
locales/                        en, tr, fr, es, de dictionaries
docs/                           site, research data, screenshots
```

## <sub><img src="docs/icons/plus.png" width="22" height="22" alt="" align="top"></sub> Adding a tweak

1. Add a JSON entry to the right file under `tweaks/`.
2. Give it a stable `id`, a `name`, a `description` and a `finding`. The
   `finding` explains why the tweak is worth applying, in plain language, with
   no registry jargon.
3. A tweak without a tested revert path is not accepted. If the value did not
   exist before the change, give the action a `default` or use `delete` so the
   key can be removed again.
4. Security-weakening changes go to the `Advanced` category, use
   `risk: Risky`, are never `recommended`, and carry an explicit `note`.
5. Personal taste is `preference: true` and never `recommended`. Changes with no
   reliable measurement are `experimental: true` and stay out of the default
   list.
6. Add `name`, `desc`, `finding` and any `note` to all five locales under
   `locales/`. The key set must stay identical across languages.
7. Add an entry to `docs/research.json` with a source and the date you checked
   the mechanism. Leave `measurement` empty unless you have a number.
8. Add a test when the tweak has more than one registry value, or touches a
   service, a scheduled task or an Appx package.
9. Run the app in dry-run first. Check the plan, apply, reboot where needed, and
   revert. All three must be boring.
10. Leave `CATALOG.md` alone. It is generated from the catalog by the maintainer
    before a release.

## <sub><img src="docs/icons/research.png" width="22" height="22" alt="" align="top"></sub> Research and measurement

- Every tweak needs a source and a verification date. A link to Microsoft Learn,
  a vendor document or a reproducible measurement is enough.
- Do not claim a speed, memory or size win without a number and the method used
  to get it. A mechanism explanation is not a benchmark.
- Measure on a clean image, with the same startup apps before and after, and
  report the median of two runs.
- If there is no measurement, describe the behaviour and keep the tweak out of
  `recommended` unless the benefit is privacy or a documented setting.

## <sub><img src="docs/icons/lock.png" width="22" height="22" alt="" align="top"></sub> Safety invariants

These are not preferences. A pull request that breaks one is closed.

- A restore point is requested before the first change, and the registry keys
  that will be touched are exported.
- Every change is reversible and the revert path is tested.
- Dry-run computes the full change set without touching the system.
- Every applied change is written to the journal with its before and after
  values.
- Security-weakening tweaks are opt-in, labeled, and never part of
  "Select recommended".
- The UI shows what will change before it changes.
- Registry paths, package names and command arguments from JSON are validated
  before use.
- Elevation happens once at startup, not per action.
- No new executable outside the command whitelist in the engine.

## <sub><img src="docs/icons/languages.png" width="22" height="22" alt="" align="top"></sub> Localization

- The five languages are English, Turkish, French, Spanish and German.
- The UI strings live in `locales/*.json`. Do not hardcode user-facing text in
  XAML or C#.
- Keep the same keys in every file. A missing key falls back to English, but a
  pull request with an incomplete language is not merged.
- Short is better than literal. A button label that fits in German fits in
  Turkish too.

## <sub><img src="docs/icons/code.png" width="22" height="22" alt="" align="top"></sub> Code style

- Nullable reference types are enabled and warnings are errors.
- Identifiers, comments and documents are in English.
- Small focused changes. Do not mix a refactor with a fix.
- `shortcut:` comments mark a known limit and when it should be upgraded.
- No em dash and no en dash in public files. Use a period, a comma, a colon or
  parentheses. This applies to code, comments, docs and UI text.

## <sub><img src="docs/icons/branch.png" width="22" height="22" alt="" align="top"></sub> Commits and pull requests

- Conventional Commits, English, subject at most 72 characters, one topic per
  commit.
- Do not add generated-by trailers or tool co-author lines.
- Fill in the pull request template.
- Link the issue or discussion it resolves.
- UI changes include a screenshot in light and dark mode.
- Bump the version in `Directory.Build.props` according to SemVer in the same
  change. The maintainer may adjust it before release.
- Do not include secrets, personal paths, machine names, or a real journal.

## <sub><img src="docs/icons/eye.png" width="22" height="22" alt="" align="top"></sub> Review and merge

- Reviews are best effort. There is no response time guarantee.
- The maintainer may ask for evidence, a virtual machine run, or a smaller
  scope.
- Pull requests are squash merged unless there is a reason not to.

## <sub><img src="docs/icons/access.png" width="22" height="22" alt="" align="top"></sub> Accessibility

- The app is keyboard reachable, exposes names to screen readers, keeps a
  visible focus ring and respects reduced motion.
- If your change adds a control, give it an accessible name and check the focus
  order.
- Report a barrier through the accessibility issue form. Read
  [ACCESSIBILITY.md](ACCESSIBILITY.md) first for the supported environments and
  known limitations.

## <sub><img src="docs/icons/document.png" width="22" height="22" alt="" align="top"></sub> License

By contributing you agree that your work is released under the MIT license used
by this repository. See [LICENSE](LICENSE).

Participation is covered by the [Code of Conduct](CODE_OF_CONDUCT.md).
