using Dapper;
using Microsoft.Data.Sqlite;

namespace DrinksInfo;

internal class DatabaseInitializer
{
    private readonly string _connectionString;

    public DatabaseInitializer(string connectionString)
    {
        _connectionString = connectionString;
    }

    internal void Run()
    {
        InitializeFavoriteDrinksTable();
        InitializeDrinksHistoryTable();
    }

    internal void InitializeFavoriteDrinksTable()
    {
        var sql = @"
            CREATE TABLE IF NOT EXISTS FavoriteDrinks (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                ApiId INTEGER NOT NULL UNIQUE,
                Name TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            )
        ";
        using var connection = new SqliteConnection(_connectionString);
        connection.Execute(sql);
    }
    internal void InitializeDrinksHistoryTable()
    {
        var sql = @"
            CREATE TABLE IF NOT EXISTS DrinksHistory (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                DrinkApiId INTEGER NOT NULL,
                DrinkName TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            )
        ";
        using var connection = new SqliteConnection(_connectionString);
        connection.Execute(sql);
    }
}
