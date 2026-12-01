# Working on Touchline Live

Touchline Live is a macOS editor for single-player Football Manager saves. Source, build instructions, and release notes belong in this repository. Preserve the GPL license notices and contributor credit.

- Keep game-version offsets in `offsets/`. Require an independently checked profile before writing to a new build.
- Route writes through the existing edit service so they keep stale-data checks, read-back verification, and undo behavior.
- Exercise live behavior on a disposable save and record the exact game version and platform tested.
- Run `dotnet test Fm27Editor.slnx -c Release` before publishing. Update the current release notes when changing product code or profiles.
- Keep game saves, dumps, calibration captures, build outputs, and files from other editors out of source control and release archives.
- Only publish or push when the repository owner asks.
