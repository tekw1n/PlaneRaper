# PlaneRaper

One-handed, portrait, 16-bit arcade space shooter for Android and iOS. Unity 6000.3.8f1, Universal 2D (URP), Input System.

## Sources of truth
- `docs/GDD.md` (Turkish) decides the rules and the numbers. Read the section you work on first. Code comments point to it, as in `GDD 2.3`.
- `README.md` holds the roadmap. Phases after the MVP follow GDD 10.4, starting with Near Miss.
- When a change alters a rule or finishes a roadmap item, update the GDD or the README in the same PR.

## Layout
- `Assets/Scripts/` (`PlaneRaper.asmdef`): `Core`, `Data`, `Enemies`, `Player`, `UI`, `Visuals`.
- `Assets/Data/`: ScriptableObjects. `GameBalance.asset` holds the tuning values, `Enemies/` and `Waves/` the content.
- `Assets/Tests/EditMode/`: unit tests. `Assets/Scenes/SampleScene.unity` is the only scene.
- `Tools/generate_*.py`: draw or synthesize the ships, background, HUD, font and sound effects. `Tools/build_music.py` arranges the music.

## Rules
- Tuning values belong in `GameBalanceSO` or the data assets, not in code.
- Bullets, enemies, explosions and shockwaves come from an `ObjectPool`. Do not `Instantiate` or `Destroy` during a run.
- `TimeController` is the only owner of `Time.timeScale`. Things that must run in real time use `Time.unscaledDeltaTime`.
- Put logic with branches in plain classes that EditMode tests can reach, like `SlowMoTimer` or `FeverState`.
- Do not edit generated PNG, WAV, OGG or TTF files by hand: change the script in `Tools/` and run it again.
- Textures under `Assets/Art/` get their import settings from `Assets/Editor/PixelArtImporter.cs` (32 pixels per unit, point filter).

## Checks
- Run the `verify` skill (`.claude/skills/verify/`) before every PR: EditMode tests, and a gameplay video for visible changes.
- Delete each video and its frames as soon as the user has seen it. Delete temporary project copies at the end of a step.
