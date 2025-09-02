
namespace EventHive.Api.Dtos
{
    public record EventCreateDto(string Title, string Description, string Category,
                                 DateTime StartUtc, DateTime EndUtc, string Location,
                                 decimal Price, int Capacity, bool IsPublished);
    public record EventListItemDto(int Id, string Title, string Category, DateTime StartUtc,
                                   string Location, decimal Price, int Capacity, int TicketsSold);
}