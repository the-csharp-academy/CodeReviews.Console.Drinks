namespace DrinksInfo.Daos.Models;

internal record class FavoriteDrinksModel
{
    public long Id { get; init; }
    public long ApiId { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}
