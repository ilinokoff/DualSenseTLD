# DualSense TLD

[![Download](https://img.shields.io/badge/download-latest%20release-2ea44f)](https://github.com/ilinokoff/DualSenseTLD/releases/latest)
[![License](https://img.shields.io/badge/license-all%20rights%20reserved-lightgrey)](LICENSE)
[![Support](https://img.shields.io/badge/support-donate-ff69b4)](https://donatex.gg/donate/ilinokoff)

Adaptive triggers and full haptics for **The Long Dark** on PlayStation 5 `DualSense`,
driven by a small MelonLoader mod.

The game only supports generic gamepads — no trigger tension, no fine rumble.
This mod reads the game's own state every frame and writes straight to the controller
over HID, so every effect follows what is actually happening in the world.

---

## Effects

### Weapons
| Action | Feedback |
| --- | --- |
| Aiming (rifle / revolver / flare gun) | light even R2 resistance, L2 tension |
| Shot | recoil burst, strongest on the rifle |
| Reload / dry fire | short mechanical clicks |
| Bowling the bow | smooth R2 resistance through the whole draw |
| Arrow release | heavy kick |

### Fire and light
| Item | Feedback |
| --- | --- |
| Match | short scratch buzz, then soft irregular flame |
| Torch | warmer sustained flicker |
| Flare | most aggressive of the three, harder and more erratic ignite kick |
| Kerosene lamp | click on/off, faint background while lit |
| Flashlight | click on/off |

### World and body
| Situation | Feedback |
| --- | --- |
| Wind | low-frequency rumble scaled to real wind speed, ~1 s fade in/out, silent when sheltered |
| Blizzard | irregular gusts that build and drop, never a flat drone |
| Cold | fast irregular shivering that strengthens with freezing level |
| Sprinting | footsteps on alternating motors, random weight and timing |
| Wolf / bear / cougar nearby | stalking pulse that quickens with proximity, stops when the animal dies |
| Injury | heavy hit on pain, stagger and broken ribs |
| Low condition | double heartbeat that speeds up as health drops |

### Lightbar
Calm blue by default, icy and breathing in the cold, warm flicker with any open flame,
red pulse in time with the heartbeat when close to death.

---

## Install

1. Install **MelonLoader 0.7.3+** (IL2CPP) into the game folder and the **.NET 6 runtime**.
2. **Important:** The Long Dark only picks up MelonLoader through the `winhttp.dll` proxy.
   If only `version.dll` is present, copy it:
   ```bat
   copy version.dll winhttp.dll
   ```
3. Drop `DualSenseTLD.dll` into `TheLongDark\Mods\`.
4. Launch the game, connect the pad. A short rumble and a blue lightbar mean it is alive.

Full instructions with troubleshooting: `INSTALL.md`.

## Test key

**F8** spawns a bow, rifle, revolver, flare gun, arrows and ammo so the effects can be
tried without a long playthrough.

## Notes

- Tested on a DualSense over USB. Bluetooth output is implemented but untested.
- No game files are modified. Delete `Mods\DualSenseTLD.dll` to uninstall.
- If the pad is not picked up, turn **Steam Input** off for this game.
- The mod only reads game state locally and drives the controller. Nothing is sent anywhere.

## Support the project

The mod is free and will stay free. If it made your playthrough better, you can
[buy me a coffee](https://donatex.gg/donate/ilinokoff). It keeps development going:
new effects, fixes after game updates, and testing on more hardware.

## License

All rights reserved. You may download and play for free, share a link to this repository,
and mention the mod in reviews or videos with credit. You may not reuse the source code in
another project, publish modified versions, or sell the mod or put it behind a paywall.
Full terms in [LICENSE](LICENSE).

---

# DualSense TLD (RU)

Адаптивные триггеры и полная вибрация для **The Long Dark** на геймпаде PlayStation 5
`DualSense`, через небольшой мод для MelonLoader.

Игра знает только обычные геймпады: ни натяжения триггеров, ни тонкой вибрации.
Мод каждый кадр читает состояние игры и пишет напрямую в контроллер по HID, поэтому
эффекты зависят от того, что реально происходит в мире.

## Эффекты

- **Оружие.** При прицеливании винтовка, револьвер и ракетница дают лёгкое ровное
  сопротивление на R2 и натяжение на L2. Выстрел — отдача, у винтовки сильнее.
  Перезарядка и осечка дают короткие щелчки.
- **Лук.** Ровное натяжение R2 по всему ходу, сильный толчок при выходе стрелы.
- **Огонь.** Спичка чиркает и потом мягко мерцает, факел теплее и устойчивее,
  фальшфеер самый агрессивный, с жёстким толчком при поджиге. Керосиновая лампа и
  фонарь щёлкают при включении, у лампы лёгкий фон.
- **Ветер.** Низкочастотный рокот по реальной силе ветра, плавно появляется и гаснет
  примерно за секунду, полностью замолкает в укрытии.
- **Метель.** Неровные порывы, которые нарастают и стихают.
- **Холод.** Частая неровная дрожь, усиливается и учащается с уровнем замерзания.
- **Бег.** Шаги с чередованием моторов, случайной силой и тактом.
- **Хищники.** Волк, медведь и пума рядом дают «крадущийся» пульс, который учащается
  с приближением и прекращается, когда зверь мёртв.
- **Травмы.** Удар при боли, пошатывании и переломе ребра.
- **Слабое здоровье.** Двойной удар сердца, который учащается по мере падения здоровья.
- **Лайтбар.** Спокойный синий, на холоде ледяной и «дышащий», у открытого огня тёплый
  и мерцающий, при смерти красный пульс в такт сердцу.

## Установка

1. Поставь **MelonLoader 0.7.3+** (IL2CPP) в папку игры и **.NET 6 runtime**.
2. **Важно:** The Long Dark подхватывает MelonLoader только через прокси `winhttp.dll`.
   Если в папке есть только `version.dll`, сделай копию:
   ```bat
   copy version.dll winhttp.dll
   ```
3. Скопируй `DualSenseTLD.dll` в `TheLongDark\Mods\`.
4. Запусти игру и подключи геймпад. Короткая вибрация и синий лайтбар — мод работает.

Подробная инструкция с решением проблем: `INSTALL.md`.

## Тестовая клавиша

**F8** выдаёт лук, винтовку, револьвер, ракетницу, стрелы и патроны, чтобы проверить
эффекты без долгой игры.

## Примечания

- Проверено на DualSense по USB. Вывод по Bluetooth реализован, но не тестировался.
- Файлы игры не меняются. Удалить `Mods\DualSenseTLD.dll` — мод убран.
- Если геймпад не виден, отключи **Steam Input** для этой игры.
- Мод только читает состояние игры локально и управляет контроллером, ничего никуда
  не отправляет.

## Поддержать

Мод бесплатный и таким останется. Если с ним играть стало приятнее, можно
[скинуть на кофе](https://donatex.gg/donate/ilinokoff). Это идёт на новые эффекты,
починку после обновлений игры и тесты на другом железе.

## Лицензия

Все права защищены. Скачивать и играть можно бесплатно, давать ссылку на репозиторий
и упоминать мод в обзорах с указанием автора—тоже. Нельзя брать код в свои проекты,
публиковать изменённые версии, продавать мод или закрывать его платным доступом.
Полные условия в файле [LICENSE](LICENSE).
