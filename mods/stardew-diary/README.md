# Diary — Your Farm, Day by Day

A cozy Stardew Valley mod that turns every finished farm day into a short story: weather, money, shipping-bin highlights, energy, and the last days of a season. Press **K** to read the journal, **P** to turn the current entry into a clean postcard-style page for a screenshot.

It is deliberately **not** a finance dashboard, planner, or task reminder. Ledger already covers profit analytics; Farm Assistant already covers morning briefings. Diary keeps the *feeling* of the farm: what happened, in words you can reread.

![Diary — Your Farm, Day by Day](../../../docs/publishing/assets/diary-banner.png)

## Features

- **One entry per in-game day** — saved in SMAPI save data, so it survives restarts and mod updates.
- **Short localizable prose** — English and Russian included; text is assembled from translation keys, not hard-coded in C#.
- **Mood badge** — bright, good, quiet, or hard day, derived from net gold, weather, and remaining energy.
- **Postcard view** — a calm, centered page without HUD clutter, made for a clean screenshot.
- **Stable categories** — shipping-bin items are stored as stable keys (`crops`, `fish`, `artisan`, etc.), so switching game language never breaks old entries.
- **Console commands** — `diary.report [days]` and `diary.postcard [days-ago]`.
- **No external assets** — the UI is drawn with `SpriteBatch` and a generated 1×1 pixel.
- **No network, Harmony, or game mutation** — read-only snapshots through the official SMAPI loader.

## Install

1. Install [SMAPI](https://smapi.io) 4.5.2+ for Stardew Valley 1.6.14+.
2. Download the latest `Diary-Your-Farm-Day-by-Day-1.0.0-ready.zip` from the `releases` folder or the project page.
3. Extract it into `Stardew Valley/Mods` so the folder looks like:

   ```text
   Stardew Valley/Mods/stardew-diary/manifest.json
   Stardew Valley/Mods/stardew-diary/GreenField.Diary.dll
   Stardew Valley/Mods/stardew-diary/config.json
   Stardew Valley/Mods/stardew-diary/i18n/default.json
   Stardew Valley/Mods/stardew-diary/i18n/ru.json
   ```

4. Start the game through SMAPI. Press **K** after a save is loaded.

The mod works in single player. History is written only for the main player; it never changes the save file directly.

## Controls

| Input | Action |
|---|---|
| `K` (configurable) | Open/close the diary |
| `P` (configurable) | Switch the current entry to postcard mode |
| `←` / `→` | Older / newer entry |
| `Home` | Jump to the latest entry |
| `Esc` | Leave postcard mode, then close the diary |

## Config (`config.json`)

| Setting | Default | Meaning |
|---|---:|---|
| `ToggleKey` | `K` | Key used to open and close the diary |
| `PostcardKey` | `P` | Key used to switch to the postcard view |
| `DaysToShow` | `14` | Number of entries printed by `diary.report` |
| `KeepDays` | `365` | Maximum number of entries kept in save data (minimum 7) |
| `Scale` | `1.0` | UI scale, supported range 0.7–1.4 |
| `ShowEnergy` | `true` | Show the energy line and stat |
| `ShowShipments` | `true` | Show the shipping-bin line and stat |

Translation files are in `i18n/default.json` and `i18n/ru.json`. Both files must keep the same keys; `tools/verify.py` enforces this.

## Console commands

- `diary.report [days]` — a compact list of the latest entries with mood, net gold, and shipping value.
- `diary.postcard [days-ago]` — the same text as the postcard view, printed to the SMAPI console. Use `0` for today's entry.

## Safety and boundaries

- Uses the official SMAPI event/save-data API. No direct memory patching, no Harmony, no anti-cheat interaction, no online features.
- Never edits wallet, inventory, shipping bin, weather, or game state. It only reads them.
- Stores its own history under `greenfield.diary.history` in SMAPI save data.
- Free and open-source under MIT. Voluntary support: <https://boosty.to/jopababki03>.

## Development

```powershell
cd mods\stardew-diary
python tools/verify.py
$env:DOTNET_ROLL_FORWARD = 'Major'   # only needed if .NET 6 runtime is not installed
dotnet run --project tests/tests.csproj
$env:GamePath = 'C:\path\to\Stardew Valley'
dotnet build -c Release -v minimal
```

`tools/verify.py` needs only Python. `dotnet build` needs a local Stardew Valley + SMAPI installation because `Pathoschild.Stardew.ModBuildConfig` compiles against the real game assemblies.

## Release status

Version `1.0.0` is built and verified locally. Platform page IDs and `UpdateKeys` will be added only after real publication; this prevents fake or broken update checks.
