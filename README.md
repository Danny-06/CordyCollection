# Cordy Collection

**Cordy**, **Cordy 2** and **Cordy Sky** in one app, for Windows and Android.

The three games were made by SilverTree Media. This is an unofficial fan project, not connected with them: it
rebuilds the original Android releases as Unity projects and puts them together behind one menu.

<p align="center">
  <img src="docs/images/menu.jpg" alt="The selection screen" width="68%">
  <img src="docs/images/menu_portrait.jpg" alt="The selection screen on a portrait screen" width="19%">
</p>

| Cordy | Cordy 2 | Cordy Sky |
| :---: | :---: | :---: |
| <img src="docs/images/cordy.jpg" alt="Cordy" height="220"> | <img src="docs/images/cordy2.jpg" alt="Cordy 2" height="220"> | <img src="docs/images/cordy_sky.jpg" alt="Cordy Sky" height="220"> |

## What's in it

- **A selection screen** with the three games. You can use a mouse, touch, the keyboard (arrows + Enter) or a
  gamepad. On a portrait screen (a phone held upright) the cards are stacked one above the other.
- **Back / Escape** inside a game asks "leave the game?" and returns to the selection screen. On the selection
  screen it asks whether to quit.
- **All levels unlocked** and no in-app purchases.
- **Languages:** English, Spanish, French, German, Italian, Russian, Japanese, Korean and Chinese.
  - The language button on the selection screen (top right; at the bottom on a portrait screen) picks one for the menu and all three games.
    "Automatic" follows the system language.
  - Cordy 1 originally had English only; its translations were added for this collection. Some reuse Cordy 2's
    official wording.
  - Cordy 2 originally had no Russian. It now uses Cordy Sky's official Russian font and wording, plus
    translations written for this collection.
- **Saves next to the app:**
  - Windows: a `Saves` folder beside `CordyCollection.exe`. To move or back up your progress, copy that folder.
  - Android: `Documents/Cordy Collection`. On Android 11 and newer the app asks once for "All files access", so
    it can read saves from an earlier install.
  - On Windows, the first start of a game brings over its progress from that game's own standalone build, if
    there is one.
- **The games keep running when the window loses focus.**
- **Cordy Sky is portrait:** a phone turns the screen; on Windows the window turns portrait while Sky runs.
- **Fits wide screens and phones:** Cordy and Cordy 2 fill screens up to 22:9 (wider art for Cordy 1's map
  and Cordy 2's title screen). On phones the games draw under the notch, but buttons and counters stay clear
  of the notch and the rounded corners. Sky's buttons are sized for phone screens. Game sound plays at full
  level on phones (use the phone's volume keys).

## Download

See [Releases](../../releases):

- **Windows:** unzip `CordyCollection-Windows.zip` anywhere you can write to (not under Program Files, or the
  saves go to your user folder) and run `CordyCollection.exe`.
- **Android:** install `CordyCollection.apk`. You need to allow installs from unknown sources.

Each release has its own version number (v1.0, v1.1, ...) and notes on what changed. The version you have is
shown in the bottom right corner of the selection screen and, on Windows, in the window's title bar; please
mention it when you report a problem. A newer APK installs over an older one and keeps your saves.

## Releasing a new version

The version is set in one place, `Assets/Collection/Scripts/AppVersion.cs`: raise `Name`, and `AndroidCode` by
one (Android only takes an APK as an update when its code is higher). Build both platforms and publish them as a
new GitHub release `v<Name>` with notes on what changed. Earlier releases stay as they are.

## Building it yourself

1. Install **Unity 2022.3.22f1** with Windows and/or Android build support.
2. Open this folder as a project. The first import takes a while (about 33,000 assets).
3. Use the menu **Cordy Collection > Build Windows (64-bit)** or **Build Android (APK)**. The output goes to
   `Builds/`.

From the command line:

```
Unity.exe -batchmode -quit -projectPath <this folder> -buildTarget StandaloneWindows64 ^
  -executeMethod CollectionBuild.BatchBuild -cordyTarget StandaloneWindows64 -cordyOut <output folder>
```

For Android, use `Android` in both target arguments.

## Project layout

| Folder | What it holds |
| --- | --- |
| `Assets/Collection` | The collection itself: shell, selection screen, dialogs, saves, languages, build scripts, menu art. |
| `Assets/Games/Cordy1`, `Cordy2`, `Sky` | The three games. Each one compiles as its own assembly, so their same-named classes don't collide. |
| `PortNotes` | How the project was made, and the tools that made it. Start with [PortNotes/README.md](PortNotes/README.md). |

The games in `Assets/Games` were copied in from three separate port projects and adapted by
`PortNotes/tools/assemble.py` and `collection_patches.py`. You don't need those scripts to open or build this
project. They only bring later changes over from those port projects, which aren't part of this repository.
Running `assemble.py --force` replaces the game folders, so edits made directly in `Assets/Games` would be lost.

## Testing

Start a build with `-devremote <folder>` to drive it from scripts: the shell takes commands from `<folder>/shell`
(`select`, `play`, `back`, `yes`, `no`, `lang`, `shot`, `state`, ...; see `Assets/Collection/Scripts/ShellRemote.cs`).
