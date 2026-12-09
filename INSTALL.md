# DualSense TLD — install (English)

The Long Dark does not support the DualSense natively, so adaptive triggers and
full rumble come from a small MelonLoader mod.

## Requirements

- The Long Dark (Steam, current Unity 6 build)
- MelonLoader **0.7.3 or newer** for IL2CPP
- .NET 6 runtime — https://dotnet.microsoft.com/download/dotnet/6.0
- DualSense (PS5) controller, wired USB recommended

## Install

1. Install MelonLoader into the game folder if you have not yet.
   The game lives at `...\SteamLibrary\steamapps\common\TheLongDark`.
2. **Important:** this game loads the mod loader only through the `winhttp.dll` proxy.
   If MelonLoader installed `version.dll`, copy it as `winhttp.dll` next to `tld.exe`:
   ```
   copy version.dll winhttp.dll
   ```
   Without this the game starts as if no mods exist.
3. Copy `DualSenseTLD.dll` into `TheLongDark\Mods\`.
4. Start the game, connect the controller. The lightbar turns blue and gives a
   short rumble to confirm the mod found the pad.

## Uninstall

Delete `Mods\DualSenseTLD.dll`. Nothing else is modified.

## In-game test key

Press **F8** in game to spawn a bow, rifle, revolver, flare gun, arrows and ammo.
Use it to try the effects, then drop or ignore the items.

## Troubleshooting

- **Nothing happens:** the controller is not detected as a raw HID device.
  Close Steam Input for this game (Controller settings → disable Steam Input), then restart.
- **No rumble but lightbar works:** usually the pad is in a Steam-managed mode.
  Try a wired connection and re-plug after the game is already running.
- **Mod added nothing to the log:** check `MelonLoader\Latest.log`; also confirm the
  `winhttp.dll` step above.

## Notes

- Tested with a DualSense over USB. Bluetooth output is implemented but untested.
- Effects are read from the game, nothing is sent anywhere.

---

# DualSense TLD — установка (Русский)

У The Long Dark нет нативной поддержки DualSense. Адаптивные триггеры и полная
вибрация работают через небольшой мод для MelonLoader.

## Требования

- The Long Dark (Steam, текущая сборка на Unity 6)
- MelonLoader **0.7.3 или новее** для IL2CPP
- .NET 6 runtime — https://dotnet.microsoft.com/download/dotnet/6.0
- Геймпад DualSense (PS5), рекомендуется провод USB

## Установка

1. Установи MelonLoader в папку игры, если его ещё нет.
   Игра лежит в `...\SteamLibrary\steamapps\common\TheLongDark`.
2. **Важно:** игра подхватывает загрузчик модов только через прокси `winhttp.dll`.
   Если MelonLoader поставил `version.dll`, сделай его копию с именем `winhttp.dll`
   рядом с `tld.exe`:
   ```
   copy version.dll winhttp.dll
   ```
   Без этого игра запустится так, будто модов нет.
3. Скопируй `DualSenseTLD.dll` в `TheLongDark\Mods\`.
4. Запусти игру и подключи геймпад. Лайтбар загорится синим, пройдёт короткий
   импульс вибрации: мод нашёл геймпад.

## Удаление

Удалить `Mods\DualSenseTLD.dll`. Больше ничего не меняется.

## Тестовая клавиша

Нажми **F8** в игре, чтобы получить лук, винтовку, револьвер, ракетницу, стрелы
и патроны. Удобно проверить эффекты, потом предметы можно выбросить.

## Если не работает

- **Совсем ничего:** геймпад не виден как HID-устройство. Отключи Steam Input
  для этой игры (Настройки контроллера → выключить Steam Input) и перезапусти.
- **Лайтбар работает, вибрации нет:** геймпад в режиме, которым управляет Steam.
  Попробуй провод и переподключи уже во время работы игры.
- **В логе нет мода:** смотри `MelonLoader\Latest.log` и проверь шаг с `winhttp.dll`.

## Примечания

- Проверено на DualSense по USB. Вывод по Bluetooth реализован, но не тестировался.
- Мод только читает состояние игры и управляет геймпадом, никуда ничего не отправляет.
