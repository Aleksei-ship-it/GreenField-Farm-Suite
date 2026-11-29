# Farm Assistant — Morning Briefing

Спокойный read-only помощник фермы для **Stardew Valley 1.6.x + SMAPI 4.5.2**. Ничего не меняет в игре: только пишет короткие подсказки в лог SMAPI.

## Что делает

- **Утренний брифинг** при загрузке дня: дата, погода на завтра, кошелёк, энергия.
- **Напоминание полить посевы**, если завтра не дождь и не зима.
- **Предупреждение о низкой энергии** вечером — один раз за день.
- **Команда `farm.status`** в консоли SMAPI — показать брифинг в любой момент.

Всё отключается в `config.json`. Есть английская и русская локализация.

Промо-обложка мода (не игровой скриншот):

![Farm Assistant — промо-обложка](../../docs/publishing/assets/farm-assistant-banner.png)

## Установка

Скопируйте папку `stardew-farm-assistant` в `Stardew Valley/Mods/` и запустите игру через SMAPI.

## Сборка

Нужен installed-путь к игре:

```powershell
dotnet build GreenField.FarmAssistant.csproj -c Release "-p:GamePath=C:\hf%2C\Stardew Valley" -p:EnableModDeploy=false -p:EnableGameDebugging=false
```

Проект намеренно компилируется только против реальных DLL игры и SMAPI — `AssemblySearchPaths` ограничивает поиск явными `HintPath`, чтобы случайные DLL из соседних папок не перехватили ссылки.

## Границы

Только одиночная игра. Никаких сетевых вызовов, записи в сохранение, патчей игры и обхода античита.
