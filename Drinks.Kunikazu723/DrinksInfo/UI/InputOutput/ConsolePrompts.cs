using Spectre.Console;

namespace DrinksInfo.UI.InputOutput;

internal class ConsolePrompts
{
    internal T GetUserEnum<T>(string promptTitle, Func<T, string> converter) where T : struct, Enum
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<T>()
            .Title($"[{Styles.Prompt.ToMarkup()}]" + promptTitle + "[/]")
            .AddChoices(Enum.GetValues<T>())
            .UseConverter(converter));
    }
    internal T? SelectionPromptForItem<T>(IEnumerable<T> choices, string promptTitle, Func<T, string> converter) where T : notnull
    {
        if (choices.Count() == 0)
        {
            return default;
        }
        return AnsiConsole.Prompt(
            new SelectionPrompt<T>()
                .Title($"[{Styles.Prompt.ToMarkup()}]" + promptTitle + "[/]")
                .PageSize(20)
                .EnableSearch()
                .SearchPlaceholderText("Type to seach")
                .AddChoices(choices)
                .UseConverter(converter));
    }
    internal string? SelectionPromptForItem(IEnumerable<string> choices, string promptTitle)
    {
        return SelectionPromptForItem(choices, promptTitle, (name) => name);
    }

    internal bool ConfirmationPrompt(string prompt, bool defaultValue = false)
    {
        return AnsiConsole.Confirm($"[{Styles.Prompt.ToMarkup()}]" + prompt + "[/]", defaultValue);
    }
    internal void Intermission()
    {
        AnsiConsole.Write(new Text("Press Any Key to Continue", Styles.Hint));
        Console.ReadKey();
    }
}
