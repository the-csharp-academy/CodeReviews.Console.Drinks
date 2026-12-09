using Microsoft.Data.SqlClient;
using Dapper;
using Drinks_Info.Models;

namespace Drinks_Info.Data
{
    public class DrinksRepository
    {
        private readonly string _connectionString;
        public DrinksRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task InitializeDatabaseAsync()
        {
            var builder = new SqlConnectionStringBuilder(_connectionString);
            string targetDbName = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            using (var masterConnection = new SqlConnection(builder.ConnectionString))
            {
                string createDbSql = $@"
                IF DB_ID(N'{targetDbName}') IS NULL
                BEGIN
                    CREATE DATABASE [{targetDbName}];
                END";
                await masterConnection.ExecuteAsync(createDbSql);
            }

            using (var dbConnection = new SqlConnection(_connectionString))
            {
                string createTablesSql = @$"
                IF OBJECT_ID(N'dbo.{TableNames.Favorites}', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.{TableNames.Favorites} (
                        DrinkID NVARCHAR(100) NOT NULL PRIMARY KEY,
                        Name NVARCHAR(100) NOT NULL UNIQUE
                    );
                END;
                
                IF OBJECT_ID(N'dbo.{TableNames.Popular}', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.{TableNames.Popular} (
                        DrinkID NVARCHAR(100) NOT NULL PRIMARY KEY,
                        Name NVARCHAR(100) NOT NULL UNIQUE,
                        ViewCount INT NOT NULL
                    );
                END;";

                await dbConnection.ExecuteAsync(createTablesSql);
            }
        }

        public async Task<List<Drink>> GetFavoriteDrinksAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string getDrinkSql = $"SELECT DrinkID as idDrink, Name as strDrink from dbo.{TableNames.Favorites};";
                var drinks = await connection.QueryAsync<Drink>(getDrinkSql);
                return drinks?.AsList() ?? new List<Drink>();
            }
        }

        public async Task<Drink?> GetFavoriteDrinkByID(string drinkID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string getDrinkSql = $"SELECT DrinkID as idDrink, Name as strDrink from dbo.{TableNames.Favorites} WHERE DrinkID = @DrinkID;";
                var drink = await connection.QuerySingleOrDefaultAsync<Drink>(getDrinkSql, new { DrinkID = drinkID });
                return drink;
            }
        }

        public async Task CreateFavoriteDrinkAsync(string drinkID, string drinkName)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string createDrinkSql = $"INSERT INTO dbo.{TableNames.Favorites} (DrinkID, Name) VALUES (@DrinkID, @DrinkName);";
                await connection.ExecuteAsync(createDrinkSql, new { DrinkID = drinkID, DrinkName = drinkName });
            }
        }

        public async Task DeleteFavoriteDrinkAsync(string drinkID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string deleteDrinkSql = $"DELETE FROM dbo.{TableNames.Favorites} WHERE DrinkID = @DrinkID;";
                await connection.ExecuteAsync(deleteDrinkSql, new { DrinkID = drinkID });
            }
        }

        public async Task<List<PopularDrink>> GetPopularDrinksAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string getDrinkSql = $"SELECT DrinkID, Name, ViewCount from dbo.{TableNames.Popular} ORDER BY ViewCount DESC;";
                var drinks = await connection.QueryAsync<PopularDrink>(getDrinkSql);
                return drinks?.AsList() ?? new List<PopularDrink>();
            }
        }

        public async Task<PopularDrink?> GetPopularDrinkByIDAsync(string drinkID)
        {
            using(var connection = new SqlConnection(_connectionString))
            {
                string getDrinkSql = $"SELECT DrinkID, Name, ViewCount from dbo.{TableNames.Popular} WHERE DrinkID = @DrinkID;";
                var drink = await connection.QuerySingleOrDefaultAsync<PopularDrink>(getDrinkSql, new { DrinkID = drinkID });
                return drink;
            }
        }

        public async Task CreatePopularDrinkAsync(string drinkID, string drinkName, int viewCount)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string createDrinkSql = $"INSERT INTO dbo.{TableNames.Popular} (DrinkID, Name, ViewCount) VALUES (@DrinkID, @DrinkName, @ViewCount);";
                await connection.ExecuteAsync(createDrinkSql, new { DrinkID = drinkID, DrinkName = drinkName, ViewCount = viewCount });
            }
        }

        public async Task UpdatePopularDrinkAsync(string drinkID, int viewCount)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string updateDrinkSql = $"UPDATE dbo.{TableNames.Popular} SET ViewCount = @ViewCount WHERE DrinkID = @DrinkID;";
                await connection.ExecuteAsync(updateDrinkSql, new { DrinkID = drinkID, ViewCount = viewCount });
            }
        }
    }
}
