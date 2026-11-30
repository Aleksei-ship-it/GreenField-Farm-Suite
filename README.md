# GreenField Farm Suite

Три небольших мода для **Stardew Valley 1.6.x + SMAPI 4.5.2** — финансовый дашборд фермы, спокойный утренний брифинг и уютный дневник с открыткой — плюс отдельный офлайн-мод **Fishing Almanac** для **Terraria 1.4.5 + tModLoader**. Только одиночная игра — без сети, без вмешательства в игровую логику и без обхода античита.

Моды бесплатны и открыты. Добровольная поддержка: [Boosty](https://boosty.to/jopababki03).

---

## Ledger — Farm Finance Dashboard

Красивый in-game учёт фермы по клавише `L`. Не «ещё один счётчик денег», а настоящий финансовый дашборд:

- чистая прибыль, а не просто баланс: доходы от продаж минус траты;
- KPI: последние 14 дней, лучший день, среднее в день, кошелёк;
- серия прибыльных дней и темп на 28 дней;
- цели дня и сезона с прогресс-барами;
- тепловая карта последних 28 дней;
- разбивка отправленного по почте **по стоимости** товаров, а не по штукам;
- история хранится в SMAPI save-data и не теряется при обновлении мода;
- консольная команда `ledger.report [days]` для сводки без открытия интерфейса;
- английская и русская локализация из коробки.

Промо-обложка мода (не игровой скриншот):

![Ledger — промо-обложка](docs/publishing/assets/ledger-banner.png)

**Скачать:** [ZIP из Release v1.0.0](https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/download/v1.0.0/Ledger-Farm-Finance-Dashboard-1.0.0-ready.zip) · [Nexus Mods](https://www.nexusmods.com/stardewvalley/mods/56170) · CurseForge #1838951 (ожидает модерации)

---

## Farm Assistant — Morning Briefing

Read-only помощник фермы, который ничего не меняет в игре — только пишет короткие подсказки в лог SMAPI:

- утренний брифинг при загрузке дня: дата, погода на завтра, кошелёк, энергия;
- напоминание полить посевы, если завтра не дождь и не зима;
- предупреждение о низкой энергии вечером — один раз за день;
- команда `farm.status` в консоли SMAPI, чтобы вызвать брифинг в любой момент;
- всё отключается в `config.json`, есть английская и русская локализация.

Промо-обложка мода (не игровой скриншот):

![Farm Assistant — промо-обложка](docs/publishing/assets/farm-assistant-banner.png)

**Скачать:** [ZIP из Release v1.0.0](https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/download/v1.0.0/Farm-Assistant-Morning-Briefing-1.0.0-ready.zip) · [Nexus Mods](https://www.nexusmods.com/stardewvalley/mods/56173) · CurseForge #1838962 (ожидает модерации)

Оба мода сразу: [GreenField-Farm-Suite-1.0.0-ready.zip](https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/download/v1.0.0/GreenField-Farm-Suite-1.0.0-ready.zip) (в архиве Ledger и Farm Assistant).

---

## Diary — Your Farm, Day by Day

Третий мод — не дашборд и не планировщик, а «эмоциональная память фермы». Каждый завершённый день превращается в короткую историю: погода, прибыль, ящик, энергия и последние дни сезона.

- дневник открывается по `K`, открытка по `P`;
- `←` / `→` листают записи, `Home` ведёт к последней, `Esc` закрывает;
- алгоритм настроения: светлый / хороший / тихий / нелёгкий день;
- `diary.report [дней]` и `diary.postcard [дней назад]` печатают те же тексты в консоли SMAPI;
- история сохраняется через SMAPI save-data и переживает рестарт;
- английская и русская локализация из коробки, категории хранятся стабильными ключами;
- интерфейс рисуется через `SpriteBatch`, без внешних текстур.

Промо-обложка мода (не игровой скриншот):

![Diary — промо-обложка](docs/publishing/assets/diary-banner.png)

**Скачать:** [ZIP из Release v1.0.0](https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/download/v1.0.0/Diary-Your-Farm-Day-by-Day-1.0.0-ready.zip) · [Nexus Mods](https://www.nexusmods.com/stardewvalley/mods/56218) · CurseForge #1841334 ожидает модерации. ZIP и SHA-256 не менялись после публикации на Nexus; `UpdateKeys` будут добавлены только после live-страницы CurseForge.

---

## Fishing Almanac — Альманах рыбалки

Отдельный уютный read-only альманах для **tModLoader v2026.09.3.1 (ветка Terraria 1.4.5)**; в игре проверен на GOG **Terraria 1.4.6.1**. Исходник, ZIP и скриншоты — на GitHub, анонс — на Boosty; страница Nexus создана черновиком, публикация приостановлена из-за Cloudflare-челленджа:

- `J` открывает книгу условий: погода, луна, время, место, наживка, сила рыбалки;
- `G` показывает прогноз «окна клёва» на ближайшие часы;
- `P` собирает открытку для скриншота, `Esc` закрывает интерфейс;
- `/almanac [1-20]` печатает последние уловы в чат;
- журнал хранится через `TagCompound` в save-data игрока, до 60 записей;
- только read-хуки `ModifyFishingAttempt` и `CatchFish`: ни один `ref`-параметр не меняется;
- без сети, Harmony, античит-обхода и авто-пойма; полные RU/EN.

Игровые скриншоты (не промо-обложки):

![Альманах рыбалки — книга условий](docs/screenshots/fishing-almanac/01-book-of-conditions.png)

![Альманах рыбалки — прогноз клёва](docs/screenshots/fishing-almanac/02-bite-window.png)

![Альманах рыбалки — открытка](docs/screenshots/fishing-almanac/03-postcard.png)

**Архив:** [`releases/Fishing-Almanac-1.0.0-ready.zip`](https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/download/v1.0.0/Fishing-Almanac-1.0.0-ready.zip), SHA-256 `FCD2A4E9F6FA950A61D0FACA2AD1431DD52A403F7C90295AC271A1F7CE55C22F`. Проверено в реальном клиенте GOG Terraria 1.4.6.1: мод загружается, `J`/`G`/`P` открывают книгу, прогноз и открытку, `Esc` закрывает интерфейс; улов через QA-хук `CatchFish` записывается и сохраняется в `.tplr` после перезапуска, обработчик `/almanac 5` возвращает отчёт (ввод команды в чат в авто-прогоне не подтверждён). Официального tModLoader под 1.4.6 ещё нет; QA-патч загрузчика не распространяется. Если клавиши не назначены, задайте `J`/`G`/`P` в Settings → Control Panel.

Площадки: [GitHub](https://github.com/Aleksei-ship-it/GreenField-Farm-Suite) · [Nexus — черновик #305](https://www.nexusmods.com/games/terraria/mods/305) · [Boosty — анонс](https://boosty.to/jopababki03).

---

## Установка

**Stardew Valley:** установить [SMAPI 4.5.2+](https://smapi.io/) и Stardew Valley 1.6.14+, распаковать папку `stardew-ledger`, `stardew-farm-assistant` и/или `stardew-diary` в `Stardew Valley/Mods/`, запустить игру через SMAPI. `L` открывает Ledger, `K` — Diary, `farm.status` показывает брифинг.

**Terraria:** установить tModLoader v2026.09.3.1+, положить `FishingAlmanac.tmod` в `Documents/My Games/Terraria/tModLoader/Mods/`, включить мод в менеджере и перезагрузить моды. При необходимости назначьте `J`/`G`/`P` в Settings → Control Panel — новые привязки не добавляются в уже сохранённый профиль автоматически. В одиночном мире работают `J`, `G`, `P` и `/almanac 5`.

## Границы

Только одиночная игра. Моды читают состояние игры и ничего не меняют: не трогают деньги, инвентарь, сохранения и серверную логику. Никаких сетевых вызовов и Harmony-патчей — это проверяется в `tools/verify.py`. Обход античита, онлайн и взлом DRM не поддерживаются.

## Ссылки

- [GitHub Release v1.0.0](https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/tag/v1.0.0)
- [Nexus: Ledger](https://www.nexusmods.com/stardewvalley/mods/56170) · [Nexus: Farm Assistant](https://www.nexusmods.com/stardewvalley/mods/56173)
- Diary: [GitHub Release](https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/download/v1.0.0/Diary-Your-Farm-Day-by-Day-1.0.0-ready.zip) · [локальный ZIP](releases/Diary-Your-Farm-Day-by-Day-1.0.0-ready.zip) · [инструкция](releases/stage-diary/INSTALL.txt) · [Nexus Mods](https://www.nexusmods.com/stardewvalley/mods/56218) · CurseForge #1841334 ожидает модерации
- [Boosty — добровольная поддержка](https://boosty.to/jopababki03)
- Fishing Almanac: [локальный ZIP](releases/Fishing-Almanac-1.0.0-ready.zip) · [руководство](mods/FishingAlmanac/README.md) · [материалы публикации](docs/publishing/FISHING-ALMANAC.md)
- Полные описания: [`mods/stardew-ledger/README.md`](mods/stardew-ledger/README.md), [`mods/stardew-farm-assistant/README.md`](mods/stardew-farm-assistant/README.md), [`mods/stardew-diary/README.md`](mods/stardew-diary/README.md), [`mods/FishingAlmanac/README.md`](mods/FishingAlmanac/README.md)
- RU/EN тексты для страниц площадок и Boosty: [`docs/publishing/`](docs/publishing/)

## Разработчикам

```powershell
cd mods\stardew-ledger
python tools/verify.py
dotnet run --project tests/tests.csproj

cd ..\stardew-farm-assistant
python tools/verify.py

cd ..\stardew-diary
python tools/verify.py
$env:DOTNET_ROLL_FORWARD = 'Major'
dotnet run --project tests/tests.csproj

cd ..\FishingAlmanac
$env:TML_DIR = 'C:\Users\user1\AppData\Local\Temp\opencode\tml\tml'
dotnet build FishingAlmanac.csproj -c Release -v minimal
dotnet run --project tests/tests.csproj -c Release
python tools/verify.py
```
