# offline-mods

Каркас репозитория для **модов и trainers одиночных игр** + вся обвязка под легальную монетизацию в РФ.

> GitHub — это витрина, а не касса. Касса — Boosty: https://boosty.to/jopababki03. Modrinth/CurseForge дают охват, заказы как самозанятый — дополнительный доход.

**Репозиторий:** https://github.com/Aleksei-ship-it/GreenField-Farm-Suite  
**Готовый Release v1.0.0:** https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/tag/v1.0.0

## Границы проекта (жёсткие)

**Можно:**
- одиночный режим игр без античита;
- trainers: чтение/запись памяти **своего** процесса;
- моды через официальные загрузчики и API (Forge, Fabric, BepInEx, SKSE, SMAPI, tModLoader);
- публикация на GitHub, Modrinth, CurseForge, Nexus Mods;
- донаты через Boosty, заказы через российские фриланс-биржи, НПД 4%/6%.

**Нельзя:**
- обход античита — это «нейтрализация средств защиты компьютерной информации», ст. 273 УК РФ;
- онлайн, мультиплеер, соревновательные режимы;
- подмена данных, отправляемых на сервер игры;
- взлом DRM и лицензий.

В `templates/trainer-template` это enforced кодом: без флага `--offline-only` и при обнаружении процесса из стоп-листа запуск блокируется.

## Структура

```
offline-mods/
├─ README.md                          ← вы здесь
├─ .gitignore
├─ .github/FUNDING.yml                ← кнопка спонсорства → Boosty
├─ docs/
│  ├─ LEGAL-RF.md                     ← ст. 272/273, приговор 2022, границы
│  ├─ GAME-COMPARISON.md              ← Minecraft vs Stardew vs Terraria: сложность, выплаты, донаты
│  ├─ MONETIZATION.md                 ← рабочая схема дохода: Boosty + НПД + площадки
│  ├─ SELF-EMPLOYED-CHECKLIST.md      ← НПД по шагам
│  ├─ TARGET-GAMES.md                 ← игры-кандидаты с приоритетами
│  └─ publishing/                     ← RU/EN тексты страниц, Boosty, скриншоты
├─ mods/
│  ├─ stardew-ledger/                 ← SMAPI-мод: финансовый дашборд фермы
│  └─ stardew-farm-assistant/         ← SMAPI-мод: утренний брифинг и напоминания
├─ releases/
│  ├─ GreenField-Farm-Suite-1.0.0-ready.zip ← оба мода для теста
│  ├─ Ledger-Farm-Finance-Dashboard-1.0.0-ready.zip ← отдельный архив для Nexus/CurseForge
│  └─ Farm-Assistant-Morning-Briefing-1.0.0-ready.zip ← отдельный архив для Nexus/CurseForge
└─ templates/
   └─ trainer-template/               ← шаблон trainer-а с offline-only guard
```

## Статус

- [x] каркас репозитория и политика
- [x] юридический и налоговый меморандум
- [x] шаблон trainer-а с принудительной проверкой
- [x] выбрать первую игру — Stardew Valley (см. `docs/GAME-COMPARISON.md`)
- [x] написать первый мод — `mods/stardew-ledger` (цели, тепловая карта, прибыль по категориям)
- [x] написать второй мод — `mods/stardew-farm-assistant` (брифинг, напоминания, `farm.status`)
- [x] собрать готовый Release-архив (см. `releases/GreenField-Farm-Suite-1.0.0-ready.zip`)
- [x] протестировать оба мода в реальной игре: SMAPI 4.5.2 + Stardew Valley 1.6.15, загружаются 4 мода без ошибок (см. `releases/BUILD-INFO.txt`)
- [x] подготовить RU/EN тексты, Boosty-страницу и план скриншотов (`docs/publishing/`)
- [x] подготовить отдельные архивы для Nexus/CurseForge
- [x] указать Boosty в `FUNDING.yml`
- [x] загрузить репозиторий на GitHub: https://github.com/Aleksei-ship-it/GreenField-Farm-Suite
- [x] включить кнопку Sponsor → Boosty в настройках репозитория
- [x] опубликовать GitHub Release v1.0.0 с тремя архивами
- [x] подготовить промо-обложки и автоматические игровые захваты экрана
- [x] создать страницу Boosty и три уровня подписки: https://boosty.to/jopababki03
- [x] завести проекты на CurseForge: Ledger #1838951, Farm Assistant #1838962 (ожидают модерации)
- [x] опубликовать оба мода на Nexus Mods: [Ledger #56170](https://www.nexusmods.com/stardewvalley/mods/56170) и [Farm Assistant #56173](https://www.nexusmods.com/stardewvalley/mods/56173), у обоих Donation Points 100%
- [ ] проверить игровые скриншоты вручную и отобрать лучшие
- [ ] завершить верификацию Boosty и привязать способ получения платежей (нужно действие автора)
- [ ] дождаться модерации CurseForge и проверить, что файлы стали доступны

## Быстрый старт

```powershell
cd templates\trainer-template
python -m unittest discover -s tests -v
python -m trainer.cli list --offline-only
python -m trainer.cli attach --pid 1234 --offline-only
```

Моды:

```powershell
cd mods\stardew-ledger
python tools/verify.py
dotnet run --project tests/tests.csproj

cd ..\stardew-farm-assistant
python tools/verify.py
```

Дальше — по `mods/stardew-ledger/README.md`, `mods/stardew-farm-assistant/README.md` и `docs/TARGET-GAMES.md`.
