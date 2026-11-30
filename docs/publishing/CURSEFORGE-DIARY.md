# CurseForge — Diary project draft

**Status:** project #1841334 created, ZIP uploaded, awaiting moderator approval. Description and short description are bilingual (EN + RU). Do not add an `UpdateKeys` entry before the page is live.  
**Archive:** `releases/Diary-Your-Farm-Day-by-Day-1.0.0-ready.zip`

## Metadata

| Field | Value |
|---|---|
| Name | Diary — Your Farm, Day by Day |
| Class | Mods |
| Main category | UI |
| Game version | 1.6.15 |
| Release type | Release |
| License | MIT |
| Allow 3rd party distribution | Yes |
| Java / API | SMAPI 4.5.2+ |
| Language | English, Russian |

**Tags:** diary, journal, story, postcard, ui, smapi, singleplayer, russian, cozy

## Short description (EN)

Turn every farm day into a short, cozy story. Read your journal with `K`, switch to a clean postcard page with `P`, and keep the memory of your farm without changing the game.

## Full description (EN)

Diary is a read-only Stardew Valley mod for single player. It saves one short story per in-game day and lets you reread it in an in-game book or share it as a postcard-style page.

Each entry includes:
- the day and weather forecast;
- net gold and gross earnings;
- the most valuable shipping-bin category;
- remaining energy;
- a quiet note when the season is almost over.

The mod also assigns a mood — bright, good, quiet, or hard — from the day's numbers. The text is assembled from translation keys, so English and Russian are both complete and old entries never break when you switch game language.

Controls: `K` opens the diary, `P` toggles the postcard, `←` / `→` browse entries, `Home` jumps to the latest, and `Esc` closes the view.

Console commands: `diary.report [days]` and `diary.postcard [days-ago]`.

Config: `ToggleKey`, `PostcardKey`, `DaysToShow`, `KeepDays`, `Scale`, `ShowEnergy`, `ShowShipments`.

Safety: no network, no Harmony, no anti-cheat interaction, no wallet/inventory/weather changes. The mod writes only its own history through SMAPI save data. Free and open source under MIT; voluntary support at https://boosty.to/jopababki03.

## Краткое описание (RU)

Уютный дневник фермы: `K` открывает книгу, `P` превращает запись в открытку. Короткая история каждого дня — без изменений игры, сети и читов.

## Полное описание (RU)

«Дневник — Ваша ферма, день за днем» — мод только для чтения для одиночной игры в Stardew Valley 1.6.x через SMAPI. Он сохраняет короткую историю каждого завершённого игрового дня, которую можно перечитать в книге или показать как аккуратную открытку. Это память фермы, а не финансовый дашборд и не планировщик.

### Возможности

- Одна запись на каждый завершённый игровой день.
- Настроение дня — светлый, хороший, тихий или нелёгкий — по прибыли, погоде и оставшейся энергии.
- Короткие истории: утро, кошелёк, отправленные товары, энергия, конец сезона.
- `K` открывает дневник, `P` показывает запись как открытку для скриншота.
- Стрелки листают записи, `Home` ведёт к последней, `Esc` закрывает вид.
- Команды SMAPI: `diary.report [дней]` и `diary.postcard [дней назад]`.
- История хранится через SMAPI save-data и переживает перезапуски.
- Категории предметов — стабильные ключи, поэтому смена языка игры не ломает старые записи.

### Управление

| Клавиша | Действие |
|---|---|
| K | Открыть/закрыть дневник |
| P | Открытка для выбранной записи |
| ← / → | Старая / новая запись |
| Home | Последняя запись |
| Esc | Выйти из открытки, затем закрыть дневник |

### Требования

Stardew Valley 1.6.x и SMAPI 4.5.2+. Только официальный загрузчик SMAPI, только одиночная игра.

### Настройки

`config.json`: `ToggleKey`, `PostcardKey`, `DaysToShow`, `KeepDays`, `Scale`, `ShowEnergy`, `ShowShipments`.

### Безопасность

Мод читает состояние игры через официальные события SMAPI и записывает только свою историю через SMAPI save-data. Он не меняет деньги, инвентарь, ящик, погоду и файл сохранения. Нет сети, Harmony, античита и онлайн-функций.

Мод бесплатный и открытый (MIT). Добровольная поддержка обновлений: https://boosty.to/jopababki03

## Polite moderation note

This is an original UI/informational mod built on SMAPI events. It does not bundle game assets, does not patch game code, and does not alter progression or economy. If a reviewer asks about monetization: the mod is free; Boosty is voluntary support and does not unlock any file or feature.
