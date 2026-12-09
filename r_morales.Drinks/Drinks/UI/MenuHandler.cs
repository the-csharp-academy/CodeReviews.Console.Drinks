using Drinks_Info.Helpers;
using Drinks_Info.Models;
using Drinks_Info.Services;
using Drinks_Info.UI.Enums;
using Microsoft.Data.SqlClient;
using Spectre.Console;

namespace Drinks_Info.UI
{
    public class MenuHandler
    {
        private readonly DrinksService _drinksService;
        public MenuHandler(DrinksService drinkService)
        {
            _drinksService = drinkService;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                try
                {
                    var input = UserInput.GetMainMenuOptions("Choose an option:");

                    switch (input)
                    {
                        case MainMenuOptions.ShowCategories:
                            await HandleCategoryMenu();
                            break;
                        case MainMenuOptions.ShowFavorites:
                            await HandleFavoriteDrinksMenu();
                            break;
                        case MainMenuOptions.ShowPopular:
                            await HandlePopularDrinksMenu();
                            break;
                        case MainMenuOptions.Exit:
                            AnsiConsole.WriteLine("Exitting Program");
                            return;
                    }
                }
                catch (HttpRequestException)
                {
                    AnsiConsole.MarkupLine("[red]Couldn't reach the drinks API. Check your connection and try again.[/]");
                    return;
                }
                catch (TaskCanceledException)
                {
                    AnsiConsole.MarkupLine("[red]The drinks API request timed out. Please try again.[/]");
                    return;
                }
                catch (System.Text.Json.JsonException)
                {
                    AnsiConsole.MarkupLine("[red]The drinks API returned an invalid response.[/]");
                }
                catch (SqlException)
                {
                    AnsiConsole.MarkupLine("[red]The database could not be accessed. Check your database connection and try again.[/]");
                    return;
                }
            }
        }

