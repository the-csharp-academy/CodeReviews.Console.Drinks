using System.Net.Http.Headers;
using Kerem.Drinks.Models;
using Newtonsoft.Json;
using Spectre.Console;

namespace Kerem.Drinks.Services ;

    public class DrinkByCategoryApiService
    {
        private readonly HttpClient _httpClient;
        public DrinkByCategoryApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task GetDrinkAsync(string name, List<string> drinks)
        {
            _httpClient.BaseAddress = new Uri($"https://www.thecocktaildb.com/api/json/v1/1/filter.php?c={name}");
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            try
            {
                var json = await _httpClient.GetStringAsync(
                    _httpClient.BaseAddress);
                var resultList = JsonConvert.DeserializeObject<Drink>(json);
                int num = 1;
                if (resultList.Properties != null)
                {
                    foreach (var property in resultList.Properties)
                    {
                        Console.WriteLine($"{num}: {property.Name}");
                        drinks.Add(property.Name);
                        num++;
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine($"[red]Result is empty[/]");
                }

            }
            catch (HttpRequestException e)
            {
                AnsiConsole.MarkupLine($"[red]{e.Message}[/]");
            }
        }
    }