# PixelDash

A small one-button auto-runner for Unity 6. The runner keeps running right; you jump over gaps,
spikes and enemies, collect coins and reach the door at the end of each stage.

## How to play

| Input | Action |
|---|---|
| Tap / left click / Space / Up / W / Z | Jump |
| Hold the same button | Jump higher |

- The runner hops over one-tile steps by itself.
- Land on an enemy to defeat it and bounce. Touching it from the side costs a heart.
- Falling into a pit costs a heart and puts you back a few tiles before it.
- Three hearts per stage. Hearts in the stage restore one.
- Best coins and time per stage are saved on the device.

## Project layout

| Path | What |
|---|---|
| `Assets/PixelDash/Stages/stage_NN.txt` | Stages, one character per tile (see below) |
| `Assets/PixelDash/Scripts/Runtime` | Game code (`PixelDash` assembly) |
| `Assets/PixelDash/Scripts/Editor` | Project setup, art import settings and the build |
| `Assets/PixelDash/Data/artset_main.asset` | Which sprite is used for what (generated) |
| `Assets/PixelDash/Art/Kenney` | Art from Kenney's Pixel Platformer |
| `Assets/PixelDash/Tests` | Edit mode and play mode tests |

## Stages

A stage file has a header, a `---` line, and the map. The last map line is the bottom row.

```
title: Green Meadow
theme: 0
---
.......ooooo........
..P...........w...G.
####################
```

| Character | Tile |
|---|---|
| `.` | Empty |
| `#` | Ground (grass, sand or snow on top depending on the theme) |
| `=` | One-way platform (jump up through it) |
| `B` | Block |
| `o` | Coin |
| `h` | Heart |
| `^` | Spikes |
| `w` | Walking enemy |
| `f` | Flying enemy |
| `P` | Player start (exactly one) |
| `G` | Goal door (exactly one) |

Themes: `0` meadow, `1` dunes, `2` snowfield.

A full jump rises about 3 tiles and clears a gap of about 4 tiles; the numbers are in `PlayerTuning`.
`StageReachabilityTests` checks that every stage can be finished, so run the edit mode tests after
changing a stage.

To add a stage, add `stage_04.txt` and run **Tools > PixelDash > Run Project Setup** (or
**Tools > Typed Addressables > Register Addresses**). The game counts stages from the Addressables
catalog, so no code changes are needed.

## Addressables

Content is loaded with typed keys from the
[TypedAddressables](../TypedAddressables) package, referenced from `Packages/manifest.json` as a local
`file:` package:

```csharp
[AssetPath("Assets/PixelDash/Stages/stage_{Number:00}.txt", Group = "Stages")]
public readonly partial struct StageKey : IAssetKey<TextAsset> { public readonly int Number; ... }

var handle = new StageKey(1).LoadAssetAsync();   // AsyncOperationHandle<TextAsset>
```

`GetAddress()` is generated into `*.AssetKeys.g.cs`. The setup checks every key against the assets
(type, file name format, duplicate addresses) and registers them in the `Stages` and `Art` groups.

## Building

- **Tools > PixelDash > Build Windows** builds the Addressables content and the player into
  `Builds/Windows/PixelDash.exe`.
- From the command line:

  ```
  Unity.exe -batchmode -projectPath . -executeMethod PixelDash.Editor.BuildTool.BuildWindowsAndExit -logFile build.log
  ```

Entering play mode in the editor uses the Addressables "Use Asset Database" mode, so no content build is
needed for that.

## Credits

- Art: [Pixel Platformer](https://kenney.nl/assets/pixel-platformer) by Kenney (www.kenney.nl),
  CC0 1.0. See `Assets/PixelDash/Art/Kenney/License.txt`.
- Sound effects are synthesised in code (`SoundEffects`).
