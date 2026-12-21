namespace DrinksInfo.Daos.Models;

internal record class DrinksHistoryModel
{
    public long Id { get; init; }
    public long DrinkApiId { get; init; }
    public string DrinkName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}
