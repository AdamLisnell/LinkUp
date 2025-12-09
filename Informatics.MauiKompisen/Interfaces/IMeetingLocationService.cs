using Informatics.MauiKompisen.Models;

namespace Informatics.MauiKompisen.Interfaces;

public interface IMeetingLocationService
{
    Task<IEnumerable<MeetingLocation>> GetMeetingLocationsAsync();
    Task<MeetingLocation?> GetMeetingLocationByMeetingLocationIdAsync(int meetingLocationId);
    Task<MeetingLocation> SaveMeetingLocationAsync(MeetingLocation meetingLocation);
}