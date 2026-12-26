using Newtonsoft.Json;

namespace Kerem.Drinks.Models ;

    public class Category
    {
        [JsonProperty("drinks")]
        public List<CategoriesProperties>? Categories { get; set; }
    }