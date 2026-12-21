using System.Text.Json.Serialization;

namespace DrinksInfo.Services.ApiDtos;

internal record class CategoryDto(
    [property: JsonPropertyName("strCategory")] string Name
    );
