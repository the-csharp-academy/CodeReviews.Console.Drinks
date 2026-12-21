using DrinksInfo.Services;
using DrinksInfo.Services.ServiceDtos;
using DrinksInfo.UI.InputOutput;

namespace DrinksInfo.UI.Workflows;

internal class PreviousDrinksFlow
{
    private readonly DrinksHistoryService _drinksHistoryService;
    private readonly ConsoleDisplay _display;

    internal PreviousDrinksFlow(DrinksHistoryService drinksHistoryDao, ConsoleDisplay display)
    {
        _drinksHistoryService = drinksHistoryDao;
        _display = display;
    }

    internal void Run()
    {
        List<DrinksHistoryDto> drinksHistoryItems = _drinksHistoryService.GetAllItems();
        if (drinksHistoryItems.Count == 0)
        {
            _display.Message("Empty history", Styles.Error);
            return;
        }
        _display.DisplayHistoryTable(drinksHistoryItems);
    }


}
