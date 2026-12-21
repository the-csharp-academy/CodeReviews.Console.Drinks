namespace DrinksInfo.Services.ServiceDtos;

internal record class DrinkDetailsDto(
    long Id,
    string Name,
    string Category,
    string IBA,
    string Alcohol,
    string Instructions,
    List<(string Ingredient, string Measure)> Ingredients,
    string ImageUrl
    );
