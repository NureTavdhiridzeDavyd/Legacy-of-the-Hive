# Legacy of the Hive — The Fallen Guardian

**Version 1.0.0 — Final Release candidate** · Unity 6000.7.0f1 · 2D arena survival

A small dark-fantasy pixel-art survival game built for the HNURE game development coursework. A guardian must survive the corrupted hive and confront its former king.

## Run the game (Unity)

1. Extract the complete `LegacyOfTheHive1` folder to a new directory. Do not overwrite v0.1–v0.4.
2. In Unity Hub select **Add → Add project from disk**, then choose the extracted folder containing `Assets`, `Packages` and `ProjectSettings`.
3. Open with Unity **6000.7.0f1**. Allow package import and script compilation to complete.
4. Open `Assets/Scenes/Loading.unity` (double-click it in the Project window), or use **Hive → Open Game Menu**.
5. Set the Game view to **16:9** (other aspect ratios use a fixed 16:9 viewport).
6. Press Play. Select **Play → Story Mode / Endless Mode → Hero & Skin → Arena → Start**.

No manual Inspector wiring or external assets are required. The initial import can show legacy Input Manager and Built-in Render Pipeline deprecation warnings. Both were retained to preserve the accepted prototype; red Console errors must be investigated.

## Modes

- **Story:** ten waves; Corrupted Queen at wave 3, Fallen Sentinel at wave 6, Fallen King at wave 10. Defeating the King completes the run.
- **Endless:** no victory cap; difficulty increases, bosses recur, a separate high score is recorded.

## Controls

| Key | Action |
|---|---|
| WASD / arrow keys | Move |
| Mouse | Aim |
| Left mouse / Space | Primary attack |
| Q | Ultimate (full charge) |
| Left / Right Shift | Dash (3-second initial cooldown) |
| Esc | Pause / return to menu after results |
| 1 / 2 / 3 | Select upgrade |
| R | Restart after victory or defeat |

## Heroes

| Class | HP | Speed | Primary attack | Ultimate |
|---|---:|---:|---|---|
| Guardian | 100 | 5 | Energy slash, 2 damage | Wrath of the Hive: shockwave, 12 damage, 3 seconds protection |
| Arcanist | 75 | 4.5 | Magic orb, 4 direct damage, splash damage | Meteor Shower: up to five targeted impacts |
| Shadow | 85 | 6.1 | Two throwing blades, 1 damage each | Phantom Strikes: up to five targeted slashes, evasion |

Each class has two distinct pixel-art costumes. Skins are cosmetic. Upgrades change stats only during the current run. Health pickups may drop from regular enemies. Each pickup heals up to 20 HP. Ultimate kills do not recharge the ultimate.

## Arenas

- **Forgotten Temple:** original amber temple floor, pillars and damaging rune traps.
- **Cursed Forest:** newly drawn forest floor, tree and rock obstacles, poison pools.
- **Frozen Sanctuary:** newly drawn icy stone floor, ice barriers, frost zones that reduce movement speed.

The three arenas share the same camera and boundary dimensions, but their layouts and hazards are different. Barriers block player movement, enemy movement and projectiles; enemies use a small visibility-graph route planner around rectangular obstacles.

## Windows build

In Unity, stop Play Mode. Use **Hive → Validate Project**, then **Hive → Build Windows x64**. If Windows Build Support is missing, install it for the selected editor through Unity Hub. The output is `Builds/Windows/LegacyOfTheHive.exe` with its accompanying Unity data files. Keep the entire build directory together. Alternatively use **File → Build Profiles → Windows**, with `Loading` first and `MainGame` second.

The ZIP contains source, not a precompiled EXE. The editor must compile and test it before a release build can be accepted.

## Project structure

- `Assets/Scenes/` — `Loading`, `MainGame`, preserved lab sandbox and sample scene.
- `Assets/Scripts/` — C# gameplay, UI, audio synthesis, arena routing and visual effects.
- `Assets/Prefabs/` — player projectile, enemy, explosion and original lab prefabs.
- `Assets/Resources/HiveArt/` — runtime sprites, costumes, maps, obstacle/hazard and attack art.
- `Assets/Editor/` — optional project validation and Windows build commands.
- `Documentation/` — requirements, QA checklist and static validation results.

The original lab assets remain available; the final game loads the redrawn runtime resources. New graphics were drawn as original pixel-art assets with programmatic drawing. Audio is original, synthesized at runtime (32-second musical loop and combat sound effects). No new third-party dependencies were introduced.

## Release history

v0.1 prototype → v0.2 bosses and ultimate → v0.3 classes → v0.4 arenas and improved ultimates → v1.0 final release candidate. Keep the prior archives as the versions used for the development video series.

## Verification status

Static archive/reference/asset checks were performed outside Unity. **Compilation, Play Mode, gameplay balance, audio playback, and Windows build have not been independently executed for this version.** See `Documentation/QA_CHECKLIST.md`. The previous accepted v0.4 was the implementation baseline; v1.0 requires fresh local acceptance.

Developed by David Tavdhiridze (Тавдгірідзе Давид).
