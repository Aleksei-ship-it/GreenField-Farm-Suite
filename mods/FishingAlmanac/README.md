# Fishing Almanac / Альманах рыбалки

A cozy, read-only fishing journal built for **tModLoader v2026.09.3.1 (Terraria 1.4.5 branch)** and QA-tested in-game on a GOG **Terraria 1.4.6.1** client. Official tModLoader support for the 1.4.6 branch is still pending; the QA loader patch is not distributed.
Тихий журнал рыбалки, собранный для **tModLoader v2026.09.3.1 (ветка Terraria 1.4.5)** и проверенный в игре на GOG-клиенте **Terraria 1.4.6.1**. Официальная поддержка ветки 1.4.6 в tModLoader ещё готовится; QA-патч загрузчика не распространяется.

Free and open source. Optional support: [Boosty](https://boosty.to/jopababki03).
Мод бесплатен и открыт. Добровольная поддержка: [Boosty](https://boosty.to/jopababki03).

---

## English

### What it does

Fishing Almanac is a small book for quiet fishing sessions. It remembers the mood of the moment: weather, moon phase, time of day, place, bait and fishing power at the moment of a catch. It does **not** play the game for you and does **not** make fishing easier.

- `J` — open the book of current conditions.
- `G` — open the bite-window forecast.
- `P` — open a postcard for a screenshot.
- `Esc` — close the book or postcard (can be disabled in config).
- `/almanac [1-20]` — print the latest catches into chat without opening the UI.

The journal stores up to 8–60 catches (24 by default) in the player's own tModLoader save data using `TagCompound`. Old entries never touch Terraria's world, inventory, money or quests.

### Guarantees

- Single player / client-side only (`side = Client`).
- Offline by design: no network calls, no telemetry, no accounts.
- No Harmony patches, no anti-cheat bypass, no auto-catch.
- No changes to catch rates, loot tables, weather, time, fishing power, inventory or money.
- Only read hooks: `ModifyFishingAttempt` observes conditions, `CatchFish` records the result without writing to any `ref` value.
- Full EN/RU interface, config labels, keybind names and description.

### Install

1. Install tModLoader v2026.09.3.1 or newer (official 1.4.6 support is not released yet).
2. Copy `FishingAlmanac.tmod` into `Documents/My Games/Terraria/tModLoader/Mods/`.
3. Start tModLoader, enable **Fishing Almanac** in the Mod Manager, and reload mods.
4. If `J`, `G` and `P` do nothing, assign them in **Settings → Control Panel → Fishing Almanac**: mod keybinds are not added to an existing input profile automatically.
5. Load a single-player world. Press `J`, `G` or `P`.

To rebuild from source, set `TML_DIR` to the folder containing `tModLoader.dll` and `tMLMod.targets`, then run:

```powershell
$env:TML_DIR='C:\Program Files (x86)\Steam\steamapps\common\tModLoader'
dotnet build FishingAlmanac.csproj -c Release -v minimal
python tools/verify.py
```

The build uses tModLoader's official `tMLMod.targets`. Steam/Terraria does not need to be running for the build.

### Config

Open **Mod Config → Fishing Almanac** in tModLoader:

- `MaxEntries` (8–60, default 24) — how many catches the journal keeps.
- `TextScale` (0.85–1.15, default 1.0) — purely visual text size.
- `CloseWithEscape` (default true) — allow `Esc` to close the UI.

### Quality checks

- `dotnet build FishingAlmanac.csproj -c Release -v minimal` — 0 warnings, 0 errors.
- `dotnet run --project tests/tests.csproj -c Release` — dependency-free pure logic tests.
- `python tools/verify.py` — checks bilingual texts, banned APIs, read-only hooks, packaged localization and tests.

---

## Русский

### Что делает

«Альманах рыбалки» — небольшая книга для неспешной рыбалки. Он запоминает настроение момента: погоду, фазу луны, время суток, место, наживку и силу рыбалки в момент улова. Он **не** ловит рыбу за вас и **не** облегчает игру.

- `J` — открыть книгу текущих условий.
- `G` — открыть прогноз «окна клёва».
- `P` — открыть открытку для скриншота.
- `Esc` — закрыть книгу или открытку (можно отключить в настройках).
- `/almanac [1-20]` — вывести последние уловы в чат, не открывая интерфейс.

Журнал хранит от 8 до 60 уловов (по умолчанию 24) в собственных save-data игрока через `TagCompound`. Старые записи не затрагивают мир, инвентарь, деньги и задания Terraria.

### Гарантии

- Только одиночная игра / клиентская сторона (`side = Client`).
- Офлайн по дизайну: никаких сетевых запросов, телеметрии и аккаунтов.
- Никаких Harmony-патчей, обхода античита и авто-пойма.
- Никаких изменений шансов, лута, погоды, времени, силы рыбалки, инвентаря и денег.
- Только чтение: `ModifyFishingAttempt` смотрит условия, `CatchFish` записывает результат, не меняя ни один `ref`-параметр.
- Полностью EN/RU: интерфейс, настройки, названия клавиш и описание.

### Установка

1. Установите tModLoader v2026.09.3.1 или новее (официальной поддержки 1.4.6 пока нет).
2. Положите `FishingAlmanac.tmod` в `Documents/My Games/Terraria/tModLoader/Mods/`.
3. Запустите tModLoader, включите **Fishing Almanac** в менеджере модов и перезагрузите моды.
4. Если `J`, `G` и `P` не реагируют, назначьте их в **Настройки → Управление → Fishing Almanac**: новые клавиши мода не добавляются в уже сохранённый профиль управления автоматически.
5. Загрузите одиночный мир. Нажмите `J`, `G` или `P`.

Для сборки из исходников задайте `TML_DIR` — папку с `tModLoader.dll` и `tMLMod.targets` — и выполните:

```powershell
$env:TML_DIR='C:\Program Files (x86)\Steam\steamapps\common\tModLoader'
dotnet build FishingAlmanac.csproj -c Release -v minimal
python tools/verify.py
```

Сборка использует официальный `tMLMod.targets` tModLoader. Запущенные Steam/Terraria для сборки не нужны.

### Настройки

Откройте **Mod Config → Fishing Almanac** в tModLoader:

- `MaxEntries` (8–60, по умолчанию 24) — сколько уловов хранит журнал.
- `TextScale` (0.85–1.15, по умолчанию 1.0) — только визуальный размер текста.
- `CloseWithEscape` (по умолчанию включено) — закрывать интерфейс клавишей `Esc`.

### Проверки качества

- `dotnet build FishingAlmanac.csproj -c Release -v minimal` — 0 предупреждений, 0 ошибок.
- `dotnet run --project tests/tests.csproj -c Release` — тесты чистой логики без зависимостей.
- `python tools/verify.py` — проверка двуязычных текстов, запрещённых API, read-only-хуков, упакованной локализации и тестов.

