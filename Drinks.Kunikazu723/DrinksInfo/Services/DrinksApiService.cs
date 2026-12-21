using DrinksInfo.Daos;
using DrinksInfo.Daos.Models;
using DrinksInfo.Services.ApiDtos;
using DrinksInfo.Services.ServiceDtos;
using System.Net.Http.Json;

namespace DrinksInfo.Services;

internal class DrinksApiService
{
    private readonly HttpClient _httpClient;
    private readonly DrinksHistoryDao _drinksHistoryDao;
    internal DrinksApiService(HttpClient httpClient, DrinksHistoryDao drinksHistoryDao)
    {
        _httpClient = httpClient;
        _drinksHistoryDao = drinksHistoryDao;
    }

    internal async Task<List<string>> GetCategoriesNamesAsync()
    {
        var drinksResponse = await _httpClient.GetFromJsonAsync<DrinksReponseDto<CategoryDto>>("list.php?c=list");
        if (drinksResponse is null)
        {
            return new();
        }

        return drinksResponse.Objects
            .Select(category => category.Name)
            .ToList();
    }

    internal async Task<List<DrinkSummaryDto>> GetDrinksSummariesByCategoryAsync(string categoryName)
    {
        var drinksResponse = await _httpClient.GetFromJsonAsync<DrinksReponseDto<DrinkSummaryDto>>($"filter.php?c={Uri.EscapeDataString(categoryName)}");
        if (drinksResponse is null)
            return new();

        return drinksResponse.Objects;
    }

    internal async Task<DrinkDetailsDto?> GetDrinkDetailsByIdAsync(long drinkId)
    {
        var notAvailable = "N/A";
        var drinksResponse = await _httpClient.GetFromJsonAsync<DrinksReponseDto<Dictionary<string, string>>>($"lookup.php?i={drinkId}");
        if (drinksResponse is null)
            return null;
        var plainDrink = drinksResponse.Objects[0];
        if (plainDrink is null)
            return null;

        var mappedDrink = new DrinkDetailsDto(
            Id: drinkId,
            Name: plainDrink["strDrink"] ?? notAvailable,
            Category: plainDrink["strCategory"] ?? notAvailable,
            IBA: plainDrink["strIBA"] ?? notAvailable,
            Alcohol: plainDrink["strAlcoholic"] ?? notAvailable,
            Instructions: plainDrink["strInstructions"] ?? notAvailable,
            ImageUrl: plainDrink["strImageSource"] ?? notAvailable,
            Ingredients: new List<(string, string)>()
            );
        for (int i = 1; i <= 15; i++)
        {
            var ingredient = plainDrink[$"strIngredient{i}"];
            var measure = plainDrink[$"strMeasure{i}"];
            if (string.IsNullOrEmpty(ingredient) && string.IsNullOrEmpty(measure))
            {
                continue;
            }
            mappedDrink.Ingredients.Add(
                (ingredient ?? "N/A", measure ?? "N/A")
                );
        }
        DrinksHistoryModel historyModel = new()
        {
            DrinkApiId = mappedDrink.Id,
            DrinkName = mappedDrink.Name,
            CreatedAt = DateTime.Now
        };
        _drinksHistoryDao.InsertItem(historyModel);
        return mappedDrink;
    }
}
