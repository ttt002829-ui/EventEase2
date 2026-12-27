namespace EventEase.Models;

public sealed record EventItem(
    int Id,
    string Title,
    string Category,
    DateTimeOffset StartsAt,
    string Venue,
    string City,
    string Description,
    decimal Price,
    int SpotsLeft,
    string Accent);