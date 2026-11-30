# Diary — Your Farm, Day by Day

**Score:** `Diary — Your Farm, Day by Day`  
**Mod ID:** `GreenField.Diary`  
**Version:** `1.0.0`  
**Requirements:** SMAPI 4.5.2+, Stardew Valley 1.6.14+  
**Language:** English + Русский  
**Category:** UI / Informational mods  
**Tags:** diary, journal, story, postcard, ui, smapi, singleplayer, russian  
**Status:** published at https://www.nexusmods.com/stardewvalley/mods/56218 — description is bilingual (EN + RU); `UpdateKeys` intentionally empty until CurseForge is live.

---

## RU — краткое описание

Уютный дневник фермы: каждый игровой день становится короткой историей, которую приятно перечитать и можно сохранить как открытку. Нажмите `K`, чтобы открыть книгу, и `P`, чтобы превратить запись в чистую страницу для скриншота.

Это не финансовый дашборд и не планировщик. Это память фермы: погода, прибыль, ящик, энергия и последние дни сезона — в живых фразах на английском или русском.

![Diary — Your Farm, Day by Day](assets/diary-banner.png)

## RU — полное описание

### Что делает

- Создаёт одну запись на каждый завершённый игровой день.
- Показывает настроение дня: светлый, хороший, тихий или нелёгкий — на основе прибыли, погоды и энергии.
- Рассказывает о дне короткими предложениями: утро, кошелёк, отправленные товары, оставшаяся энергия, конец сезона.
- Позволяет листать записи стрелками и быстро возвращаться к последней клавишей `Home`.
- Переключает выбранную запись в режим открытки по `P` — без лишних элементов интерфейса.
- Печатает те же тексты в консоли SMAPI: `diary.report [дней]` и `diary.postcard [дней назад]`.
- Хранит историю через SMAPI save-data: она не теряется при перезапуске и обновлении мода.
- Сохраняет категории товаров стабильными ключами, поэтому смена языка игры не ломает старые записи.

### Управление

| Клавиша | Действие |
|---|---|
| `K` | Открыть/закрыть дневник |
| `P` | Открытка для выбранной записи |
| `←` / `→` | Старая / новая запись |
| `Home` | Последняя запись |
| `Esc` | Выйти из открытки, затем закрыть дневник |

### Настройки

`config.json`: `ToggleKey`, `PostcardKey`, `DaysToShow`, `KeepDays`, `Scale`, `ShowEnergy`, `ShowShipments`.

### Безопасность

Мод читает состояние игры через официальные события SMAPI и записывает только свою историю через SMAPI save-data. Он не меняет деньги, инвентарь, ящик, погоду и сохранение напрямую. Нет сети, Harmony, античита и онлайн-функций. Только одиночная игра.

### Поддержка

Мод бесплатный и открытый (MIT). Добровольная поддержка обновлений: https://boosty.to/jopababki03

---

## EN — short description

A cozy farm diary. Every day becomes a short story you can reread and share as a clean in-game postcard. Press `K` to open the book and `P` to turn the selected entry into a screenshot-friendly page.

This is not a finance dashboard or a planner. It is the memory of your farm: weather, money, shipping bin, energy, and the last days of a season — told in plain, warm sentences in English or Russian.

## EN — full description

### Features

- One saved entry per completed in-game day.
- A mood badge — bright, good, quiet, or hard — derived from net gold, weather, and remaining energy.
- Short localizable prose: morning, wallet, shipped goods, energy, and season ending.
- Browse entries with `←` / `→`, jump to the latest with `Home`.
- Toggle a clean postcard view with `P`.
- Console commands: `diary.report [days]` and `diary.postcard [days-ago]`.
- History survives restarts through SMAPI save data.
- Item categories are stored as stable keys, so switching game language never breaks old entries.

### Controls

| Key | Action |
|---|---|
| `K` | Open/close the diary |
| `P` | Postcard view for the selected entry |
| `←` / `→` | Older / newer entry |
| `Home` | Latest entry |
| `Esc` | Leave postcard mode, then close the diary |

### Config

`config.json`: `ToggleKey`, `PostcardKey`, `DaysToShow`, `KeepDays`, `Scale`, `ShowEnergy`, `ShowShipments`.

### Safety

Read-only through official SMAPI events. The only write is the mod's own history via SMAPI save data. No wallet, inventory, shipping bin, weather, or save-file mutation. No network, Harmony, anti-cheat interaction, or online features. Single player only.

### Support

Free and open source (MIT). Voluntary support: https://boosty.to/jopababki03

---

## Idea-uniqueness note

This concept is deliberately outside the already occupied niches: it is not a daily planner, season/bundle reminder, gift calendar, finance dashboard, or morning briefing. Public GitHub search found no SMAPI diary/postcard mod; the only nearby repository was a narrow gift-journal mod, which stores gift messages and does not generate daily farm stories. Nexus/CurseForge search pages blocked automated access, so the final human check is still required before upload.

## Publishing checklist

- [x] Upload `releases/Diary-Your-Farm-Day-by-Day-1.0.0-ready.zip`.
- [x] Attach `assets/diary-banner.png` as the cover and gallery image.
- [x] Publish a bilingual description: English sections first, then the `Русский` section.
- [x] AI disclosure: `AI Assisted` with an honest explanation of code, prose and media.
- [ ] Add real page IDs to `manifest.json` `UpdateKeys` only after CurseForge is live.
- [ ] Do not add screenshots with personal messages or private data.
