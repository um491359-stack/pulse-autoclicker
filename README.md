# Pulse Autoclicker + Toolkit (v3.0 Aurora)

Single-file Windows app merging the Lyre and 5ol feature sets. No installer, no dependencies beyond .NET Framework 4.8 (included in Windows 10/11).

## Download
- Grab `PulseAutoclicker.exe` from the release asset or the ZIP, run it. Nothing else to install.

## Pages
- **Dashboard** — live status, measured CPS, uptime, Roblox detection, CPU/mem/GPU stats, jump buttons.
- **Combat** — autoclicker: 1–500 CPS exact or random range, duty cycle (hold time), left/right/middle button, toggle or hold mode, global hotkey capture, save/load/delete presets, and **Roblox-only mode** (clicks pause automatically when Roblox is not the foreground window). Hold is always released cleanly on stop/alt-tab.
- **Gaming** — Game Mode (Roblox high priority, background trim, High Performance power plan, restore on disable), ping burst test, PC stats.
- **Utility** — resolution presets + custom W/H, apply/restore/fit Roblox, brightness slider, 8 gamma colour grades (Vivid, Clarity, Cinematic, Sunset, Arctic, Retro, Noir, Dream) with Roblox-only option.
- **Mods** — Roblox FastFlags editor: auto-detects Roblox/Froststrap/Bloxstrap/Voidstrap install, read/apply/restore `ClientAppSettings.json`, 4 presets, import/export.
- **Overlays** — click-through layered overlay: CPS, FPS, ping, WASD, mouse buttons, clock. Drag-to-position preview, show/hide, Roblox-only.
- **Record** — screen recorder (MJPEG AVI) + instant replay ring buffer (5–120 s), hotkeys F8 record, F9 toggle replay, Alt+F10 save clip.
- **Music** — play local audio library (MCI): MP3/WAV, volume, position.
- **Macros** — input recorder + playback, plus 12 Auto Kits (crossbow, hannah, reaper, beatrix, detector, stella, void, fisher, whim, ginger, pirate, evelynn) that press your number keys while Roblox is in front.
- **Tweaks** — 24 reversible Windows/Roblox tweaks grouped by section (FPS, Input, Background & privacy, Windows extras, Advanced). Every registry change is backed up; Restore puts everything back.
- **Settings** — global options, data folder, about.

## Notes
- Data lives in `%APPDATA%\PulseAutoclicker` (settings, presets, tweak backups); recordings go to `Documents\Pulse\Recordings`, music library at `Documents\Pulse\Music`.
- Admin-only switches are marked; a few tweaks need Pulse launched as administrator.
- Closing the window restores temporary changes: resolution, gamma, power plan, process priority.
- Built with csc from .NET Framework 4.8, C# 5, `/target:winexe` (AnyCPU).

## v3.0 Aurora
- New vector-icon sidebar, gradient cards, animated toggles, gradient sliders and pill meters.
- Borderless resizable window with rounded corners, custom caption buttons, drag anywhere on the top bar.
- Fixed the clicker worker start on launch; added Roblox-foreground gating and guaranteed button release on stop.
- Smarter Roblox FFlags discovery across every install family and location.
