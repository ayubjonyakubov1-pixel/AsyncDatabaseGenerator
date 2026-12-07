using Dapper;
using Microsoft.Data.Sqlite;

namespace AsyncDatabaseGenerator.Runtime;

/// <summary>
/// Shared SQLite connection factory. Microsoft.Data.Sqlite async methods execute
/// synchronously; Task-based APIs must not be mistaken for native async disk I/O.
/// </summary>
public abstract class SqliteDatabaseBase
{
    private readonly string _connectionString;

    protected SqliteDatabaseBase(string dbPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dbPath);
        var fullPath = Path.GetFullPath(dbPath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = fullPath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared,
            Pooling = true
        }.ToString();
    }

    protected SqliteConnection CreateConnection() => new(_connectionString);

    protected async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await connection.ExecuteAsync("PRAGMA foreign_keys = ON;");
        await connection.ExecuteAsync("PRAGMA journal_mode = WAL;");
        await connection.ExecuteAsync("PRAGMA busy_timeout = 5000;");
    }
}
