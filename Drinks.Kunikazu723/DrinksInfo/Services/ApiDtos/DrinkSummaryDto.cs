using System.Text.Json.Serialization;

namespace DrinksInfo.Services.ApiDtos;

internal record class DrinkSummaryDto(
    [property: JsonPropertyName("idDrink")] int Id,
    [property: JsonPropertyName("strDrink")] string Name,
    [property: JsonPropertyName("strDrinkThumb")] Uri DrinkPictureUrl
    )
{
}
