using DrinksInfo.Daos;
using DrinksInfo.Daos.Models;
using DrinksInfo.Services.ServiceDtos;

namespace DrinksInfo.Services;

internal class DrinksHistoryService
{
    private readonly DrinksHistoryDao _dao;

    internal enum Status
    {
        Success,
        Failure
    }

    public DrinksHistoryService(DrinksHistoryDao dao)
    {
        _dao = dao;
    }

    internal Status InsertItem(DrinksHistoryModel item)
    {
        if (_dao.InsertItem(item) == 0)
        {
            return Status.Failure;
        }
        return Status.Success;
    }

    internal List<DrinksHistoryDto> GetAllItems()
    {
        return _dao.GetAllItems()
            .Select(drinkHistory => new DrinksHistoryDto
            {
                Drinkname = drinkHistory.DrinkName,
                CreatedAt = drinkHistory.CreatedAt
            })
            .OrderByDescending(drinkHistory => drinkHistory.CreatedAt)
            .ToList();
    }
    internal List<DrinkViewsDto> GetAllViews()
    {
        return _dao.GetAllViews();
    }
}
