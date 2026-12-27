using EventEase.Models;

namespace EventEase.Services;

public sealed class UserSession
{
    public UserSession(EventCatalog catalog)
    {
        Attendance = catalog.GetAll().ToDictionary(item => item.Id, _ => false);
    }

    public string? Name { get; private set; }
    public string? Email { get; private set; }
    public Dictionary<int, bool> Attendance { get; }
    public bool IsRegistered => !string.IsNullOrWhiteSpace(Name);
    public int AttendingCount => Attendance.Count(entry => entry.Value);
    public string Initials => string.IsNullOrWhiteSpace(Name)
        ? "?"
        : string.Join("", Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(part => char.ToUpperInvariant(part[0])));

    public void Register(string name, string email)
    {
        Name = name.Trim();
        Email = email.Trim();
    }

    public void SetAttendance(int eventId, bool attending)
    {
        if (Attendance.ContainsKey(eventId))
        {
            Attendance[eventId] = attending;
        }
    }

    public void EndSession()
    {
        Name = null;
        Email = null;
        foreach (var eventId in Attendance.Keys.ToArray())
        {
            Attendance[eventId] = false;
        }
    }
}