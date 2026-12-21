using DrinksInfo;
using DrinksInfo.Daos;
using DrinksInfo.Services;
using DrinksInfo.UI;
using DrinksInfo.UI.InputOutput;
using DrinksInfo.UI.Workflows;
using Microsoft.Data.Sqlite;

using HttpClient client = new();
client.BaseAddress = new Uri("https://www.thecocktaildb.com/api/json/v1/1/");
var connectionStringBuilder = new SqliteConnectionStringBuilder()
{
    DataSource = Path.Combine(AppContext.BaseDirectory, "app.db")
};

var dbInitializer = new DatabaseInitializer(connectionStringBuilder.ConnectionString);
dbInitializer.Run();

var drinksHistoryDao = new DrinksHistoryDao(connectionStringBuilder.ConnectionString);
var drinksHistoryService = new DrinksHistoryService(drinksHistoryDao);

var favoriteDrinksDao = new FavoriteDrinksDao(connectionStringBuilder.ConnectionString);
var favoriteDrinksService = new FavoriteDrinksService(favoriteDrinksDao);

var drinksApiService = new DrinksApiService(client, drinksHistoryDao);

var consolePrompts = new ConsolePrompts();
var consoleDisplay = new ConsoleDisplay();

var browseDrinksFlow = new BrowseDrinksFlow(drinksApiService, consolePrompts, consoleDisplay, favoriteDrinksService);
var favoriteDrinksFlow = new FavoriteDrinksFlow(consoleDisplay, consolePrompts, favoriteDrinksService, drinksApiService);
var previousDrinksFlow = new PreviousDrinksFlow(drinksHistoryService, consoleDisplay);
var topDrinksFlow = new TopDrinksFlow(consoleDisplay, drinksHistoryService, consolePrompts, drinksApiService);

var userInterface = new UserInterface(browseDrinksFlow, favoriteDrinksFlow, consolePrompts, previousDrinksFlow, topDrinksFlow, consoleDisplay);
await userInterface.Run();
