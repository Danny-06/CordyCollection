# Cordy Collection: how this project was made

One Unity 2022.3.22f1 project (built-in render pipeline) with the three Cordy ports and a selection screen:

- Cordy (`E:\development\Cordy\Cordy_Unity`), Cordy 2 (`E:\development\Cordy2\Cordy2_Unity`) and Cordy Sky
  (`E:\development\CordySky\CordySky_Unity`) are the sources. They are only read; fixes made to a game there
  reach the collection by running the assembler again.
- `Assets/Games/<Id>/` holds each game (`Cordy1`, `Cordy2`, `Sky`). `Assets/Collection/` holds the shell,
  the selection screen and its art.

## Rebuilding the games part

1. `tools/assemble.py --force` (about 10 minutes): copies each game's Assets (not its Editor folder, not Sky's
   `PortWindow.cs`), gives every asset a new GUID (the three rips share many), moves each game's Resources
   one folder down (`Resources/<Id>/`), prefixes shader names that more than one game uses with `<Id>/`,
   patches the game code (below), writes the per-game helpers and assembly definitions, `GameCatalog.cs`,
   and the merged project settings. `--settings-only` redoes only the generated files and settings.
2. `tools/collection_patches.py`: the hand edits to game code (listed below).
3. Open in Unity (or build, which runs `CollectionBuild.Prepare`: creates the empty `Selector.unity`, puts it
   first in the scene list, sets the import options of the menu art, the player settings and the icon).

## How the games live together

- Each game is its own assembly (`Cordy1Game`, `Cordy2Game`, `CordySkyGame`), so the many classes with the
  same names (the games share an engine) do not collide. The shell is `CordyCollection`.
