using Drinks_Info.Data;
using Drinks_Info.Services;
using Drinks_Info.UI;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Spectre.Console;

IConfiguration config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

string connectionString = config.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not found.");

HttpClient httpClient = new() 
{ 
    BaseAddress = new Uri("https://www.thecocktaildb.com/api/json/v1/1/")
};

httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

DrinksRepository drinksRepository = new DrinksRepository(connectionString);
try
{
    await drinksRepository.InitializeDatabaseAsync();
}
catch(SqlException ex)
{
    Console.Error.WriteLine($"Could not initialize the database: {ex.Message}");
    return;
}

DrinksService drinksService = new DrinksService(httpClient, drinksRepository);
MenuHandler menuHandler = new MenuHandler(drinksService);

await menuHandler.RunAsync();