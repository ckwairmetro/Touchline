# Touchline Live

Touchline Live is a free live editor for single-player Football Manager 27.

[Download the latest release](https://github.com/ckwairmetro/Touchline/releases/latest)

## What you can edit

- Players and staff, including abilities, attributes, contracts, relationships, injuries, bans, and work permits
- Transfers, loans, future transfers, and squad changes
- Club finances, facilities, affiliations, and kits
- Competitions, standings, squad registration rules, nations, and stadiums
- Mass edits, presets, attribute freezing, and edit history with undo

## Installation

1. Download and extract the macOS ZIP from the latest release.
2. Open **Touchline Live**. For a Steam installation that needs the plug-in, choose **Mac setup** and follow the prompts.
3. Open Football Manager and load a single-player save. Select **Load Game** in Touchline Live.

On Apple silicon, Touchline supports Steam FM `27.1.1+2511875`. Live editing requires a matching game build. Back up your save before editing.

Role suitability scores require a compatible JSON catalog selected in the app. Player season analytics, shortlists, and natural-language search are outside the current release. Women’s football edits remain unverified.

## Build from source

Use the .NET 10 SDK and Xcode Command Line Tools on an Apple silicon Mac.

```sh
dotnet test Fm27Editor.slnx -c Release
APP_ONLY=1 VERSION=1.5.7 scripts/package-mac.sh
```

The app bundle is written to `dist/Touchline Live.app`. Report Touchline issues on the [project issue tracker](https://github.com/ckwairmetro/Touchline/issues).

## License and credits

Touchline Live is licensed under [GPL-3.0-or-later](LICENSE). It builds on [Football Manager 27 Editor v1.5.6](https://github.com/Jackhamerp24/Football-Manager-27-Editor/tree/8052646d0b3ddc4879ff1135e5dea3113aa4077a) and credits its contributors. Football Manager is a trademark of Sports Interactive and SEGA.
