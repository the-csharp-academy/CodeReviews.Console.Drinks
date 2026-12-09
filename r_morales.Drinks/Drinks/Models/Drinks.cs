using System.Text.Json.Serialization;

namespace Drinks_Info.Models
{
    public class Drinks
    {
        [JsonPropertyName("drinks")]
        public List<Drink> DrinksList { get; set; }
    }

    public class Drink
    {
        public string idDrink { get; set; }
        public string strDrink { get; set; }
    }
}