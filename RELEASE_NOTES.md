# DualSense TLD 1.1.0

Adaptive triggers and full haptics for The Long Dark on the PS5 DualSense.

## Effects

| Situation | What you feel |
| --- | --- |
| Aiming a rifle, revolver or flare gun | light even resistance on R2, tension on L2 |
| Shot | recoil burst, strongest on the rifle |
| Bow draw | smooth resistance through the whole pull |
| Arrow release | heavy kick |
| Match / torch / flare | scratch on ignite, then flame flicker; the flare is the roughest |
| Kerosene lamp, flashlight | click on and off |
| Wind | low rumble following real wind, hands off when you are sheltered |
| Blizzard | irregular gusts |
| Cold | shivering that grows with the freezing level |
| Sprinting | footsteps on alternating motors |
| Wolf, bear or cougar nearby | pulse that quickens as it closes in |
| Injury, broken rib | heavy hit |
| Critical condition | heartbeat that speeds up as you fade |
| Lightbar | calm blue, icy in the cold, warm with flame, red with a heartbeat when dying |

## Installation

1. Install MelonLoader 0.7.3+ (IL2CPP) and the .NET 6 runtime.
2. **Important:** this game loads MelonLoader only through the `winhttp.dll` proxy.
   If the game folder has `version.dll` but no `winhttp.dll`, copy it:
   ```
   copy version.dll winhttp.dll
   ```
3. Copy `DualSenseTLD.dll` into `TheLongDark\Mods\`.
4. Start the game and connect the pad: a short rumble and a blue lightbar mean it works.

Full guide with troubleshooting: `INSTALL.md` in the archive.

## Test key

Press **F8** in game to spawn a bow, rifle, revolver, flare gun, arrows and ammo.

## Notes

- Tested on a DualSense over USB. Bluetooth output is implemented but untested.
- Turn Steam Input off for this game if the pad is not picked up.
- No game files are modified. Delete `Mods\DualSenseTLD.dll` to remove the mod.
- The mod only reads game state locally and drives the controller; nothing is sent anywhere.

## Support

If the mod made your game better, you can [donate here](https://donatex.gg/donate/ilinokoff).
