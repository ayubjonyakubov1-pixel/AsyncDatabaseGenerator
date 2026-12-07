# Автономная сборка Ubuntu / Termux

ZIP исходников и автономный комплект зависимостей — разные артефакты. `dotnet restore` требует NuGet-пакеты, если они не находятся в кеше или локальном feed. MAUI также требует workloads и Android toolchain.

## Первый restore при доступном интернете

```bash
dotnet --info
dotnet restore AsyncDatabaseGenerator.sln
dotnet build AsyncDatabaseGenerator.sln
```

## Сборка без сети

```bash
dotnet restore AsyncDatabaseGenerator.sln --ignore-failed-sources
dotnet build AsyncDatabaseGenerator.sln --no-restore
```

Если пакет отсутствует в локальном кеше, сборка не сможет его скачать. Пакеты можно заранее сохранить в локальный NuGet feed `packages/`.

## Рекомендуемый порядок

1. Проверить архитектуру Termux/Ubuntu и версию SDK.
2. Выполнить restore при доступном интернете.
3. Сохранить `~/.nuget/packages`.
4. Проверить `dotnet build --no-restore`.
5. Отдельно проверить Android SDK, Java и MAUI workloads.
6. Только после проверки подготовить отдельный архив зависимостей.

Не помещайте целиком Android SDK и весь NuGet-кеш в публичный GitHub-репозиторий.
