using Newtonsoft.Json;

namespace Kerem.Drinks.Models;

public class DrinkDetails
{
    [JsonProperty("drinks")] public List<DrinkDetailsProperties>? DrinkDetailsProperties { get; set; }
}