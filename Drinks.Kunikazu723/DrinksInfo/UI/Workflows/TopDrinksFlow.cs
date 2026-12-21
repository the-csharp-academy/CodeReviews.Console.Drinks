using DrinksInfo.Services;
using DrinksInfo.Services.ServiceDtos;
using DrinksInfo.UI.InputOutput;

namespace DrinksInfo.UI.Workflows;

internal class TopDrinksFlow
{
    private readonly ConsoleDisplay _display;
    private readonly ConsolePrompts _promts;
    private readonly DrinksHistoryService _drinksHistoryService;
    private readonly DrinksApiService _drinksApiService;

    public TopDrinksFlow(ConsoleDisplay display, DrinksHistoryService drinksHistoryService, ConsolePrompts promts, DrinksApiService drinksApiService)
    {
        _display = display;
        _drinksHistoryService = drinksHistoryService;
        _promts = promts;
        _drinksApiService = drinksApiService;
    }

    internal async Task Run()
    {
        var views = _drinksHistoryService.GetAllViews();
        if (views.Count == 0)
        {
            _display.Message("No information available", Styles.Error);
            return;
        }

        _display.DisplayViewsTable(views);
        DrinkViewsDto? selectedItem = _promts.SelectionPromptForItem<DrinkViewsDto>(views, "Select one of them to see its information", (view) => view.DrinkName);
        if (selectedItem is null)
        {
            _display.Message("Could not select drink", Styles.Error);
            return;
        }
        DrinkDetailsDto? details = await _drinksApiService.GetDrinkDetailsByIdAsync(selectedItem.DrinkApiId);
        if (details is null)
        {
            _display.Message($"Sorry, could not find informations about {selectedItem.DrinkName}", Styles.Error);
            return;
        }
        _display.DisplayDrinkDetails(details);
    }
}
