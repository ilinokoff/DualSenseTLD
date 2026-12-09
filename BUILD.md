# Build

The mod is built against the IL2CPP assemblies that MelonLoader generates inside the
game folder, so it must be compiled on a machine that has the game installed.

## Prerequisites

- .NET 6 SDK or newer (`dotnet --version`)
- MelonLoader 0.7.3+ installed in the game, started at least once so that
  `MelonLoader\Il2CppAssemblies` exists
- The game version the assemblies were generated from

## Build

```bat
cd mod
dotnet build -c Release -p:GameDir="D:\SteamLibrary\steamapps\common\TheLongDark"
```

`GameDir` defaults to a Steam path; always pass your own. The output goes to
`mod\bin\Release\net6.0\DualSenseTLD.dll`.

## Install for testing

```bat
copy mod\bin\Release\net6.0\DualSenseTLD.dll "%GameDir%\Mods\"
```

Then check `%GameDir%\MelonLoader\Latest.log` for `DualSenseTLD loaded` and
`Event cues installed: N`.

## Layout

```
src/DualSenseLib/   standalone HID library (no MelonLoader dependency)
  HidNative.cs      P/Invoke for hid.dll / setupapi.dll
  DualSenseDevice.cs  output reports, rumble, lightbar, player LEDs, BT CRC
  InputReader.cs    background thread reading trigger positions
  TriggerEffect.cs  adaptive trigger effect blocks
mod/                MelonLoader plugin
  Core.cs           per-frame driver, weather, health, movement, lightbar
  Events.cs         table of game methods turned into haptic cues
  Spawn.cs          F8 test spawner
```
