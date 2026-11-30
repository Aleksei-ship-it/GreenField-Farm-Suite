# Fishing Almanac — publishing kit / комплект публикации

Status / статус: **built, packaged and smoke-tested in a real client (GOG Terraria 1.4.6.1 with a local QA tModLoader patch)**. Source, ZIP and screenshots are on GitHub; the Boosty announcement is published. The Nexus page is a draft (`https://www.nexusmods.com/games/terraria/mods/305`) — publishing is paused because Nexus returned a Cloudflare 403 challenge, which is not being bypassed. Official tModLoader support for 1.4.6 is still pending; the patched loader was never distributed.

Статус: **собран, упакован и проверен в реальном клиенте (GOG Terraria 1.4.6.1 с локальным QA-патчем tModLoader)**. Исходник, ZIP и скриншоты выложены на GitHub, анонс — на Boosty. Страница Nexus создана как черновик (`https://www.nexusmods.com/games/terraria/mods/305`); публикация приостановлена из-за Cloudflare 403, который не обходится. Официальной поддержки 1.4.6 в tModLoader пока нет; пропатченный загрузчик не распространялся.

## Artifact / артефакт

- `releases/Fishing-Almanac-1.0.0-ready.zip`
- SHA-256: `FCD2A4E9F6FA950A61D0FACA2AD1431DD52A403F7C90295AC271A1F7CE55C22F`
- Inside / внутри: `FishingAlmanac.tmod`, `README.md`, `LICENSE`, `manifest.json`
- Build / сборка: tModLoader v2026.09.3.1 (Terraria 1.4.5 branch); in-game QA on GOG Terraria 1.4.6.1
- Side: `Client`; single player only / только одиночная игра
- Price: free and open source / бесплатно и открыто
- GitHub: https://github.com/Aleksei-ship-it/GreenField-Farm-Suite
- Nexus draft / черновик: https://www.nexusmods.com/games/terraria/mods/305
- Support / поддержка: https://boosty.to/jopababki03

## In-game screenshots / игровые скриншоты

![Fishing Almanac — книга условий](assets/fishing-almanac/01-book-of-conditions.png)

![Fishing Almanac — прогноз окна клёва](assets/fishing-almanac/02-bite-window.png)

![Fishing Almanac — открытка](assets/fishing-almanac/03-postcard.png)

## English page copy

### Short description

A quiet, read-only fishing journal for Terraria. `J` opens the book of conditions, `G` shows the bite-window forecast, `P` makes a postcard for a screenshot. Every catch is remembered with weather, moon, time and place. Single player, no network, no cheats.

### Full description

Fishing Almanac is a cozy notebook for slow fishing sessions in **Terraria with tModLoader**. It records the atmosphere of a catch — weather, moon phase, time of day, place, bait and fishing power — and keeps a short journal in the player's own save data.

**Controls**
- `J` — book of current conditions.
- `G` — bite-window forecast for the next hours.
- `P` — postcard for a screenshot.
- `Esc` — close the UI (configurable).
- `/almanac [1-20]` — print recent catches in chat.

**What it never does**
- changes catches, loot, weather, time, fishing power, inventory or money;
- uses Harmony, network requests, telemetry or anti-cheat bypasses;
- auto-catches fish or plays the game for you.

The mod uses only tModLoader's read hooks: `ModifyFishingAttempt` observes the attempt, `CatchFish` records a note without writing to any `ref` parameter. Notes are stored with `TagCompound`. Interface, config, keybind names and page copy are available in English and Russian.

Free and open source. Optional support: https://boosty.to/jopababki03

**AI disclosure:** AI assisted the code, pure-logic tests, translations and page copy. The author reviewed every file and ran the build, tests and verification suite. No generative imagery is included.

### Suggested tags

Quality of Life, UI, Fishing, Singleplayer, Client-side, Russian Language

## Русский текст страницы

### Короткое описание

Тихий журнал рыбалки для Terraria, который ничего не меняет в игре. `J` — книга условий, `G` — окно клёва, `P` — открытка для скриншота. Каждый улов запоминается с погодой, луной, временем и местом. Только одиночная игра, без сети и читов.

### Полное описание

«Альманах рыбалки» — уютная тетрадь для неспешной рыбалки в **Terraria с tModLoader**. Он запоминает настроение улова: погоду, фазу луны, время суток, место, наживку и силу рыбалки — и ведёт короткий журнал в собственных save-data игрока.

