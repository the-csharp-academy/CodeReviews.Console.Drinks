using Dapper;
using DrinksInfo.Daos.Models;
using DrinksInfo.Services.ServiceDtos;
using Microsoft.Data.Sqlite;

namespace DrinksInfo.Daos;

internal class DrinksHistoryDao
{
    private readonly string _connectionString;

    public DrinksHistoryDao(string connectionString)
    {
        _connectionString = connectionString;
    }

    internal int InsertItem(DrinksHistoryModel item)
    {
        var sql = @"INSERT INTO DrinksHistory (DrinkApiId, DrinkName, CreatedAt) VALUES (@DrinkApiId, @DrinkName, @CreatedAt)";
        using var con = new SqliteConnection(_connectionString);
        return con.Execute(sql, item);
    }

    internal List<DrinksHistoryModel> GetAllItems()
    {
        var sql = @"SELECT * FROM DrinksHistory";
        using var con = new SqliteConnection(_connectionString);
        return con.Query<DrinksHistoryModel>(sql).AsList();
    }

    internal List<DrinkViewsDto> GetAllViews()
    {
        var sql = @"SELECT DrinkApiId, DrinkName, COUNT(*) AS  Views
                    FROM DrinksHistory
                    GROUP BY DrinkName
                    ORDER BY Views DESC 
                    LIMIT 10;";
        using var con = new SqliteConnection(_connectionString);
        return con.Query<DrinkViewsDto>(sql).AsList();
    }
}
