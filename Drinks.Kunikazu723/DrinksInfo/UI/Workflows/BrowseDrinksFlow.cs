using DrinksInfo.Services;
using DrinksInfo.Services.ApiDtos;
using DrinksInfo.Services.ServiceDtos;
using DrinksInfo.UI.InputOutput;

namespace DrinksInfo.UI.Workflows;

internal class BrowseDrinksFlow
{
    private readonly DrinksApiService _drinksService;
    private readonly FavoriteDrinksService _favoriteDrinksService;
    private readonly ConsolePrompts _prompts;
    private readonly ConsoleDisplay _display;
    public BrowseDrinksFlow(DrinksApiService drinksService, ConsolePrompts prompts, ConsoleDisplay display, FavoriteDrinksService favoriteDrinksService)
    {
        _drinksService = drinksService;
        _prompts = prompts;
        _display = display;
        _favoriteDrinksService = favoriteDrinksService;
    }

    internal async Task Run()
    {
        var categoryNames = await _drinksService.GetCategoriesNamesAsync();
        var categoryChoice = _prompts.SelectionPromptForItem(categoryNames, "Select category");
        if (categoryChoice is null)
        {
            _display.Message("No categories available", Styles.Error);
            return;
        }

        var drinksSummaries = await _drinksService.GetDrinksSummariesByCategoryAsync(categoryChoice);
        if (drinksSummaries.Count == 0)
        {
            _display.Message("Drinks names are not available", Styles.Error);
            return;
        }

        DrinkSummaryDto? chosenDrink = _prompts.SelectionPromptForItem(drinksSummaries, "Select Drink", (drink) => drink.Name);
        if (chosenDrink is null)
        {
            _display.Message("Error: Could not display drinks selection prompt", Styles.Error);
            return;
        }

        DrinkDetailsDto? drinkDetails = await _drinksService.GetDrinkDetailsByIdAsync(chosenDrink.Id);
        if (drinkDetails is null)
        {
            _display.Message($"Drink details for {chosenDrink.Name} is not available", Styles.Error);
            return;
        }

        _display.DisplayDrinkDetails(drinkDetails);
        var addToFavorites = _prompts.ConfirmationPrompt("Add Drink to favorites?");
        if (addToFavorites)
        {
            var result = _favoriteDrinksService.AddDrinkToFavorites(chosenDrink);
            switch (result)
            {
                case FavoriteDrinksService.AddToFavoritesResult.Success:
                    _display.Message($"Drink {chosenDrink.Name} successfully added to Favorites list", Styles.Success);
                    break;
                case FavoriteDrinksService.AddToFavoritesResult.Failure:
                    _display.Message($"Failed to add drink to Favorites list", Styles.Error);
                    break;
                case FavoriteDrinksService.AddToFavoritesResult.AlreadyFavorited:
                    _display.Message($"{chosenDrink.Name} is already in Favorites List", Styles.Error);
                    break;
                default:
                    throw new NotImplementedException();
            }
        }
    }

}
