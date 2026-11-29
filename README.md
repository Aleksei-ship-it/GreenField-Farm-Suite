# GreenField Farm Suite

Два небольших мода для **Stardew Valley 1.6.x + SMAPI 4.5.2**: финансовый дашборд фермы и спокойный утренний брифинг. Только одиночная игра — без сети, без вмешательства в игровую логику и без обхода античита.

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

![Ledger — финансовый дашборд в игре](docs/publishing/assets/screenshots/in-game-ledger-a.png)

![Ledger — график прибыли и цели](docs/publishing/assets/screenshots/in-game-ledger-b.png)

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

Оба мода сразу: [GreenField-Farm-Suite-1.0.0-ready.zip](https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/download/v1.0.0/GreenField-Farm-Suite-1.0.0-ready.zip).

---

## Установка

1. Установить [SMAPI 4.5.2+](https://smapi.io/) и Stardew Valley 1.6.14+.
2. Распаковать папку `stardew-ledger` и/или `stardew-farm-assistant` в `Stardew Valley/Mods/`.
3. Запустить игру через SMAPI. `L` открывает Ledger, `farm.status` показывает брифинг.

## Границы

Только одиночная игра. Моды читают состояние игры и ничего не меняют: не трогают деньги, инвентарь, сохранения и серверную логику. Никаких сетевых вызовов и Harmony-патчей — это проверяется в `tools/verify.py`. Обход античита, онлайн и взлом DRM не поддерживаются.

## Ссылки

- [GitHub Release v1.0.0](https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/tag/v1.0.0)
- [Nexus: Ledger](https://www.nexusmods.com/stardewvalley/mods/56170) · [Nexus: Farm Assistant](https://www.nexusmods.com/stardewvalley/mods/56173)
- [Boosty — добровольная поддержка](https://boosty.to/jopababki03)
- Полные описания: [`mods/stardew-ledger/README.md`](mods/stardew-ledger/README.md), [`mods/stardew-farm-assistant/README.md`](mods/stardew-farm-assistant/README.md)
- RU/EN тексты для страниц площадок и Boosty: [`docs/publishing/`](docs/publishing/)

## Документация

- [`docs/LEGAL-RF.md`](docs/LEGAL-RF.md) — ст. 272/273 УК РФ, границы легальных модов;
- [`docs/MONETIZATION.md`](docs/MONETIZATION.md) — Boosty, НПД, площадки;
- [`docs/SELF-EMPLOYED-CHECKLIST.md`](docs/SELF-EMPLOYED-CHECKLIST.md) — НПД по шагам;
- [`docs/GAME-COMPARISON.md`](docs/GAME-COMPARISON.md), [`docs/TARGET-GAMES.md`](docs/TARGET-GAMES.md) — выбор игр.

## Разработчикам

```powershell
cd mods\stardew-ledger
python tools/verify.py
dotnet run --project tests/tests.csproj

cd ..\stardew-farm-assistant
python tools/verify.py
```