- Code patches made by `assemble.py` in every game:
  - scene loads (`Application.LoadLevel*`) go through `GameScope`, which loads the game's own scene by path
    (Sky and Cordy 2 both have `Opening`, `BlackScreen`, ...);
  - `PlayerPrefs` becomes `ScopedPrefs` (the game's own `settings.txt` in the save folder, see Saves below);
  - `Application.persistentDataPath` becomes `GameScope.DataPath` (`<save folder>/<Id>/`);
  - `Resources.Load*` becomes `GameResources.*` (`Resources/<Id>/...`);
  - `Shader.Find` becomes `GameScope.FindShader` (tries `<Id>/name` first);
  - `QualitySettings.names` becomes `GameScope.QualityNames` (the quality list holds all games' levels;
    Sky's and Cordy 2's are named `Sky Fast`, `Cordy2 Simple`, ...);
  - `Application.Quit()` goes back to the selection; `KeyCode.Escape` became a key that is never pressed
    (Back belongs to the collection); input reads go through `GameInput`, which is silent while the
    "leave the game?" box is open;
  - `[RuntimeInitializeOnLoadMethod]` became `[CordyCollection.GameStart]`: the shell runs those when the
    game starts, not when the collection starts.
- Project settings that differed (gravity, the layer collision matrix, max angular speed, max timestep,
  quality) are applied by the shell when a game starts and put back afterwards (`GameCatalog.cs`). Layers
  were the same in all three (Cordy 2's list contains the others'); tags and input axes were merged.
- Leaving a game: its `[GameExit]` methods run (Sky and Cordy 2 save what their own Quit saves; Cordy 1 saves
  what closing the window saves), the selection scene is loaded, the game's kept objects are removed, and
  every static field of the game's assembly is put back to what it was when the game was first started
  (`StaticState`), so starting it again works as on a fresh start.
  Fields marked `readonly` are never given a new object: Mono's compiled code keeps the address of the first
  one, so replacing it let the old one be collected and its memory reused (Cordy 2 crashed on its second start).
  Their contents (arrays, lists, dictionaries, sets) are put back in place instead.
- Cordy Sky is portrait: on a phone the screen turns; on a desktop window the window becomes portrait while
  Sky runs and gets its size back afterwards.
- Saves (`SaveStore.cs`): everything is kept in one folder, nothing in the registry (only Unity's own window
  size and quality values still go there):
  - Windows: `Saves` next to `CordyCollection.exe` (if that folder cannot be written, e.g. under Program Files,
    the user's data folder is used and the log says so);
  - Android: `Documents/Cordy Collection` (`AndroidSaves.cs`). Android 10 and older ask for the storage
    permission at the first start. Android 11+ can always write its own files there but needs
    "All files access" to read files it did not create in this install (an earlier install's saves, saves copied
    in by hand): it asks once per install, and again while an earlier install's folder is there without it.
    Without permission, the app's private folder is used. `Editor/CollectionAndroidManifest.cs` adds the
    permissions and `requestLegacyExternalStorage` to the generated manifest;
  - inside: `collection.txt` (last game, menu volume), `<Id>/settings.txt` (what the game kept in PlayerPrefs;
    `ScopedPrefs` now reads and writes this file; plain text: type, key, value per line) and the game's own
    files (`<Id>/`, Sky's `.bin` files). Changes are written every 2 seconds, when leaving a game and when the
    app is paused or closed.
  - The first time a game is started with an empty folder, on Windows its progress is brought over: from the
    collection's earlier registry/user-folder save if there is one, otherwise from that game's own build
    ("Cordy", "Cordy 2", "Cordy Sky"). The old places are only read.

## Hand edits (`collection_patches.py`)

- Cordy 1 `Bootstrap`: no "first 4 levels free, buy the rest" screen on a new save (`PortCompat.GameUnlocked`).
  The standalone Cordy 1 port has the same edit now, so this one finds it already there.
- Exit hooks in Cordy 1 `PortCompat` and in Sky's and Cordy 2's `QuitGame`.
- All three games' `PortCompat.LanguageCode()`: the language picked in the collection's menu
  (`Lang.GameCode`) comes first; null ("automatic") leaves each game to map the system language itself.
- Cordy 2 title (`cordy2_title_v5.prefab`, also changed in the standalone Cordy 2 project): the label under the
  settings button has `maxWidth: 120`, so "CONFIGURACIÓN" and other long translations shrink instead of running
  off the left edge.

## The selection screen and the dialog

Built in code (`SelectorMenu`, `ConfirmDialog`), no uGUI EventSystem (`UiButton` does the pointer work, so
nothing reacts to the games' input set-up). Art, all taken from the games:
- `font.png` + `font.json`: Cordy 2's "Default" font. The games store most UI textures in a packed colour
  format; `tools/rgbb_decode.ps1` turns one into a normal PNG (what the RGBB shaders do), and
  `tools/font_export.py` writes the glyph table. `tools/recolor_font.ps1` then turns the decoded font (blue
  outline, lavender fill) into a white fill with the game's navy outline, so menu text is white; it also
  enlarges the atlas 3x with smoothed edges, so the big "CORDY" title is not blocky.
- `panel_volt.png` (dialogue box), `btn_green.png`, `btn_orange.png`: cut from decoded Cordy 2 atlases with
  `tools/crop_art.ps1`; `tools/keep_main_shape.ps1` then removes bits of neighbouring sprites cut along with them. `card_cordy2.png` is Cordy 2's title art; `card_cordy1.png` and `card_sky.png` are
  title screenshots of the two other builds (sources in `art/`).
- `menu_music.mp3`: Cordy 2's `Music_Intermission` (the music of its own title screen).
- Languages: the button at the top right of the selection screen (or Up arrow, then Enter) opens the language
  list: "automatic" (the system's language) and English, Spanish, French, German, Italian, Russian, Japanese,
  Korean, Chinese, each written in its own letters. The choice is `Language` in `collection.txt` (`Lang.cs`)
  and the games use it too (see the hand edits). Cordy 1 gained these languages in its own port
  (`E:\development\Cordy\Cordy_Unity\PortNotes\lang\README.md`), Cordy 2 gained Russian in its port (Cordy Sky's
  font and wording, see that port's README); Sky has all nine.
- The menu's words are in `Resources/Collection/texts.txt` (all nine languages; `Texts.cs` reads it).
  Russian, Japanese, Korean and Chinese need letters the games' font lacks: `font_<set>.png/.json`, made by
  `tools/menu_fonts.py` from `texts.txt` (letters the games' font has are copied from `font.png`, the others
  drawn from Noto Sans Bold in `fonts/` with the same white fill and navy outline). Run it again after changing
  a text in those languages. `CordyText` picks the font of the language in effect, wraps Japanese, Korean and
  Chinese between characters, and with `maxWidth` shrinks a one-line text that would not fit.
- The launcher icon (`Assets/Collection/Icon/app_icon.png`) is drawn by `tools/make_icon.ps1` from
  `art/icon_face.png`: the games' rounded icon shape with a gold frame (Cordy 1 green, Cordy 2 orange, Sky blue).

- Portrait screens (a phone held upright, a tall window): `SelectorMenu.ApplyLayout` stacks the cards and lays
  them out wide (art left, PLAY right), the language button moves to the bottom, Up/Down choose (Down past the
  last card reaches the language button). It is checked every frame, so turning a phone switches it. The
  language list and the dialogs shrink to fit a narrow screen. On a phone the selection screen turns freely;
  Cordy and Cordy 2 lock landscape while they run (`Shell.SetLandscape`), Cordy Sky portrait.
- README images: `docs/images/` (screenshots of a test build).
- Phones and wide screens (2026-12-04, made in the ports and assembled):
  - `PortScreen.MaxAspect` is 22/9 in Cordy 1 and Cordy 2. `WideBackdrop` (`Plugins/PortCompat`) draws a wider
    texture behind a menu backdrop sprite: Cordy 1's map (`port_map_background_wide.png`, sky extended) and
    Cordy 2's title (`port_cordy2_title_wide.png`, the 22:9 art; the original sprite is hidden).
  - Notch: the app draws under it (`androidRenderOutsideSafeArea`). `PortScreen.SafeInsets` = the safe area
    plus a 3.5% margin on phones (rounded corners); each game's `RescaleScreenFX` moves edge-anchored UI groups
    in by it. The selection screen does the same with `UiKit.SafeArea` (the `Safe` rect in `SelectorMenu`).
  - Sky's `RescaleScreenFX` keeps the UI scale of a tablet on screens under 4 inches wide (it looked small).
  - Phones: master volume is always 1 (`SaveStore.MasterVolume`, `PortCompat.MasterVolume`), the phone's own
    volume controls loudness. Orientation is asked through the Android activity (`Shell.RequestAndroidOrientation`)
    so it works with the rotation lock on.
  - Never copy a port's .cs straight into `Assets/Games`: assemble rewrites attributes and APIs
    (`RuntimeInitializeOnLoadMethod` -> `CordyCollection.GameStart`); a raw copy starts that game at launch.

## Testing

Builds take `-devremote <folder>`: the shell answers in `<folder>/shell` (commands in `ShellRemote.cs`:
`select`, `play`, `back`, `yes`, `no`, `click`, `state`, `shot`, `wait`, `quit`, `lang`, `langs`), the running game's own
remote in `<folder>`. Use the drivers in any of the three projects' `PortNotes/tools/test/remote.py`.
