# <sub><img src="docs/icons/download.png" width="22" height="22" alt="" align="top"></sub> Verifying a download

The release zip is not code signed, so Windows cannot tell you where it came
from. You can still check that the file you downloaded is the file that was
published. This page shows how, and says plainly what the check proves and what
it does not.

## <sub><img src="docs/icons/hash.png" width="22" height="22" alt="" align="top"></sub> 1. Get the checksum

Every release has two assets:

- `ErogzDebloater-win-x64.zip`, the app.
- `SHA256SUMS.txt`, one line with the SHA-256 of that zip.

Open the [latest release](https://github.com/Erogz/Erogz-Debloater/releases/latest)
and download both. The same hash is also printed in the release notes and on the
[project site](https://erogz.github.io/Erogz-Debloater/).

## <sub><img src="docs/icons/check.png" width="22" height="22" alt="" align="top"></sub> 2. Compare it

In PowerShell, on the folder that holds both files:

```pwsh
Get-FileHash .\ErogzDebloater-win-x64.zip -Algorithm SHA256
Get-Content .\SHA256SUMS.txt
```

The two hashes must be identical, letter for letter. If they match, the zip
arrived intact and matches the published build.

To do the whole check in one step, run this and keep the file in
`Downloads`:

```pwsh
$zip  = "$env:USERPROFILE\Downloads\ErogzDebloater-win-x64.zip"
$sums = Join-Path $env:TEMP 'SHA256SUMS.txt'
Invoke-WebRequest 'https://github.com/Erogz/Erogz-Debloater/releases/latest/download/SHA256SUMS.txt' -OutFile $sums
$expect = ((Get-Content $sums | Where-Object { $_ -match 'ErogzDebloater-win-x64\.zip' }) -split '\s+')[0]
$actual = (Get-FileHash $zip -Algorithm SHA256).Hash
if ($actual -eq $expect) { "OK  $actual" } else { "MISMATCH  expected $expect got $actual" }
```

`OK` means the file matches. `MISMATCH` means do not run it. Delete the file and
download it again.

## <sub><img src="docs/icons/hammer.png" width="22" height="22" alt="" align="top"></sub> 3. Build it yourself

The strongest check does not use a hash at all: build the app from the source at
the same tag and run your own copy.

```pwsh
git clone https://github.com/Erogz/Erogz-Debloater.git
cd Erogz-Debloater
git checkout v1.5.0
dotnet publish src/ErogzDebloater.App -c Release -o dist -p:PublishReadyToRun=true
```

You need Windows 11, the .NET 11 SDK, and an internet connection for NuGet. The
build asks for nothing else.

## <sub><img src="docs/icons/research.png" width="22" height="22" alt="" align="top"></sub> What the hash proves, and what it does not

It proves that the file you have is the file that was published. It does not
prove that the published file came from this source code. Both the zip and the
checksum sit on the same release page, so anyone able to edit one can edit the
other.

Three things narrow that gap, in order of strength:

- The source is public. A build from the same tag is a direct check, and the
  command above is the whole procedure.
- Every release page lists the commit it was built from. The tag holds that
  commit.
- Hashes from older releases stay online, so a change to a published zip is
  visible in the release history.

Byte for byte identical rebuilds are not promised. The publish step uses
ReadyToRun compilation and the Windows App SDK, and those do not produce
identical binaries on every machine. A rebuild gives you a working app from the
same tag, not a file with the same hash.

## <sub><img src="docs/icons/alert.png" width="22" height="22" alt="" align="top"></sub> If Windows still warns

SmartScreen warns about any unsigned binary that few people have downloaded yet
and that changes system settings. The project publishes a VirusTotal report for
each release asset. A warning is not proof of a problem, and a missing warning is
not proof of safety. The hash check is the part you can verify yourself.
