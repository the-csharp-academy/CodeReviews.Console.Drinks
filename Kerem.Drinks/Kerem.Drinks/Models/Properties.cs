using Newtonsoft.Json;

namespace Kerem.Drinks.Models ;

    public class Properties
    {
        [JsonProperty("strDrink")]
        public string? Name { get; set; }
        
    }