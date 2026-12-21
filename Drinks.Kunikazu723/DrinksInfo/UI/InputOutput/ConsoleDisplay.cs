using DrinksInfo.Services.ServiceDtos;
using Spectre.Console;

namespace DrinksInfo.UI.InputOutput;

internal class ConsoleDisplay
{

    internal void DisplayDrinkDetails(DrinkDetailsDto drink)
    {
        AnsiConsole.MarkupLine($"[bold blue]Drink:[/] {drink.Name}");
        AnsiConsole.MarkupLine($"[bold blue]Category:[/] {drink.Category}");
        AnsiConsole.MarkupLine($"[bold blue]IBA:[/] {drink.IBA}");
        AnsiConsole.MarkupLine($"[bold blue]Alcohol Category:[/] {drink.Alcohol}");
        AnsiConsole.MarkupLine($"[bold blue]Ingredients:[/] ");
        foreach ((string Ingredient, string Measure) in drink.Ingredients)
        {
            AnsiConsole.MarkupLine($"\t{Ingredient}: {Measure}");
        }
        AnsiConsole.MarkupLine($"[bold blue]Instructions:[/] \n\t{drink.Instructions}");
    }
    internal void Banner(string text, Color color, bool clearConsole = true)
    {
        if (clearConsole)
        {
            Console.SetCursorPosition(0, 0);
            Console.Clear();
        }
        AnsiConsole.Write(
            new FigletText(text)
            .Color(color));
    }
    internal void Message(string message, Style style)
    {
        AnsiConsole.Write(new Text(message, style));
        Console.WriteLine();
    }

    internal void DisplayViewsTable(List<DrinkViewsDto> views)
    {
        var table = new Table()
            .Title("Most Popular Drinks")
            .AddColumns("Drink", "Views");
        foreach (var item in views)
        {
            table.AddRow(item.DrinkName, item.Views.ToString());
        }
        AnsiConsole.Write(table);
    }

    internal void DisplayHistoryTable(List<DrinksHistoryDto> items)
    {
        int itemsPerPage = 10;
        int currentPage = 1;
        int totalPages = (int)Math.Ceiling((items.Count / (double)itemsPerPage));

        var cursorPos = Console.GetCursorPosition();
        while (true)
        {
            var table = new Table()
                .AddColumns("Drink Name", "Access Date");

            IEnumerable<DrinksHistoryDto> paginatedItems = items
                .Skip(itemsPerPage * (currentPage - 1))
                .Take(itemsPerPage);
            foreach (DrinksHistoryDto item in paginatedItems)
            {
                table.AddRow(item.Drinkname, item.CreatedAt.ToString());
            }
            Console.SetCursorPosition(cursorPos.Left, cursorPos.Top);
            Console.Write("\x1b[0J");
            AnsiConsole.Write(table);

            Message("LEFT and RIGHT arrows to navigate between Pages\nESC to leave", Styles.Hint);
            var key = Console.ReadKey(intercept: true).Key;
            if (key == ConsoleKey.LeftArrow && currentPage > 1)
            {
                currentPage--;
            }
            else if (key == ConsoleKey.RightArrow && currentPage < totalPages)
            {
                currentPage++;
            }
            else if (key == ConsoleKey.Escape)
            {
                return;
            }
        }



    }
}
