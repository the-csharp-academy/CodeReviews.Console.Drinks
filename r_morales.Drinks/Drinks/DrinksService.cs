using Drinks_Info.Data;
using Drinks_Info.Models;
using System.Net.Http.Json;

namespace Drinks_Info.Services
{
    public class DrinksService
    {
        private readonly HttpClient _client;
        private readonly DrinksRepository _drinksRepository;

        public DrinksService(HttpClient client, DrinksRepository drinksRepository)
        {
            _client = client;
            _drinksRepository = drinksRepository;
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            var categories = await _client.GetFromJsonAsync<Categories>("list.php?c=list");

            return categories?.CategoriesList ?? new List<Category>();
        }

        public async Task<List<Drink>> GetDrinksByCategoryAsync(string category)
        {
            var drinks = await _client.GetFromJsonAsync<Drinks>($"filter.php?c={Uri.EscapeDataString(category)}");

            return drinks?.DrinksList ?? new List<Drink>();
        }

        public async Task<List<DrinkDetail>> GetDrinkDetailAsync(string drink)
        {
            var drinkDetail = await _client.GetFromJsonAsync<DrinkDetailObject>($"lookup.php?i={drink}");

            return drinkDetail?.DrinkDetailList ?? new List<DrinkDetail>();
        }

        public async Task<(Drink? drink, string errorMessage)> GetFavoriteDrinkByID(string drinkID)
        {
            var drink = await _drinksRepository.GetFavoriteDrinkByID(drinkID);

            if (drink == null)
            {
                return (null, $"No drink found with ID {drinkID}");
            }

            return (drink, "");
        }

        public async Task<(bool success, string errorMessage)> CreateFavoriteDrinkAsync(string drinkID, string drinkName)
        {
            var drinks = await _drinksRepository.GetFavoriteDrinksAsync();

            bool drinkExists = drinks.Any(d => d.idDrink == drinkID);
            if (drinkExists)
            {
                return (false, "Drink is already in favorites.");
            }

            await _drinksRepository.CreateFavoriteDrinkAsync(drinkID, drinkName);
            return (true, "");
        }

        public async Task<(bool success, string errorMessage)> DeleteFavoriteDrinkAsync(string drinkID)
        {
            var drink = await _drinksRepository.GetFavoriteDrinkByID(drinkID);
            
            if (drink == null)
            {
                return (false, $"Drink ID {drinkID} not found in favorites");
            }

            await _drinksRepository.DeleteFavoriteDrinkAsync(drinkID);
            return (true, "");
        }

        public async Task<(bool success, string errorMessage)> CreatePopularDrinkAsync(string drinkID, string drinkName, int viewCount)
        {
            var drinks = await _drinksRepository.GetPopularDrinksAsync();

            bool drinkExists = drinks.Any(d => d.DrinkID == drinkID);
            if (drinkExists)
            {
                return (false, "Drink is already in popular.");
            }

            await _drinksRepository.CreatePopularDrinkAsync(drinkID, drinkName, viewCount);
            return (true, "");
        }

        public async Task<(bool success, string errorMessage)> UpdatePopularDrinkAsync(string drinkID)
        {
            var drink = await _drinksRepository.GetPopularDrinkByIDAsync(drinkID);

            if (drink == null)
            {
                return (false, $"No drink found with ID {drinkID}");
            }

            drink.ViewCount++;

            await _drinksRepository.UpdatePopularDrinkAsync(drink.DrinkID, drink.ViewCount);
            return (true, "");
        }

        public async Task<(PopularDrink? drink, string errorMessage)> GetPopularDrinkByID(string drinkID)
        {
            var drink = await _drinksRepository.GetPopularDrinkByIDAsync(drinkID);

            if(drink == null)
            {
                return (null, $"No drink found with ID {drinkID}");
            }

            return (drink, "");
        }

        public async Task<List<Drink>> GetFavoriteDrinksAsync() => await _drinksRepository.GetFavoriteDrinksAsync();
        public async Task<List<PopularDrink>> GetPopularDrinksAsync() => await _drinksRepository.GetPopularDrinksAsync();
    }
}
