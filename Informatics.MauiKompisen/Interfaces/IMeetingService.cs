using Informatics.MauiKompisen.Models;

namespace Informatics.MauiKompisen.Interfaces;

public interface IMeetingService
{
    Task<IEnumerable<Meeting>> GetMeetingsAsync(); // Hämta alla möten
    Task<Meeting?> GetMeetingByMeetingIdAsync(int meetingId); // Hämta ett möte via ID
    Task<Meeting> SaveMeetingAsync(Meeting meeting); // Skapa/Uppdatera ett möte
    Task<bool> DeleteMeetingByMeetingIdAsync(int meetingId); // Ta bort ett möte via ID
    Task<bool> AddFriendToMeetingAsync(int meetingId, int friendId); // Lägg till en vän till ett möte
    Task<bool> RemoveFriendFromMeetingAsync(int meetingId, int friendId); // Ta bort en vän från ett möte
    Task<bool> AddEventToMeetingAsync(int meetingId, int eventId); // Lägg till ett event till ett möte
    Task<bool> RemoveEventFromMeetingAsync(int meetingId, int eventId); // Ta bort ett event från ett möte
}