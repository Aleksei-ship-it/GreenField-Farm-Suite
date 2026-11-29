# Farm Assistant — Morning Briefing

**Score:** `Farm Assistant — Morning Briefing`  
**Mod ID:** `GreenField.FarmAssistant`  
**Version:** `1.0.0`  
**Requirements:** SMAPI 4.5.2+, Stardew Valley 1.6.14+  
**Language:** English + Русский  
**Category:** Informational / Quality of life  
**Tags:** assistant, briefing, reminders, smapi, singleplayer, russian

---

## RU — краткое описание

Спокойный помощник фермы: каждое утро коротко говорит дату, погоду, кошелёк и энергию, напоминает про полив и вечером предупреждает, если почти кончилась сила.

![Farm Assistant — Morning Briefing](assets/farm-assistant-banner.png)

## RU — полное описание

### Что делает

- **Утренний брифинг** при загрузке дня: дата, погода, кошелёк, энергия.
- **Напоминание полить посевы**, если завтра не дождь и не зима.
- **Предупреждение о низкой энергии** вечером — один раз за день, чтобы не спамить.
- **Команда `farm.status`** в консоли SMAPI — брифинг в любой момент.

### Философия

Это не чит и не авто-фермер. Мод ничего не меняет в игре: не трогает деньги, инвентарь, погоду или сохранение. Он только пишет короткие подсказки в лог SMAPI — как аккуратный ежедневник фермера.

Отлично сочетается с **Ledger — Farm Finance Dashboard**: Assistant напоминает про дела утра, Ledger показывает результаты дня.

### Установка

1. Установить SMAPI 4.5.2+.
2. Распаковать архив в `Stardew Valley/Mods/` — внутри должна получиться папка `stardew-farm-assistant`.
3. Запустить игру через SMAPI.

Зеркало архива: [GitHub Release v1.0.0](https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/tag/v1.0.0).

### Настройки

`config.json` в папке мода:

- брифинг по утрам — вкл/выкл;
- напоминание о поливе — вкл/выкл;
- порог энергии и время вечернего предупреждения;
- локализация EN/RU.

### Команда

`farm.status` — показать текущий брифинг в консоли SMAPI.

### Совместимость

Только одиночная игра. Никаких сетевых вызовов, записи в сохранение и патчей игры. Работает вместе с Ledger.

### Поддержать разработку

Мод бесплатный. Если он экономит вам нервы: **https://boosty.to/jopababki03**

---

## EN — short description

A calm read-only farm assistant: morning briefing, watering reminders, low-energy warning and a `farm.status` console command.

![Farm Assistant — Morning Briefing](assets/farm-assistant-banner.png)

## EN — full description

### Features

- **Morning briefing** on each new day: date, weather, wallet, energy.
- **Watering reminder** when tomorrow is not rain and not winter.
- **Low-energy warning** in the evening, once per day.
- **`farm.status`** console command for an instant briefing.

### Philosophy

This is not a cheat or an auto-farmer. It changes nothing: no money, inventory, weather or save edits. It only prints tidy notes into the SMAPI log — like a farmer's notebook.

Pairs well with **Ledger — Farm Finance Dashboard**.

### Installation

1. Install SMAPI 4.5.2+.
2. Unzip into `Stardew Valley/Mods/` so you get a `stardew-farm-assistant` folder.
3. Start the game through SMAPI.

Mirror: [GitHub Release v1.0.0](https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/tag/v1.0.0).

### Configuration

Edit `config.json` to toggle the briefing, watering reminder, energy threshold and warning time. EN/RU localization included.

### Command

`farm.status` — print the current briefing in the SMAPI console.

### Support

Free mod. If it helps, you can support development voluntarily: **https://boosty.to/jopababki03**. No payment is required to use the mod.
