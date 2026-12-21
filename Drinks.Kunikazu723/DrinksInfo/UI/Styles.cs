using Spectre.Console;

namespace DrinksInfo.UI;

internal static class Styles
{
    public static readonly Style Error = new Style(
    foreground: Color.Red,
    decoration: Decoration.Bold
    );
    public static readonly Style Success = new Style(
        foreground: Color.Green,
        decoration: Decoration.Bold
        );
    public static readonly Style Prompt = new Style(
        foreground: Color.Yellow,
        decoration: Decoration.Bold
        );
    public static readonly Style Hint = new Style(
        foreground: Color.Grey,
        decoration: Decoration.Bold
        );
    public static readonly Style Strong = new Style(
        foreground: Color.Blue,
        decoration: Decoration.Bold
        );
}