        private async Task HandleCategoryMenu()
        {
            AnsiConsole.Clear();
            var categories = await _drinksService.GetCategoriesAsync();

            var selectedCategory = UserInput.GetCategoryInput("Choose a category:", categories);

            if (selectedCategory.Equals("Exit", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            await ShowDrinksByCategoryAsync(selectedCategory);
        }

        private async Task ShowDrinksByCategoryAsync(string category)
        {
            while (true)
            {
                var drinks = await _drinksService.GetDrinksByCategoryAsync(category);

                AnsiConsole.Write(drinks.ToSpectreTable());

                var input = UserInput.GetValidDrinkIDInput("Please enter the ID of the drink you want to check or 'back' to return");

                if (input == null)
                {
                    AnsiConsole.Clear();
                    return;
                }

                if (drinks.Any(d => d.idDrink == input))
                {
                    AnsiConsole.Clear();
                    AnsiConsole.WriteLine("Showing drink information");
                    await ShowDrinkDetails(input);
                }
                else
                {
                    AnsiConsole.Clear();
                    AnsiConsole.MarkupLine($"[yellow]No drink found with ID {input}[/]");
                }
            }
        }

        private async Task ShowDrinkDetails(string drinkID)
        {
            var details = await _drinksService.GetDrinkDetailAsync(drinkID);
            var drink = details.FirstOrDefault();

            if (drink is null)
            {
                AnsiConsole.MarkupLine("[yellow]No details found for that drink.[/]");
                return;
            }

            var table = new Table();
            table.AddColumn("Property");
            table.AddColumn("Value");

            foreach (var property in typeof(DrinkDetail).GetProperties())
            {
                var value = property.GetValue(drink)?.ToString();

                if (string.IsNullOrWhiteSpace(value))
                    continue;

                var label = property.Name.StartsWith("str", StringComparison.Ordinal) ? property.Name[3..] : property.Name;

                table.AddRow(Markup.Escape(label), Markup.Escape(value));
            }

            AnsiConsole.Write(table);

            await UpdatePopularDrink(drinkID, drink);

            var drinkInFavorites = await _drinksService.GetFavoriteDrinkByID(drinkID);
            var input = UserInput.GetDrinkDetailMenuOptions("Choose an option:", drinkInFavorites.drink != null);

            switch (input)
            {
                case DrinkDetailMenuOptions.AddToFavorites:
                    await AddDrinkToFavorites(drinkID, drink);
                    break;
                case DrinkDetailMenuOptions.RemoveFromFavorites:
                    await RemoveDrinkFromFavorites(drinkID, drink);
                    break;
                case DrinkDetailMenuOptions.Back:
                    AnsiConsole.Clear();
                    return;
            }
        }

        private async Task AddDrinkToFavorites(string drinkID, DrinkDetail drink)
        {
            var addResult = await _drinksService.CreateFavoriteDrinkAsync(drinkID, drink.strDrink);
            if (addResult.success)
            {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine($"[green]Successfully added {drink.strDrink} to favorites.[/]");
            }
            else
            {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine($"[red]{addResult.errorMessage}[/]");
            }
        }

        private async Task RemoveDrinkFromFavorites(string drinkID, DrinkDetail drink)
        {
            var deleteResult = await _drinksService.DeleteFavoriteDrinkAsync(drinkID);
            if (deleteResult.success)
            {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine($"[green]Successfully removed {drink.strDrink} from favorites.[/]");
            }
            else
            {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine($"[red]{deleteResult.errorMessage}[/]");
            }
        }

        private async Task UpdatePopularDrink(string drinkID, DrinkDetail drink)
        {
            var updateResult = await _drinksService.UpdatePopularDrinkAsync(drinkID);
            if (!updateResult.success)
            {
                await AddPopularDrink(drinkID, drink);
            }
        }

        private async Task AddPopularDrink(string drinkID, DrinkDetail drink)
        {
            var addResult = await _drinksService.CreatePopularDrinkAsync(drinkID, drink.strDrink, 1);
            if(!addResult.success)
            {
                AnsiConsole.MarkupLine($"[red]{addResult.errorMessage}[/]");
            }
        }

        private async Task HandleFavoriteDrinksMenu()
        {
            AnsiConsole.Clear();

            while (true)
            {
                var drinks = await _drinksService.GetFavoriteDrinksAsync();

                if (drinks.Count == 0)
                {
                    AnsiConsole.MarkupLine("[yellow]No favorite drinks found.[/]");
                    return;
                }

                await ShowFavoriteDrinks(drinks);

                var input = UserInput.GetFavoritesMenuOptions("Choose an option:");

                switch (input)
                {
                    case FavoritesMenuOptions.DeleteFavorite:
                        await ShowDeleteMenu();
                        break;
                    case FavoritesMenuOptions.Exit:
                        AnsiConsole.Clear();
                        return;
                }
            }
        }

        private async Task ShowFavoriteDrinks(List<Drink> drinks)
        {
            var table = new Table();
            table.AddColumn("Drink ID");
            table.AddColumn("Drink Name");

            foreach (var drink in drinks)
            {
                table.AddRow(drink.idDrink, drink.strDrink);
            }

            AnsiConsole.Write(table);
        }

        private async Task ShowDeleteMenu()
        {
            var drinkIDToDelete = UserInput.GetValidDrinkIDInput("Enter the ID of the drink to delete or 'back' to return:");
            AnsiConsole.Clear();
            if (drinkIDToDelete != null)
            {
                var result = await _drinksService.DeleteFavoriteDrinkAsync(drinkIDToDelete);
                if (result.success)
                {
                    AnsiConsole.MarkupLine($"[green]Successfully deleted drink with ID {drinkIDToDelete} from favorites.[/]");
                }
                else
                {
                    AnsiConsole.MarkupLine($"[red]{result.errorMessage}[/]");
                }
            }
        }

        private async Task HandlePopularDrinksMenu()
        {
            AnsiConsole.Clear();
            var drinks = await _drinksService.GetPopularDrinksAsync();

            if (drinks.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]No popular drinks found.[/]");
                return;
            }

            await ShowPopularDrinks(drinks);

            UserInput.PressAnyKeyToContinue();
        }

        private async Task ShowPopularDrinks(List<PopularDrink> drinks)
        {
            var table = new Table();
            table.AddColumn("Drink ID");
            table.AddColumn("Drink Name");
            table.AddColumn("Times Viewed");

            foreach (var drink in drinks)
            {
                table.AddRow(drink.DrinkID, drink.Name, drink.ViewCount.ToString());
            }

            AnsiConsole.Write(table);
        }
    }
}
