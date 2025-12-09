using Informatics.MauiKompisen.Interfaces;
using Informatics.MauiKompisen.Models;
using Informatics.MauiKompisen.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Informatics.MauiKompisen.Services;

public class FriendService : IFriendService
{
    private readonly MauiKompisenContext _context;

    public FriendService(MauiKompisenContext context)
    {
        _context = context;
    }

    // Hämta alla vänner
    public async Task<IEnumerable<Friend>> GetFriendsAsync()
    {
        return await _context.Friends
            .AsNoTracking() // Add this to prevent tracking
            .Include(f => f.MeetingFriends)
                .ThenInclude(mf => mf.Meeting)
            .ToListAsync();
    }

    // Hämta en vän via ID
    public async Task<Friend?> GetFriendByFriendIdAsync(int friendId)
    {
        return await _context.Friends
            .AsNoTracking() // Add this to prevent tracking
            .Include(f => f.MeetingFriends)
                .ThenInclude(mf => mf.Meeting)
            .FirstOrDefaultAsync(f => f.FriendId == friendId);
    }

    public async Task<IEnumerable<Meeting>> GetFriendMeetingsOnDateAsync(int friendId, DateTime date)
    {
        // Get the start and end of the specified date
        DateTime startOfDay = date.Date;
        DateTime endOfDay = startOfDay.AddDays(1).AddTicks(-1);

        return await _context.MeetingFriends
            .AsNoTracking()
            .Where(mf => mf.FriendId == friendId && mf.IsActive)
            .Include(mf => mf.Meeting)
                .ThenInclude(m => m.MeetingLocation)
            .Where(mf => mf.Meeting.MeetingDate >= startOfDay && mf.Meeting.MeetingDate <= endOfDay)
            .Select(mf => mf.Meeting)
            .ToListAsync();
    }

    // Spara eller uppdatera en vän
    public async Task<Friend> SaveFriendAsync(Friend friend)
    {
        // Detach any existing tracked entities with the same key
        var existingEntity = await _context.Friends
            .FirstOrDefaultAsync(f => f.FriendId == friend.FriendId);

        if (existingEntity != null)
        {
            _context.Entry(existingEntity).State = EntityState.Detached;
        }

        if (friend.FriendId == 0) // Ny vän
        {
            _context.Friends.Add(friend);
        }
        else // Uppdatera befintlig vän
        {
            _context.Entry(friend).State = EntityState.Modified;
        }

        await _context.SaveChangesAsync();

        // Clear the change tracker after saving
        _context.ChangeTracker.Clear();

        return friend;
    }

    // Ta bort en vän via ID
    public async Task<bool> DeleteFriendByFriendIdAsync(int friendId)
    {
        // First clear any tracked entities
        _context.ChangeTracker.Clear();

        var friend = await _context.Friends
            .Include(f => f.MeetingFriends) // Include related entities
            .FirstOrDefaultAsync(f => f.FriendId == friendId);

        if (friend == null)
            return false;

        try
        {
            // Clean up related entities first to prevent foreign key constraint issues
            var meetingFriends = await _context.MeetingFriends
                .Where(mf => mf.FriendId == friendId)
                .ToListAsync();

            _context.MeetingFriends.RemoveRange(meetingFriends);
            _context.Friends.Remove(friend);

            await _context.SaveChangesAsync();

            // Clear the change tracker after deleting
            _context.ChangeTracker.Clear();

            return true;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Error deleting friend.", ex);
        }
    }
}