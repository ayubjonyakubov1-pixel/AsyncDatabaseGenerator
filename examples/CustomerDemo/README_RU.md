# CustomerDemo

Из корня репозитория выполните:

```bash
dotnet run --project src/AsyncDatabaseGenerator.Cli -- \
  --input examples/CustomerDemo/ICustomer.cs \
  --name Customer \
  --output examples/CustomerDemo/Generated
```

Первый CLI поддерживает простые auto-properties. Это учебная первая версия парсера, а не полноценная замена Roslyn semantic model. Следующие этапы добавят анализ типов, атрибуты, диагностику и безопасное обновление XAML.
