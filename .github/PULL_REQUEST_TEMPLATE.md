## Summary

What changed, in one or two sentences.

## Related issue

Closes #

## Type of change

- [ ] Catalog tweak
- [ ] App interface
- [ ] Command line
- [ ] Documentation or site
- [ ] Localization
- [ ] Bug fix

## Checklist

- [ ] `dotnet build` passes.
- [ ] `dotnet test` passes.
- [ ] A new tweak has a catalog entry, a tested revert path, a `finding`, and a `note` when it can break something.
- [ ] `name`, `desc`, `finding` and any `note` are present in all five locales.
- [ ] `docs/research.json` has a source and a verification date for every new or changed tweak.
- [ ] No performance claim is made without a number and the method used to measure it.
- [ ] Dry-run, apply and revert were tested on a virtual machine or a spare PC.
- [ ] No em dash or en dash in public files.
- [ ] Interface changes include a light and a dark screenshot.
- [ ] The version is bumped in `Directory.Build.props` when the change is user visible.

## Safety

- [ ] Every change is reversible.
- [ ] No new executable outside the command whitelist.
- [ ] Security-weakening changes stay in Advanced, are not recommended, and carry a risk note.
- [ ] I did not run destructive tweaks against my main machine.

## Notes

Anything the reviewer should know: limits, follow-up work, or a part left untested.
