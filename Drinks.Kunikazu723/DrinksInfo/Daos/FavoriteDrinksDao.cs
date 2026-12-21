using Dapper;
using DrinksInfo.Daos.Models;
using Microsoft.Data.Sqlite;

namespace DrinksInfo.Daos;

internal class FavoriteDrinksDao
{
    private readonly string _connectionString;

    internal FavoriteDrinksDao(string connectionString)
    {
        _connectionString = connectionString;
    }

    internal int InsertItem(FavoriteDrinksModel item)
    {
        var sql = @"INSERT INTO FavoriteDrinks (ApiId, Name, CreatedAt) VALUES (@ApiId, @Name, @CreatedAt)";
        using var connection = new SqliteConnection(_connectionString);
        return connection.Execute(sql, item);
    }
    internal List<FavoriteDrinksModel> GetAllItems()
    {
        var sql = @"SELECT * FROM FavoriteDrinks";
        using var connectin = new SqliteConnection(_connectionString);
        return connectin.Query<FavoriteDrinksModel>(sql).AsList();
    }

    internal bool DeleteItemById(long id)
    {
        var sql = @"DELETE FROM FavoriteDrinks WHERE Id = @Id";
        using var con = new SqliteConnection(_connectionString);
        return con.Execute(sql, new { Id = id }) > 0;
    }
}
