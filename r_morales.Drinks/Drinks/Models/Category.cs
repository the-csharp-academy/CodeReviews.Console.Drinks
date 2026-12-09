using System.Text.Json.Serialization;

namespace Drinks_Info.Models
{
    public class Categories
    {
        [JsonPropertyName("drinks")]
        public List<Category> CategoriesList { get; set; }
    }

    public class Category
    {
        public string strCategory { get; set; }
    }
}