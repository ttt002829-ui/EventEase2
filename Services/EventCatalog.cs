using EventEase.Models;

namespace EventEase.Services;

public sealed class EventCatalog
{
    private readonly IReadOnlyList<EventItem> _events =
    [
        new(1, "The Sunday Table", "FOOD & COMMUNITY", new(2027, 1, 17, 11, 0, 0, TimeSpan.FromHours(-5)), "The Glasshouse", "Brooklyn, NY", "A long-table lunch with neighborhood cooks, seasonal plates, and no rush to leave.", 24m, 18, "coral"),
        new(2, "Sound on the Steps", "LIVE MUSIC", new(2027, 1, 22, 19, 30, 0, TimeSpan.FromHours(-5)), "Pier 6 Promenade", "Brooklyn, NY", "An open-air set from three independent artists, with the harbor as the backdrop.", 18m, 42, "blue"),
        new(3, "Make It by Hand", "WORKSHOP", new(2027, 1, 24, 14, 0, 0, TimeSpan.FromHours(-5)), "Common Ground Studio", "Brooklyn, NY", "A relaxed ceramics session for curious beginners. Materials, guidance, and tea are included.", 32m, 9, "green"),
        new(4, "Night at the Museum", "ART & CULTURE", new(2027, 1, 29, 18, 0, 0, TimeSpan.FromHours(-5)), "Harbor City Museum", "New York, NY", "Explore the galleries after hours with short curator talks and a small jazz ensemble.", 16m, 27, "yellow")
    ];

    public IReadOnlyList<EventItem> GetAll() => _events;

    public EventItem? Find(int id) => _events.FirstOrDefault(item => item.Id == id);
}