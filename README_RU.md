# AsyncDatabaseGenerator

Учебный проект .NET 10 для генерации SQLite-кода и физических редактируемых XAML-форм на основании C#-интерфейсов.

- Лицензия: MIT
- Планируемый GitHub: Public
- Язык: C#
- База данных: Microsoft.Data.Sqlite
- SQL mapping: Dapper
- C# generation: Roslyn Incremental Generator
- Физическая генерация XAML: отдельный CLI-инструмент

> Это стартовый исходный каркас, а не завершённая библиотека. Core/Runtime/CLI/SourceGenerator отделены от MAUI, чтобы их можно было проверять независимо. Сборка MAUI Android в Ubuntu под Termux требует отдельной проверки Android SDK, Java и MAUI workloads.

## Быстрый старт

```bash
dotnet --info
dotnet restore AsyncDatabaseGenerator.sln
dotnet build AsyncDatabaseGenerator.sln --no-restore
```

Генерация SQL и XAML примера:

```bash
dotnet run --project src/AsyncDatabaseGenerator.Cli -- \
  --input examples/CustomerDemo/ICustomer.cs \
  --name Customer \
  --output examples/CustomerDemo/Generated
```

CLI не перезаписывает существующие файлы без `--force`.

## Важно об ASYNC

Microsoft.Data.Sqlite выполняет async ADO.NET операции синхронно. Task-based API не означает настоящего асинхронного дискового I/O. Это ограничение явно учитывается в архитектуре.

## Автономная работа

См. `docs/OFFLINE_BUILD_RU.md`. Исходный ZIP не включает Android SDK и не гарантирует restore без сети на чистом устройстве. NuGet-пакеты должны быть заранее сохранены в кеше или локальном feed.

## Лицензия

MIT — см. `LICENSE`.
