# AsyncDatabaseGenerator

A .NET 10 learning project for generating SQLite code and editable physical XAML forms from C# interfaces.

- License: MIT
- Intended GitHub visibility: Public
- C#: .NET 10
- Database: Microsoft.Data.Sqlite
- SQL mapping: Dapper
- C# generation: Roslyn Incremental Generator
- Physical XAML generation: separate CLI tool

This is an initial source scaffold, not a finished production library. MAUI Android build support under Ubuntu/Termux must be validated against the installed Android SDK, Java, and MAUI workloads.

See `README_RU.md` and `docs/OFFLINE_BUILD_RU.md`.

## Android APK

Install the .NET 10 SDK, Java 17, and the MAUI Android workload, then publish:

```bash
dotnet workload install maui-android
dotnet publish src/AsyncDatabaseGenerator.Mobile/AsyncDatabaseGenerator.Mobile.csproj \
  -f net10.0-android -c Debug -p:AndroidPackageFormat=apk
```

The debug-signed APK is written to `src/AsyncDatabaseGenerator.Mobile/bin/Debug/net10.0-android/publish/`.
Configure a separate release signing key before publishing to an app store. GitHub Actions also uploads the APK as a workflow artifact.
