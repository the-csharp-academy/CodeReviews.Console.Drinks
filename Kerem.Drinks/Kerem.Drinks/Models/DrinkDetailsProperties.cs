using Newtonsoft.Json;

namespace Kerem.Drinks.Models ;

    public class DrinkDetailsProperties
    {
        [JsonProperty("strCategory")]
        public string? Category { get; set; }
        [JsonProperty("strDrink")]
        public string? Name { get; set; }
        [JsonProperty("strGlass")]
        public string? Glass { get; set; }
        
        [JsonProperty("strIngredient1")]
        public string? Ingredient1 { get; set; }
        [JsonProperty("strIngredient2")]
        public string? Ingredient2 { get; set; }
        [JsonProperty("strIngredient3")]
        public string? Ingredient3 { get; set; }
        [JsonProperty("strIngredient4")]
        public string? Ingredient4 { get; set; }
        [JsonProperty("strIngredient5")]
        public string? Ingredient5 { get; set; }
        [JsonProperty("strIngredient6")]
        public string? Ingredient6 { get; set; }
        [JsonProperty("strIngredient7")]
        public string? Ingredient7 { get; set; }
        [JsonProperty("strIngredient8")]
        public string? Ingredient8 { get; set; }
        [JsonProperty("strIngredient9")]
        public string? Ingredient9 { get; set; }
        [JsonProperty("strIngredient10")]
        public string? Ingredient10 { get; set; }
        [JsonProperty("strIngredient11")]
        public string? Ingredient11 { get; set; }
        [JsonProperty("strIngredient12")]
        public string? Ingredient12 { get; set; }
        [JsonProperty("strIngredient13")]
        public string? Ingredient13 { get; set; }
        [JsonProperty("strIngredient14")]
        public string? Ingredient14 { get; set; }
        [JsonProperty("strIngredient15")]
        public string? Ingredient15 { get; set; }
    }