# PogoPractice

Practice mod for **The Pogo Witch** (speedrun practice for *Individual Levels: All Medallions* and *All Bonus Doors*).

## The problem
After you collect every medallion and use every bonus door in your first playthrough, the game saves that progress. When you replay levels from the Nexus, they no longer spawn, so these categories can't be practiced.

## What the mod does
It uses Harmony to patch three functions:

- `MedallionsManager.LoadMedalsFromSave()` and `BonusDoor.ActivateFromSave()` are skipped, so medallions and bonus doors always spawn in the Nexus.
- `SaveSystem.SaveData()` gets a small prefix that removes duplicate entries from the `medallions` and `deliveredMedals` lists right before the game saves. Without it, re-collecting medallions would inflate the counter on the profile screen (e.g. 59/26).

That is the only change the code makes to your save data (see `Class1.cs`). Remove the mod and the game behaves as normal.

## Installation
1. Install [MelonLoader](https://github.com/LavaGang/MelonLoader) (version used: v0.7.3) on `The Pogo Witch.exe` with the official installer.
2. Launch the game once until the main menu, then close it.
3. Download `PogoPractice.dll` from the [Releases](../../releases) page and put it in the game's `Mods` folder.

To remove it: move `PogoPractice.dll` out of `Mods`, or uninstall MelonLoader.

## Building from source
- .NET 6.0 class library.
- Add references to: `MelonLoader.dll`, `0Harmony.dll`, `Il2CppInterop.Runtime.dll` (in `MelonLoader\net6`) and `Assembly-CSharp.dll`, `UnityEngine.CoreModule.dll`, `Il2Cppmscorlib.dll` (in `MelonLoader\Il2CppAssemblies`). Paths in the `.csproj` point to my install, so adjust them to yours.
- Game assemblies are not included in this repo.

## Notes
- Back up your save folder (`AppData\LocalLow\...\PogoWitch`) before using any mod.
- A game update may break the mod.
- Made by chufran. Not affiliated with the game's developer.