**Управление**
- `J` — книга текущих условий.
- `G` — прогноз окна клёва на ближайшие часы.
- `P` — открытка для скриншота.
- `Esc` — закрыть интерфейс (настраивается).
- `/almanac [1-20]` — вывести последние уловы в чат.

**Чего мод никогда не делает**
- не меняет уловы, лут, погоду, время, силу рыбалки, инвентарь и деньги;
- не использует Harmony, сетевые запросы, телеметрию и обход античита;
- не ловит рыбу автоматически и не играет за вас.

Мод использует только read-хуки tModLoader: `ModifyFishingAttempt` только считывает условия, `CatchFish` записывает заметку, не изменяя ни один `ref`-параметр. Заметки хранятся через `TagCompound`. Интерфейс, настройки, названия клавиш и текст страницы доступны на английском и русском.

Бесплатно и открыто. Добровольная поддержка: https://boosty.to/jopababki03

**Раскрытие ИИ:** ИИ помогал с кодом, тестами чистой логики, переводами и текстом страницы. Автор проверил все файлы и прогнал сборку, тесты и проверку качества. Генеративные изображения не используются.

### Рекомендуемые теги

Quality of Life, UI, Fishing, Singleplayer, Client-side, Russian Language

## QA performed / проведённые проверки

- `dotnet build FishingAlmanac.csproj -c Release -v minimal` — 0 предупреждений, 0 ошибок.
- `dotnet run --project tests/tests.csproj -c Release` — 182 теста чистой логики, все пройдены.
- `python tools/verify.py` — 213 проверок, 0 проблем.
- Реальная загрузка в tModLoader v2026.9.3.1 на headless-сервере: временная сборка с `side = Both` включилась, `Load()` выполнился (`Fishing Almanac loaded. J - conditions, G - bite window, P - postcard.`), добавление, настройка и финализация контента прошли без ошибок мода. Итоговый артефакт остаётся `side = Client`.
- В ходе проверки найдены и исправлены два ошибконосных момента: имя сборки и корневой namespace не совпадали с именем папки мода (мод не загружался), а в `.tmod` попадали тестовые `bin/obj`. Добавлены проверки-регрессии в `tools/verify.py`.
- **In-game smoke test в клиенте GOG Terraria 1.4.6.1:** мод выбран и загружен (`Selected FishingAlmanac 1.0`, `Sandboxing: FishingAlmanac`, `Fishing Almanac loaded...`), мир загружен без exception мода. `J` открыл книгу условий, `G` — вкладку прогноза, `P` — открытку; `Esc` закрыл интерфейс (дальше открывается стандартный инвентарь — поведение самого tModLoader). Проверка велась через OCR и QA-лог временной сборки с инструментацией; релизная сборка без логирования.
- **Логика улова и сохранения:** через QA-хук вызван `CatchFish`, запись появилась в журнале (`entries=1 name=Bass`). После `WorldGen.SaveAndQuit()` в сжатом `Players/QAAlmanac.tplr` обнаружены `entries` и `Bass`; после перезапуска `LoadData entries=1 first=Bass`. `/almanac 5` через QA-вызов вернул отчёт с записями. Сторонних exception в логе нет.
- **`input profiles.json`:** при ручной установке мода новые keybind не попадают в уже сохранённый профиль, поэтому `J`/`G`/`P` нужно назначить в Settings → Control Panel. В локальном профиле клиента они назначены (`J`/`G`/`P`); это настройка клиента, не часть ZIP. Исходный профиль сохранён как `Documents/My Games/Terraria/tModLoader/input profiles.json.qa.bak` — при желании можно откатиться, тогда клавиши придётся назначить вручную.
- Официального tModLoader под 1.4.6 нет. Для QA локально менялся GOG-hash в `tModLoader.dll`; этот загрузчик не входит в архив и не публикуется.

Непроверено: ручная ловля живой рыбы в игре (вместо QA-вызова `CatchFish`) и клики по ссылкам внутри книги. Всё остальное проверено в реальном клиенте.

## Before publishing / перед публикацией

- [x] Загрузить мир в одиночной игре на реальном клиенте (GOG Terraria 1.4.6.1 + локальный QA-загрузчик).
- [x] Проверить `J`, `G`, `P`, `Esc`, `/almanac 5`, сохранение и загрузку журнала после перезахода.
- [ ] Сделать скриншоты вручную без личных данных и переписок.
- [ ] Загрузить ZIP на выбранную площадку и только после live-страницы добавить реальный `UpdateKey`.
- [x] Обновить `docs/publishing/README.md` и `releases/SHA256.txt` после пересборки архива.
