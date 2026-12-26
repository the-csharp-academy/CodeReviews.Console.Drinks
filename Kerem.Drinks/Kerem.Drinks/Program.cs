using Kerem.Drinks.Services;
using Spectre.Console;

namespace Kerem.Drinks;

public static class Program
{
    public static async Task Main()
    {
        {
            AnsiConsole.Write(new FigletText("C# Bar"));
            bool runProgram = true;
            while (runProgram)
            {
                HttpClient client = new HttpClient();
                Console.WriteLine(" ");
                AnsiConsole.MarkupLine($"[bold blue]Please select a category: (or 12 to exit)[/]");
                CategoryApiService categoryApiService = new CategoryApiService(client);
                await categoryApiService.CategoryApiCall();
                string selectedCategory = Console.ReadLine() ?? " ";
                client.Dispose();
                if (int.TryParse(selectedCategory, out int selectedCategoryInt))
                {
                    switch (selectedCategoryInt)
                    {
                        case 1:
                            AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                            client = new HttpClient();
                            DrinkByCategoryApiService drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                            List<string> drinks = new List<string>();
                            await drinkByCategoryApiService.GetDrinkAsync("Beer", drinks);
                            client.Dispose();
                            string selectedDrink = Console.ReadLine() ?? " ";
                            if (String.IsNullOrEmpty(selectedDrink) || !drinks.Contains(selectedDrink))
                            {
                                AnsiConsole.MarkupLine($"[red]Invalid choice of drink[/]");
                                break;
                            }
                            else
                            {
                                client = new HttpClient();
                                DrinkDetailsApiService drinkDetailsApiService = new DrinkDetailsApiService(client);
                                await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                client.Dispose();
                                break;
                            }
                        case 2:
                            AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                            client = new HttpClient();
                            drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                            drinks = new List<string>();
                            await drinkByCategoryApiService.GetDrinkAsync("Cocktail", drinks);
                            client.Dispose();
                            selectedDrink = Console.ReadLine();
                            if (String.IsNullOrEmpty(selectedDrink) || !drinks.Contains(selectedDrink))
                            {
                                AnsiConsole.MarkupLine($"[red]Invalid choice of drink[/]");
                                break;
                            }
                            else
                            {
                                client = new HttpClient();
                                DrinkDetailsApiService drinkDetailsApiService = new DrinkDetailsApiService(client);
                                await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                client.Dispose();
                                break;
                            }

                        case 3:
                            AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                            client = new HttpClient();
                            drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                            drinks = new List<string>();
                            await drinkByCategoryApiService.GetDrinkAsync("Cocoa", drinks);
                            client.Dispose();
                            selectedDrink = Console.ReadLine();
                            if (String.IsNullOrEmpty(selectedDrink) || !drinks.Contains(selectedDrink))
                            {
                                AnsiConsole.MarkupLine($"[red]Invalid choice of drink[/]");
                                break;
                            }
                            else
                            {
                                client = new HttpClient();
                                DrinkDetailsApiService drinkDetailsApiService = new DrinkDetailsApiService(client);
                                await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                client.Dispose();
                                break;
                            }
                        case 4:
                            AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                            client = new HttpClient();
                            drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                            drinks = new List<string>();
                            await drinkByCategoryApiService.GetDrinkAsync("Coffee / Tea", drinks);
                            client.Dispose();
                            selectedDrink = Console.ReadLine();
                            if (String.IsNullOrEmpty(selectedDrink) || !drinks.Contains(selectedDrink))
                            {
                                AnsiConsole.MarkupLine($"[red]Invalid choice of drink[/]");
                                break;
                            }
                            else
                            {
                                client = new HttpClient();
                                DrinkDetailsApiService drinkDetailsApiService = new DrinkDetailsApiService(client);
                                await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                client.Dispose();
                                break;
                            }
                        case 5:
                            AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                            client = new HttpClient();
                            drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                            drinks = new List<string>();
                            await drinkByCategoryApiService.GetDrinkAsync("Homemade Liqueur", drinks);
                            client.Dispose();
                            selectedDrink = Console.ReadLine();
                            if (String.IsNullOrEmpty(selectedDrink) || !drinks.Contains(selectedDrink))
                            {
                                AnsiConsole.MarkupLine($"[red]Invalid choice of drink[/]");
                                break;
                            }
                            else
                            {
                                client = new HttpClient();
                                DrinkDetailsApiService drinkDetailsApiService = new DrinkDetailsApiService(client);
                                await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                client.Dispose();
                                break;
                            }
                        case 6:
                            AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                            client = new HttpClient();
                            drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                            drinks = new List<string>();
                            await drinkByCategoryApiService.GetDrinkAsync("Ordinary Drink", drinks);
                            client.Dispose();
                            selectedDrink = Console.ReadLine();
                            if (String.IsNullOrEmpty(selectedDrink) || !drinks.Contains(selectedDrink))
                            {
                                AnsiConsole.MarkupLine($"[red]Invalid choice of drink[/]");
                                break;
                            }
                            else
                            {
                                client = new HttpClient();
                                DrinkDetailsApiService drinkDetailsApiService = new DrinkDetailsApiService(client);
                                await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                client.Dispose();
                                break;
                            }
                        case 7:
                            AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                            client = new HttpClient();
                            drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                            drinks = new List<string>();
                            await drinkByCategoryApiService.GetDrinkAsync("Other / Unknown", drinks);
                            client.Dispose();
                            selectedDrink = Console.ReadLine();
                            if (String.IsNullOrEmpty(selectedDrink) || !drinks.Contains(selectedDrink))
                            {
                                AnsiConsole.MarkupLine($"[red]Invalid choice of drink[/]");
                                break;
                            }
                            else
                            {
                                client = new HttpClient();
                                DrinkDetailsApiService drinkDetailsApiService = new DrinkDetailsApiService(client);
                                await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                client.Dispose();
                                break;
                            }
                        case 8:
                            AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                            client = new HttpClient();
                            drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                            drinks = new List<string>();
                            await drinkByCategoryApiService.GetDrinkAsync("Punch / Party Drink", drinks);
                            client.Dispose();
                            selectedDrink = Console.ReadLine();
                            if (String.IsNullOrEmpty(selectedDrink) || !drinks.Contains(selectedDrink))
                            {
                                AnsiConsole.MarkupLine($"[red]Invalid choice of drink[/]");
                                break;
                            }
                            else
                            {
                                client = new HttpClient();
                                DrinkDetailsApiService drinkDetailsApiService = new DrinkDetailsApiService(client);
                                await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                client.Dispose();
                                break;
                            }
                        case 9:
                            AnsiConsole.MarkupLine($"[bold blue]Please select a drink by typing the name:[/]");
                            client = new HttpClient();
                            drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                            drinks = new List<string>();
                            await drinkByCategoryApiService.GetDrinkAsync("Shake", drinks);
                            client.Dispose();
                            selectedDrink = Console.ReadLine();
                            if (String.IsNullOrEmpty(selectedDrink) || !drinks.Contains(selectedDrink))
                            {
                                AnsiConsole.MarkupLine($"[red]Invalid choice of drink[/]");
                                break;
                            }
                            else
                            {
                                client = new HttpClient();
                                DrinkDetailsApiService drinkDetailsApiService = new DrinkDetailsApiService(client);
                                await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                client.Dispose();
                                break;
                            }
                        case 10:
                            AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                            client = new HttpClient();
                            drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                            drinks = new List<string>();
                            await drinkByCategoryApiService.GetDrinkAsync("Shot", drinks);
                            client.Dispose();
                            selectedDrink = Console.ReadLine();
                            if (String.IsNullOrEmpty(selectedDrink) || !drinks.Contains(selectedDrink))
                            {
                                AnsiConsole.MarkupLine($"[red]Invalid choice of drink[/]");
                                break;
                            }
                            else
                            {
                                client = new HttpClient();
                                DrinkDetailsApiService drinkDetailsApiService = new DrinkDetailsApiService(client);
                                await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                client.Dispose();
                                break;
                            }
                        case 11:
                            AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                            client = new HttpClient();
                            drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                            drinks = new List<string>();
                            await drinkByCategoryApiService.GetDrinkAsync("Soft Drink", drinks);
                            client.Dispose();
                            selectedDrink = Console.ReadLine();
                            if (String.IsNullOrEmpty(selectedDrink) || !drinks.Contains(selectedDrink))
                            {
                                AnsiConsole.MarkupLine($"[red]Invalid choice of drink[/]");
                                break;
                            }
                            else
                            {
                                client = new HttpClient();
                                DrinkDetailsApiService drinkDetailsApiService = new DrinkDetailsApiService(client);
                                await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                client.Dispose();
                                break;
                            }
                        case 12:
                            runProgram = false;
                            AnsiConsole.MarkupLine($"[bold blue]Goodbye![/]");
                            break;
                        default:
                            AnsiConsole.MarkupLine($"[red]The number of selected category is invalid.[/]");
                            break;
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine($"[red]Invalid choice![/]");
                }
            }
        }
    }
}
