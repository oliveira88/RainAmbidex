# Rain Ambidex

A Rain World mod that allows independent throwing for each hand. Instead of X throwing with both hands, X now throws only the left hand, and a configurable key throws only the right hand.

## Features

- Independent left and right hand throwing
- Configurable keybind for right hand throw via the in-game Controls menu
- Toggle on/off via the Remix mod configuration menu

## Requirements

- [BepInEx 5](https://github.com/BepInEx/BepInEx)
- [Improved Input Config: Extended](https://steamcommunity.com/sharedfiles/filedetails/?id=3458119961)

## Installation

1. Install Improved Input Config: Extended
2. Drop the `oliveira88.rainambidex` folder into `Rain World\RainWorld_Data\StreamingAssets\mods\`
3. Enable the mod in the Remix menu

## Building from Source

### Requirements

- Visual Studio 2022 or Rider
- Rain World with BepInEx installed
- [Improved Input Config: Extended](https://steamcommunity.com/sharedfiles/filedetails/?id=3458119961) installed

### Setup

1. Open `GameLibs.props` and set `RainWorldPath` to your Rain World installation path:

```sh
C:\Program Files (x86)\Steam\steamapps\common\Rain World
```

2. Get the required DLLs from game folder and place them in `/lib`:

**Game DLLs** (`Rain World\RainWorld_Data\Managed\`):

- `Assembly-CSharp.dll`
- `UnityEngine.dll`
- `UnityEngine.CoreModule.dll`

**BepInEx DLLs** (`Rain World\BepInEx\core\`):

- `BepInEx.dll`

**Plugin DLLs** (`Rain World\BepInEx\plugins\`):

- `HOOKS-Assembly-CSharp.dll`

**Mod DLLs** (`Rain World\RainWorld_Data\StreamingAssets\mods\`):

- `improved-input-config\plugins\ImprovedInput.dll`
- `improved-input-config\plugins\ImprovedInput.xml`

3. Build the project
