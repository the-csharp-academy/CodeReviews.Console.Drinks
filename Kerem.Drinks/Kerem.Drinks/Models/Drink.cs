using Newtonsoft.Json;

namespace Kerem.Drinks.Models ;

public class Drink
{
    [JsonProperty("drinks")]
    public List<Properties>? Properties { get; set; }

}