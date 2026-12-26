using System.Net.Http.Headers;
using Kerem.Drinks.Models;
using Newtonsoft.Json;
using Spectre.Console;

namespace Kerem.Drinks.Services ;

    public class CategoryApiService
    {
        private readonly HttpClient _httpClient;

        public CategoryApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task CategoryApiCall()
        {
            _httpClient.BaseAddress = new Uri("https://www.thecocktaildb.com/api/json/v1/1/list.php?c=list");
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            try
            {
                var json = await _httpClient.GetStringAsync(
                    _httpClient.BaseAddress);
                var resultList = JsonConvert.DeserializeObject<Category>(json);
                if (resultList.Categories != null)
                {
                    int num = 1;
                    foreach (var category in resultList.Categories)
                    {
                        Console.WriteLine($"{num} {category.StrCategory}");
                        num++;
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine("[red]Category list is empty.[/]");
                }
            }
            catch (HttpRequestException e)
            {
                AnsiConsole.WriteException(e);
            }
        }
    }