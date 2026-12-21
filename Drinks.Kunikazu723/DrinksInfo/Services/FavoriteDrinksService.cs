using DrinksInfo.Daos;
using DrinksInfo.Daos.Models;
using DrinksInfo.Services.ApiDtos;
using DrinksInfo.Services.ServiceDtos;
using Microsoft.Data.Sqlite;

namespace DrinksInfo.Services;

internal class FavoriteDrinksService
{
    private readonly FavoriteDrinksDao _favoriteDrinksDao;

    public FavoriteDrinksService(FavoriteDrinksDao favoriteDrinksDao)
    {
        _favoriteDrinksDao = favoriteDrinksDao;
    }
    internal enum AddToFavoritesResult
    {
        Success,
        Failure,
        AlreadyFavorited
    }
    internal List<FavoriteDrinksDto> GetAllItems()
    {
        return _favoriteDrinksDao.GetAllItems()
            .Select(item => new FavoriteDrinksDto { ApiId = item.ApiId, Id = item.Id, Name = item.Name })
            .ToList();
    }

    internal bool DeleteItemById(long id)
    {
        return _favoriteDrinksDao.DeleteItemById(id);
    }

    internal AddToFavoritesResult AddDrinkToFavorites(DrinkSummaryDto drink)
    {
        var drinkModel = new FavoriteDrinksModel()
        {
            ApiId = drink.Id,
            Name = drink.Name,
            CreatedAt = DateTime.Now,
        };

        try
        {
            var affectedRows = _favoriteDrinksDao.InsertItem(drinkModel);
            if (affectedRows == 0)
            {
                return AddToFavoritesResult.Failure;
            }
            else
            {
                return AddToFavoritesResult.Success;
            }

        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            return AddToFavoritesResult.AlreadyFavorited;
        }
    }
}
