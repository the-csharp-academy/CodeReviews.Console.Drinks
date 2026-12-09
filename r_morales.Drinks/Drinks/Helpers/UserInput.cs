using Drinks_Info.Models;
using Drinks_Info.UI.Enums;
using Spectre.Console;

namespace Drinks_Info.Helpers
{
    public static class UserInput
    {
        public static string GetCategoryInput(string prompt, List<Category> categories)
        {
            var choices = categories.Select(category => category.strCategory).Append("Exit");
            return AnsiConsole.Prompt(new SelectionPrompt<string>()
                        .Title(prompt)
                        .AddChoices(choices));
        }

        public static MainMenuOptions GetMainMenuOptions(string prompt)
        {
            return AnsiConsole.Prompt(new SelectionPrompt<MainMenuOptions>()
                        .Title(prompt)
                        .AddChoices(Enum.GetValues<MainMenuOptions>())
                        .UseConverter(choice => choice switch
                        {
                            MainMenuOptions.ShowCategories => "Show Categories",
                            MainMenuOptions.ShowFavorites => "Show Favorites",
                            MainMenuOptions.ShowPopular => "Show Popular Drinks",
                            MainMenuOptions.Exit => "Exit",
                            _ => choice.ToString()
                        }));
        }

        public static FavoritesMenuOptions GetFavoritesMenuOptions(string prompt)
        {
            return AnsiConsole.Prompt(new SelectionPrompt<FavoritesMenuOptions>()
                        .Title(prompt)
                        .AddChoices(Enum.GetValues<FavoritesMenuOptions>())
                        .UseConverter(choice => choice switch
                        {
                            FavoritesMenuOptions.DeleteFavorite => "Delete Favorite",
                            FavoritesMenuOptions.Exit => "Exit",
                            _ => choice.ToString()
                        }));
        }

        public static DrinkDetailMenuOptions GetDrinkDetailMenuOptions(string prompt, bool isFavorite)
        {
            var choices = isFavorite ? new[] { DrinkDetailMenuOptions.RemoveFromFavorites, DrinkDetailMenuOptions.Back } : new[] { DrinkDetailMenuOptions.AddToFavorites, DrinkDetailMenuOptions.Back };

            return AnsiConsole.Prompt(new SelectionPrompt<DrinkDetailMenuOptions>()
                .Title(prompt)
                .AddChoices(choices)
                .UseConverter(choice => choice switch
                {
                    DrinkDetailMenuOptions.AddToFavorites => "Add to Favorites",
                    DrinkDetailMenuOptions.RemoveFromFavorites => "Remove from Favorites",
                    DrinkDetailMenuOptions.Back => "Back",
                    _ => choice.ToString()
                }));
        }

        public static string? GetValidDrinkIDInput(string prompt)
        {
            while (true)
            {
                var input = AnsiConsole.Ask<string>(prompt);

                if (input.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }
                else if (Validator.IsValidDrinkID(input.Trim()))
                {
                    return input.Trim();
                }

                AnsiConsole.MarkupLine("[red]Input cannot be empty or contain invalid characters. Please try again.[/]");
            }
        }

        public static void PressAnyKeyToContinue()
        {
            AnsiConsole.WriteLine("Press any key to continue");
            AnsiConsole.Console.Input.ReadKey(false);
            AnsiConsole.Clear();
        }
    }
}