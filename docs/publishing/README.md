# Publishing kit — GreenField Farm Suite

Готовые материалы для публикации трёх модов Stardew Valley и одного офлайн-мода Terraria. Diary и Fishing Almanac опубликованы на Nexus Mods; страница CurseForge Diary ожидает одобрения модератором. Fishing Almanac также выложен на GitHub и Boosty.

## Файлы

- `NEXUS-LEDGER.md` — RU + EN описание для страницы Ledger на Nexus Mods.
- `NEXUS-FARM-ASSISTANT.md` — RU + EN описание для страницы Farm Assistant на Nexus Mods.
- `NEXUS-DIARY.md` — RU + EN описание опубликованной страницы Diary на Nexus Mods.
- `CURSEFORGE.md` — тексты и примечания для CurseForge.
- `CURSEFORGE-DIARY.md` — проект Diary #1841334 на CurseForge, ожидает модерации.
- `FISHING-ALMANAC.md` — RU + EN описание, статус и чек-лист публикации мода Terraria.
- `BOOSTY-PAGE.md` — описание страницы, уровни поддержки, шаблоны постов.
- `SCREENSHOTS-PLAN.md` — что именно снимать и где использовать.
- `ANNOUNCEMENT.md` — готовые тексты анонса для Telegram и VK.
- `assets/` — промо-обложки (не скриншоты!) для превью страниц:
  - `assets/ledger-banner.png` — обложка Ledger;
  - `assets/farm-assistant-banner.png` — обложка Farm Assistant;
  - `assets/diary-banner.png` — обложка Diary;
  - `assets/diary-banner.html` и `make-diary-banner.py` — исходник и генератор обложки Diary;
  - `assets/screenshots/` — папка для новых кадров; прежние захваты удалены, потому что содержали личную переписку;
  - `assets/cf/` — изображения ≤849 px для описаний CurseForge (прежние файлы с перепиской удалены);
  - `assets/nexus/` — заголовки 1300×372 для страниц Nexus.

## Архивы

| Мод | Архив для загрузки |
|---|---|
| Ledger | `releases/Ledger-Farm-Finance-Dashboard-1.0.0-ready.zip` |
| Farm Assistant | `releases/Farm-Assistant-Morning-Briefing-1.0.0-ready.zip` |
| Diary | `releases/Diary-Your-Farm-Day-by-Day-1.0.0-ready.zip` |
| Fishing Almanac (Terraria) | `releases/Fishing-Almanac-1.0.0-ready.zip` |
| Ledger + Farm Assistant | `releases/GreenField-Farm-Suite-1.0.0-ready.zip` |

Внутри архивов — папка мода, готовую к копированию в `Stardew Valley/Mods/`.

Архивы Ledger, Farm Assistant и Suite загружены в GitHub Release v1.0.0:  
https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/tag/v1.0.0

Архив Diary загружен в GitHub Release v1.0.0:  
https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/download/v1.0.0/Diary-Your-Farm-Day-by-Day-1.0.0-ready.zip  
Nexus Mods: https://www.nexusmods.com/stardewvalley/mods/56218 (опубликован, 1 файл, 1 изображение).  
CurseForge: проект #1841334, архив загружен, ожидает модерации.

Архив Fishing Almanac: `releases/Fishing-Almanac-1.0.0-ready.zip`, SHA-256 `FCD2A4E9F6FA950A61D0FACA2AD1431DD52A403F7C90295AC271A1F7CE55C22F`. Внутри — `FishingAlmanac.tmod`, RU/EN README, LICENSE и manifest. Проверено в клиенте GOG Terraria 1.4.6.1 с локальным QA-загрузчиком: интерфейс `J`/`G`/`P`, `Esc`, запись улова через QA-хук `CatchFish` и сохранение после перезапуска; `/almanac 5` проверен прямым вызовом обработчика. Официального tModLoader под 1.4.6 нет, patched-загрузчик не публикуется. Опубликовано: GitHub Release v1.0.0, Nexus https://www.nexusmods.com/terraria/mods/305 (ZIP + 3 игровых скриншота), Boosty https://boosty.to/jopababki03/posts/a6d45da5-f72b-4a2c-bef6-71c8fc9e1210.

## Статус публикации

- [x] GitHub: репозиторий, Release v1.0.0 с архивами, `FUNDING.yml` и кнопка Sponsor → Boosty.
- [x] Boosty: страница https://boosty.to/jopababki03 и три уровня подписки (150/500/1500 ₽) + разовые донаты.
- [x] CurseForge: проекты #1838951 (Ledger) и #1838962 (Farm Assistant), файлы загружены, ожидают модерации.
- [x] Nexus: обе страницы опубликованы — Ledger https://www.nexusmods.com/stardewvalley/mods/56170 (ZIP, 1 обложка), Farm Assistant https://www.nexusmods.com/stardewvalley/mods/56173 (ZIP, 1 обложка). Donation Points 100% у обоих, AI-раскрытие указано.
- [x] Diary: Nexus https://www.nexusmods.com/stardewvalley/mods/56218 опубликован (ZIP 1.0.0, обложка, описание EN + RU, теги, AI-раскрытие). CurseForge #1841334 загружен с описанием EN + RU и ожидает модерации; `UpdateKeys` будут добавлены после live-страницы CurseForge.
- [x] Fishing Almanac: сборка tModLoader, 182 теста и quality gate (213 проверок) пройдены; ZIP, исходник и 3 игровых скриншота выложены на GitHub, страница Nexus https://www.nexusmods.com/terraria/mods/305 опубликована (ZIP 1.0.0, 3 изображения, EN/RU, AI-раскрытие), анонс на Boosty https://boosty.to/jopababki03/posts/a6d45da5-f72b-4a2c-bef6-71c8fc9e1210. in-game smoke test выполнен на GOG Terraria 1.4.6.1 с локальным QA-загрузчиком, который не распространяется.
- [x] Старые кадры с личной перепиской удалены с GitHub и Nexus; новые игровые скриншоты — только после ручной проверки.
- [ ] Анонс в Telegram/VK с промо-обложками.
- [ ] Верификация Boosty и способ вывода платежей (требует действий автора).
- [ ] CurseForge: дождаться одобрения проектов и проверить синхронизацию файлов.

## Важно

Указывать возрастное ограничение 18+ на Nexus нужно только для программы Donation Points, сам мод для всех возрастов.
