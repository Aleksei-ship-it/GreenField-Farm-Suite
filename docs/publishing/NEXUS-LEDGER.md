# Ledger — Farm Finance Dashboard

**Score:** `Ledger — Farm Finance Dashboard`  
**Mod ID:** `GreenField.Ledger`  
**Version:** `1.0.0`  
**Requirements:** SMAPI 4.5.2+, Stardew Valley 1.6.14+  
**Language:** English + Русский  
**Category:** UI / Informational mods  
**Tags:** finance, dashboard, ui, smapi, singleplayer, russian

---

## RU — краткое описание

Красивый финансовый дашборд прямо в игре. Нажмите `L` — и перед вами график чистой прибыли, цели дня и сезона, тепловая карта 28 дней и стоимость отправленного товара по категориям.

Не «ещё один счётчик денег»: мод показывает **прибыль**, а не просто баланс кошелька.

![Ledger — Farm Finance Dashboard](assets/ledger-banner.png)

## RU — полное описание

### Что показывает

- **Чистую прибыль за день** — разницу кошелька между днями, а не просто цифру в инвентаре.
- **График прибыли** за настраиваемое окно дней.
- **KPI-карточки**: последние дни, лучший день, среднее в день, кошелёк.
- **Серию прибыльных дней** — приятная мотивация не спускать всё за один день.
- **Темп на 28 дней** — экстраполяция текущего среднего.
- **Цели дня и сезона** с прогресс-барами.
- **Тепловую карту 28 дней** — сразу видно провальные периоды.
- **Категории отправленного по стоимости** и «топовый продавец»: не «42 моркови», а «4 200 g урожая».

### Почему это удобно

- Панель рисуется через SpriteBatch и 1×1 пиксель — **без внешних текстур**, не конфликтует с рескинами и не ломается после обновления игры.
- История хранится в SMAPI save-data: данные живут в сохранении и не теряются при обновлении мода.
- Есть английская и русская локализация.
- Никаких сетевых вызовов и Harmony-патчей.

### Управление

- `L` — открыть/закрыть панель.
- `Esc` — закрыть.
- `ledger.report` — сводка в консоли SMAPI.
- `ledger.report 30` — сводка за 30 дней.

### Установка

1. Установить SMAPI 4.5.2+.
2. Распаковать архив в `Stardew Valley/Mods/` — внутри должна получиться папка `stardew-ledger`.
3. Запустить игру через SMAPI, загрузить сохранение и нажать `L`.

Зеркало архива: [GitHub Release v1.0.0](https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/tag/v1.0.0).

### Настройки

`config.json` в папке мода: клавиша, окно дней, масштаб, цели дня/сезона, видимость секций, число дней истории.

### Совместимость

Только одиночная игра. Мод не меняет деньги, инвентарь и сохранение сверх штатного SMAPI save-data. Работает вместе с Farm Assistant.

### Поддержать разработку

Если мод полезен — можно поддержать автора: **https://boosty.to/greenfield-farm-suite**  
Сам мод всегда бесплатный.

---

## EN — short description

A beautiful in-game finance dashboard. Press `L` to see daily net profit, goals, a 28-day heatmap and the value of shipped goods by category.

![Ledger — Farm Finance Dashboard](assets/ledger-banner.png)

## EN — full description

### Features

- **Daily net profit**, not just your wallet balance.
- Profit chart with a configurable window.
- KPI cards: recent days, best day, average per day, wallet.
- **Profitable-day streak**.
- **28-day pace** projection.
- **Daily and seasonal goals** with progress bars.
- **28-day heatmap** for spotting bad stretches.
- **Shipping value by category** and a top-value seller line.
- EN/RU localization out of the box.

### Design notes

The UI is drawn with SpriteBatch and a 1×1 pixel — no external textures, no skin conflicts, no asset breakage after game updates. History is stored in SMAPI save data, so it survives mod updates.

No network calls. No Harmony patches. Single-player only.

### Controls

- `L` — toggle the dashboard.
- `Esc` — close.
- `ledger.report` — summary in the SMAPI console.
- `ledger.report 30` — 30-day summary.

### Installation

1. Install SMAPI 4.5.2+.
2. Unzip into `Stardew Valley/Mods/` so you get a `stardew-ledger` folder.
3. Start the game through SMAPI, load a save, press `L`.

Mirror: [GitHub Release v1.0.0](https://github.com/Aleksei-ship-it/GreenField-Farm-Suite/releases/tag/v1.0.0).

### Configuration

Edit `config.json`: toggle key, day window, scale, daily/season goals, section visibility, history length.

### Support

The mod is free. If you enjoy it: **https://boosty.to/greenfield-farm-suite**

Please enable Donation Points for this mod — it helps without costing anything to players.
