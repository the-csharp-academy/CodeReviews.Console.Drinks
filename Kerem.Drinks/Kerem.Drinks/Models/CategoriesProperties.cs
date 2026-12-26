using System.Text.Json.Serialization;

namespace Kerem.Drinks.Models ;

    public class CategoriesProperties
    {
        [JsonPropertyName("strCategory")] 
        public string? StrCategory { get; set; }
    }