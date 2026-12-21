using DrinksInfo.Services;
using DrinksInfo.Services.ServiceDtos;
using DrinksInfo.UI.InputOutput;

namespace DrinksInfo.UI.Workflows;

internal class FavoriteDrinksFlow
{
    private readonly ConsolePrompts _prompts;
    private readonly ConsoleDisplay _display;
    private readonly FavoriteDrinksService _favoriteDrinksService;
    private readonly DrinksApiService _drinksService;

    public FavoriteDrinksFlow(ConsoleDisplay display, ConsolePrompts prompts, FavoriteDrinksService favoriteDrinksService, DrinksApiService drinksService)
    {
        _display = display;
        _prompts = prompts;
        _favoriteDrinksService = favoriteDrinksService;
        _drinksService = drinksService;
    }

    internal async Task Run()
    {
        List<FavoriteDrinksDto> favoriteDrinks = _favoriteDrinksService.GetAllItems();
        if (favoriteDrinks.Count == 0)
        {
            _display.Message("Favorite drinks list is empty", Styles.Error);
            return;
        }

        FavoriteDrinksDto? choice = _prompts.SelectionPromptForItem(favoriteDrinks, "Select favorite drink", (drink) => drink.Name);
        if (choice is null)
        {
            _display.Message("Error: Could not display choice prompt", Styles.Error);
            return;
        }

        var drinkDetails = await _drinksService.GetDrinkDetailsByIdAsync(choice.ApiId);
        if (drinkDetails is null)
        {
            _display.Message($"Sorry, details about drink {choice.Name} could not be found", Styles.Error);
            return;
        }
        _display.DisplayDrinkDetails(drinkDetails);
        var removeFromFavorites = _prompts.ConfirmationPrompt("Remove from favorites?");
        if (removeFromFavorites)
        {

            if (_favoriteDrinksService.DeleteItemById(choice.Id))
            {
                _display.Message($"Successfully removed {choice.Name} from Favorites list", Styles.Success);
            }
        }
    }
}
