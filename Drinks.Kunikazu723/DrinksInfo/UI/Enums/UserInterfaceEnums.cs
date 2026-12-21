namespace DrinksInfo.UI.Enums;

internal class UserInterfaceEnums
{
    internal enum MainMenuOptions
    {
        FavoriteDrinks,
        LookUpDrink,
        PopularDrinks,
        PreviouslyViewedDrinks,
        Exit
    }
    internal static string GetLabel(MainMenuOptions option) => option switch
    {
        MainMenuOptions.FavoriteDrinks => "Favorite Drinks",
        MainMenuOptions.LookUpDrink => "Search For Drink",
        MainMenuOptions.PopularDrinks => "View Popular Drinks",
        MainMenuOptions.PreviouslyViewedDrinks => "See Drinks History",
        MainMenuOptions.Exit => "Exit",
        _ => throw new NotImplementedException()
    };
}
