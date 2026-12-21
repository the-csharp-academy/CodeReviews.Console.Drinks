namespace DrinksInfo.Services.ServiceDtos;

internal class FavoriteDrinksDto
{
    public long Id { get; init; }
    public long ApiId { get; init; }
    public string Name { get; init; } = string.Empty;
}
