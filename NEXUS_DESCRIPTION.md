DualSense TLD - adaptive triggers and full rumble for The Long Dark
=========================================================================

ENGLISH
=======

Short description (Nexus "Summary" field, 350 chars max):

Adds full DualSense support to The Long Dark: adaptive trigger resistance for bow,
rifle, revolver and flare gun, haptics for fire, sprinting, freezing, wind gusts,
nearby predators, injuries and low health, plus a mood lightbar. Requires MelonLoader.


Full description
----------------

The Long Dark only knows generic gamepads: no trigger tension, no fine haptics.
This mod reads the game's own state every frame and drives the DualSense directly
over HID, so everything reacts to what is actually happening in the world.

WEAPONS
- Rifle, revolver, flare gun: light even resistance on R2 while aiming, so the pull
  has weight without blocking fast repeat shots.
- Aiming tension on L2.
- Recoil burst on every shot, stronger for the rifle.
- Reload and dry-fire cues.

BOW
- Smooth, even R2 tension through the whole draw.
- Heavy release kick when the arrow leaves.

FIRE AND LIGHT
- Match: a short scratch buzz, then a soft irregular flame.
- Torch: warmer sustained flicker.
- Flare: the most aggressive of the three, stronger and more erratic, with a hard
  ignite kick.
- Kerosene lamp and flashlight: click on and off, faint background for the lamp.

WORLD AND BODY
- Wind: low-frequency rumble that follows real wind strength, fading in and out over
  about a second. Fades out completely when the game counts you as sheltered.
- Blizzard: irregular gusts that build and drop, never a flat drone.
- Cold: fast irregular shivering that grows stronger and more frequent as the
  freezing level rises.
- Sprinting: footsteps with alternating motors, random weight and timing.
- Nearby predators (wolf, bear, cougar): a stalking pulse that quickens and
  strengthens with proximity, and stops when they die or leave.
- Injury: heavy hit on pain effects, low health stagger and broken ribs.
- Low health: a double heartbeat that speeds up and strengthens as condition drops.

LIGHTBAR
- Calm blue by default, icy and breathing on cold, warm flickering with any open
  flame, red pulse in time with the heartbeat when close to death.

TECHNICAL
- Trigger and rumble output is only re-sent when it changes; nothing restarts
  mid-effect, so there are no motor clicks.
- Intensity curve is perceptual rather than linear, with slight randomness so the
  rumble never feels mechanical.
- Test key F8 spawns a bow, rifle, revolver, flare gun, arrows and ammo.

REQUIREMENTS
- MelonLoader 0.7.3+ (IL2CPP), .NET 6 runtime.
- IMPORTANT: The Long Dark only loads MelonLoader through the winhttp.dll proxy.
  Copy version.dll to winhttp.dll in the game folder if it is not there yet.
- DualSense over USB (tested). Bluetooth output is implemented but untested.
- Turn off Steam Input for this game if the pad is not picked up.

Notes
- No game files are modified. Delete Mods\DualSenseTLD.dll to uninstall.
- Nothing is sent anywhere; the mod only reads game state locally.


РУССКИЙ
=======

Краткое описание (поле Summary, до 350 символов):

Полная поддержка DualSense в The Long Dark: сопротивление триггеров для лука,
винтовки, револьвера и ракетницы, вибрация огня, бега, холода, метели, хищников,
травм и слабого здоровья, живой лайтбар. Нужен MelonLoader.


Полное описание
---------------

The Long Dark знает только обычные геймпады: ни натяжения триггеров, ни тонкой
вибрации. Мод каждый кадр читает состояние игры и управляет DualSense напрямую
по HID, поэтому эффекты зависят от того, что реально происходит в мире.

ОРУЖИЕ
- Винтовка, револьвер, ракетница: лёгкое ровное сопротивление на R2 при
  прицеливании. Курок ощущается, но быстрые повторные выстрелы не блокируются.
- Натяжение на L2 при прицеливании.
- Отдача при каждом выстреле, у винтовки сильнее.
- Щелчки перезарядки и осечки.

ЛУК
- Ровное натяжение R2 по всему ходу.
- Сильный толчок в момент выхода стрелы.

ОГОНЬ И СВЕТ
- Спичка: короткий «чирк» и мягкое неровное пламя.
- Факел: более тёплое мерцание.
- Фальшфеер: самый агрессивный из трёх, сильнее и хаотичнее, с жёстким толчком
  при поджиге.
- Керосиновая лампа и фонарь: щелчок при включении и выключении, у лампы лёгкий фон.

МИР И ТЕЛО
- Ветер: низкочастотный рокот по реальной силе ветра, плавно появляется и гаснет
  примерно за секунду. Полностью уходит, когда игра считает тебя укрытым.
- Метель: неровные порывы, которые нарастают и стихают, а не ровный гул.
- Холод: частая неровная дрожь, усиливается и учащается с уровнем замерзания.
- Бег: шаги с чередованием моторов, случайной силой и тактом.
- Хищники рядом (волк, медведь, пума): «крадущийся» пульс, чаще и сильнее при
  приближении, прекращается когда зверь мёртв или ушёл.
- Травмы: сильный удар при боли, пошатывании от слабого здоровья и переломе ребра.
- Слабое здоровье: двойной удар сердца, который учащается и усиливается по мере
  падения здоровья.

ЛАЙТБАР
- Обычно спокойный синий, на холоде ледяной и «дышащий», при любом открытом огне
  тёплый и мерцающий, при смерти красный пульс в такт сердцу.

ТЕХНИЧЕСКОЕ
- Эффекты триггеров и вибрация отправляются только при изменении, поэтому эффект
  не перезапускается и моторы не щёлкают.
- Кривая силы воспринимаемая, а не линейная, с лёгкой случайностью: вибрация не
  выглядит механической.
- Тестовая клавиша F8 выдаёт лук, винтовку, револьвер, ракетницу, стрелы и патроны.

ТРЕБОВАНИЯ
- MelonLoader 0.7.3+ (IL2CPP), .NET 6 runtime.
- ВАЖНО: The Long Dark подхватывает MelonLoader только через прокси winhttp.dll.
  Если его нет, сделай копию version.dll с именем winhttp.dll в папке игры.
- DualSense по USB (проверено). Вывод по Bluetooth реализован, но не тестировался.
- Если геймпад не виден, отключи Steam Input для этой игры.

Примечания
- Файлы игры не меняются. Удалить Mods\DualSenseTLD.dll, чтобы убрать мод.
- Мод ничего не отправляет наружу, только читает состояние игры локально.
