using System.Net.Http.Headers;
using Kerem.Drinks.Models;
using Newtonsoft.Json;
using Spectre.Console;

namespace Kerem.Drinks.Services;

public class DrinkDetailsApiService
{
    private readonly HttpClient _httpClient;

    public DrinkDetailsApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task GetDrinkDetailsAsync(string name)
    {
        _httpClient.BaseAddress = new Uri($"https://www.thecocktaildb.com/api/json/v1/1/search.php?s={name}");
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        try
        {
            var json = await _httpClient.GetStringAsync(_httpClient.BaseAddress);
            var resultList = JsonConvert.DeserializeObject<DrinkDetails>(json);
            var sortedIngredientList = SortedIngredientList(resultList);
            if (resultList.DrinkDetailsProperties != null)
            {
                foreach (var property in resultList.DrinkDetailsProperties)
                {
   
                    Console.WriteLine(
                        $"This one is called {property.Name}, you would categorize it as a {property.Category} and use a {property
                            .Glass} to enjoy it");
                    foreach (var ingredient in sortedIngredientList)
                    {
                        Console.WriteLine(ingredient);
                    }
                    Console.WriteLine(" ");
                }
            }
            else
            {
                AnsiConsole.MarkupLine("[red]There are no results for this category.[/]");
            }
        }
        catch (HttpRequestException e)
        {
            AnsiConsole.WriteException(e);
        }
    }

    public List<string> SortedIngredientList(DrinkDetails drinkDetails)
    {
        List<string> drinks = new List<string>();
        foreach (var property in drinkDetails.DrinkDetailsProperties)
        {
            if (property.Ingredient1 != null)
            {
                drinks.Add(property.Ingredient1);
            }
            if (property.Ingredient2 != null)
            {
                drinks.Add(property.Ingredient2);
            }
            if (property.Ingredient3 != null)
            {
                drinks.Add(property.Ingredient3);
            }
            if (property.Ingredient4 != null)
            {
                drinks.Add(property.Ingredient4);
            }
            if (property.Ingredient5 != null)
            {
                drinks.Add(property.Ingredient5);
            }
            if (property.Ingredient6 != null)
            {
                drinks.Add(property.Ingredient6);
            }
            if (property.Ingredient7 != null)
            {
                drinks.Add(property.Ingredient7);
            }
            if (property.Ingredient8 != null)
            {
                drinks.Add(property.Ingredient8);
            }
            if (property.Ingredient9 != null)
            {
                drinks.Add(property.Ingredient9);
            }
            if (property.Ingredient10 != null)
            {
                drinks.Add(property.Ingredient10);
            }
            if (property.Ingredient11 != null)
            {
                drinks.Add(property.Ingredient11);
            }
            if (property.Ingredient12 != null)
            {
                drinks.Add(property.Ingredient12);
            }
            if (property.Ingredient13 != null)
            {
                drinks.Add(property.Ingredient13);
            }
            if (property.Ingredient14 != null)
            {
                drinks.Add(property.Ingredient14);
            }
            if (property.Ingredient15 != null)
            {
                drinks.Add(property.Ingredient15);
            }
        }
        return drinks;
    }
}