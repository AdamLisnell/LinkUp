using Informatics.MauiKompisen.Models;

namespace Informatics.MauiKompisen.Interfaces;

public interface IEventService
{
    Task<IEnumerable<Event>> GetEventsAsync();
    Task<Event?> GetEventByEventIdAsync(int eventId);
    Task<Event> SaveEventAsync(Event eventObj);
    Task<bool> DeleteEventByEventIdAsync(int eventId);
}