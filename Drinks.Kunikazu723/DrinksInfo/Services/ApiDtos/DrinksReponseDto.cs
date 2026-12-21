using System.Text.Json.Serialization;

namespace DrinksInfo.Services.ApiDtos;

internal record class DrinksReponseDto<T>(
    [property: JsonPropertyName("drinks")] List<T> Objects
    );
