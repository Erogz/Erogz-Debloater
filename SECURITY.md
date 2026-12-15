# <sub><img src="docs/icons/shield.png" width="22" height="22" alt="" align="top"></sub> Security policy

## <sub><img src="docs/icons/refresh.png" width="22" height="22" alt="" align="top"></sub> Supported versions

Only the latest release receives fixes. Check the Releases page for the
current version.

## <sub><img src="docs/icons/key.png" width="22" height="22" alt="" align="top"></sub> Reporting a vulnerability

Do not open a public issue for a security problem.

Use GitHub's private reporting instead:

1. Open the Security tab of this repository.
2. Choose "Report a vulnerability".
3. Describe the problem, the version, and the steps to reproduce.

If private reporting is unavailable, open an issue that says only "security
report, please contact me" and wait for a maintainer to open a private channel.
Do not post details in public.

## <sub><img src="docs/icons/gear.png" width="22" height="22" alt="" align="top"></sub> What this tool does to your machine

This tool changes system settings. That is the product, not a bug. It is still
a security report if:

- a tweak writes outside the paths declared in its catalog entry;
- a catalog entry can run a command that is not on the whitelist;
- the journal or settings file can be used to run code;
- a removed package can be replaced by something unexpected;
- the app asks for less privilege than the change needs, or runs code before
  elevation is confirmed.

## <sub><img src="docs/icons/block.png" width="22" height="22" alt="" align="top"></sub> What is out of scope

- The effect of a tweak you chose to apply. Every tweak is documented, and the
  plan shows it before it runs.
- Antivirus false positives on the unsigned build. Attach the SHA-256 of the
  file instead of the file. [VERIFYING.md](VERIFYING.md) covers the check a user
  can run.
- Issues caused by running the app on a machine that is already broken.

## <sub><img src="docs/icons/clock.png" width="22" height="22" alt="" align="top"></sub> Response

Reports are reviewed as time allows. There is no bounty.
