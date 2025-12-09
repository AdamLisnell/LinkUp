using Informatics.MauiKompisen.Contexts;
using Informatics.MauiKompisen.Interfaces;
using Informatics.MauiKompisen.Models;
using Microsoft.EntityFrameworkCore;

namespace Informatics.MauiKompisen.Services;

public class MeetingService : IMeetingService
{
    private readonly MauiKompisenContext _context;

    public MeetingService(MauiKompisenContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IEnumerable<Meeting>> GetMeetingsAsync()
    {
        return await _context.Meetings
            .AsNoTracking()
            .Include(m => m.MeetingLocation)
            .ToListAsync();
    }

    public async Task<Meeting?> GetMeetingByMeetingIdAsync(int meetingId)
    {
        return await _context.Meetings
            .AsNoTracking()
            .Include(m => m.MeetingLocation)
            .Include(m => m.MeetingFriends)
                .ThenInclude(mf => mf.Friend)
            .Include(m => m.MeetingEvents)
                .ThenInclude(me => me.Event)
            .FirstOrDefaultAsync(m => m.MeetingId == meetingId);
    }

    public async Task<Meeting> SaveMeetingAsync(Meeting meeting)
    {
        if (meeting == null)
            throw new ArgumentNullException(nameof(meeting));

        try
        {
            // Detach any existing tracked entities with the same key
            var existingEntity = await _context.Meetings
                .Include(m => m.MeetingFriends)
                .FirstOrDefaultAsync(m => m.MeetingId == meeting.MeetingId);

            if (existingEntity != null)
            {
                _context.Entry(existingEntity).State = EntityState.Detached;
            }

            if (meeting.MeetingId > 0)
            {
                // For existing meetings, handle related entities

                // Get existing MeetingFriends
                var existingMeetingFriends = await _context.MeetingFriends
                    .Where(mf => mf.MeetingId == meeting.MeetingId)
                    .ToListAsync();

                // Create a HashSet of existing friend IDs for quick lookup
                var existingFriendIds = new HashSet<int>(existingMeetingFriends.Select(mf => mf.FriendId));

                // Find new MeetingFriends to add
                var newMeetingFriends = meeting.MeetingFriends
                    .Where(mf => !existingFriendIds.Contains(mf.FriendId))
                    .ToList();

                // Add new MeetingFriends
                foreach (var mf in newMeetingFriends)
                {
                    await _context.MeetingFriends.AddAsync(new MeetingFriend
                    {
                        MeetingId = meeting.MeetingId,
                        FriendId = mf.FriendId,
                        IsActive = true
                    });
                }

                // Update the meeting itself
                _context.Entry(meeting).State = EntityState.Modified;
            }
            else
            {
                // For new meetings, just add the meeting
                // MeetingFriends will be added later after the meeting is saved
                meeting.MeetingId = 0;
                meeting.MeetingFriends.Clear(); // Clear to prevent FK issues
                await _context.Meetings.AddAsync(meeting);
            }

            await _context.SaveChangesAsync();

            // Clear the change tracker after saving
            _context.ChangeTracker.Clear();

            return meeting;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Error saving meeting.", ex);
        }
    }

    public async Task<bool> DeleteMeetingByMeetingIdAsync(int meetingId)
    {
        // First clear any tracked entities
        _context.ChangeTracker.Clear();

        var meeting = await _context.Meetings.FindAsync(meetingId);
        if (meeting == null)
            return false;

        try
        {
            // Clean up related entities first to prevent foreign key constraint issues
            var meetingFriends = await _context.MeetingFriends
                .Where(mf => mf.MeetingId == meetingId)
                .ToListAsync();

            var meetingEvents = await _context.MeetingEvents
                .Where(me => me.MeetingId == meetingId)
                .ToListAsync();

            _context.MeetingFriends.RemoveRange(meetingFriends);
            _context.MeetingEvents.RemoveRange(meetingEvents);
            _context.Meetings.Remove(meeting);

            await _context.SaveChangesAsync();

            // Clear the change tracker after deleting
            _context.ChangeTracker.Clear();

            return true;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Error deleting meeting.", ex);
        }
    }

    public async Task<bool> AddFriendToMeetingAsync(int meetingId, int friendId)
    {
        try
        {
            // Clear the change tracker to avoid conflicts
            _context.ChangeTracker.Clear();

            // Check if the relationship already exists
            bool exists = await _context.MeetingFriends
                .AnyAsync(mf => mf.MeetingId == meetingId && mf.FriendId == friendId);

            if (exists)
            {
                return false; // Already exists
            }

            // Create the new relationship
            var meetingFriend = new MeetingFriend
            {
                MeetingId = meetingId,
                FriendId = friendId,
                IsActive = true
            };

            await _context.MeetingFriends.AddAsync(meetingFriend);
            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> RemoveFriendFromMeetingAsync(int meetingId, int friendId)
    {
        try
        {
            // Clear the change tracker to avoid conflicts
            _context.ChangeTracker.Clear();

            // Find the relationship
            var meetingFriend = await _context.MeetingFriends
                .FirstOrDefaultAsync(mf => mf.MeetingId == meetingId && mf.FriendId == friendId);

            if (meetingFriend == null)
            {
                return false; // Relationship doesn't exist
            }

            // Remove the relationship
            _context.MeetingFriends.Remove(meetingFriend);
            await _context.SaveChangesAsync();

            // Clear the change tracker after removing
            _context.ChangeTracker.Clear();

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error removing friend from meeting: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
            }
            return false;
        }
    }

    public async Task<bool> AddEventToMeetingAsync(int meetingId, int eventId)
    {
        try
        {
            // Clear the change tracker to avoid conflicts
            _context.ChangeTracker.Clear();

            // Check if the relationship already exists
            bool exists = await _context.MeetingEvents
                .AnyAsync(me => me.MeetingId == meetingId && me.EventId == eventId);

            if (exists)
            {
                return false; // Already exists
            }

            // Create the new relationship
            var meetingEvent = new MeetingEvent
            {
                MeetingId = meetingId,
                EventId = eventId,
                IsActive = true
            };

            await _context.MeetingEvents.AddAsync(meetingEvent);
            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> RemoveEventFromMeetingAsync(int meetingId, int eventId)
    {
        try
        {
            // Clear the change tracker to avoid conflicts
            _context.ChangeTracker.Clear();

            // Find the relationship
            var meetingEvent = await _context.MeetingEvents
                .FirstOrDefaultAsync(me => me.MeetingId == meetingId && me.EventId == eventId);

            if (meetingEvent == null)
            {
                return false; // Relationship doesn't exist
            }

            // Remove the relationship
            _context.MeetingEvents.Remove(meetingEvent);
            await _context.SaveChangesAsync();

            // Clear the change tracker after removing
            _context.ChangeTracker.Clear();

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error removing event from meeting: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
            }
            return false;
        }
    }
}