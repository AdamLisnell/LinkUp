using Informatics.MauiKompisen.Interfaces;
using Informatics.MauiKompisen.Models;
using Informatics.MauiKompisen.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Informatics.MauiKompisen.Services;

public class EventService : IEventService
{
    private readonly MauiKompisenContext _context;

    public EventService(MauiKompisenContext context)
    {
        _context = context;
    }

    // Hämta alla events
    public async Task<Event?> GetEventByEventIdAsync(int eventId)
    {
        return await _context.Events
            .AsNoTracking()
            .Include(e => e.MeetingEvents)
                .ThenInclude(me => me.Meeting)
            .Include(e => e.Hosts) // Include the hosts relationship
                .ThenInclude(h => h.Company) // Include the company details
            .FirstOrDefaultAsync(e => e.EventId == eventId);
    }

    public async Task<IEnumerable<Event>> GetEventsAsync()
    {
        return await _context.Events
            .AsNoTracking()
            .Include(e => e.MeetingEvents)
                .ThenInclude(me => me.Meeting)
            .Include(e => e.Hosts)
                .ThenInclude(h => h.Company)
            .ToListAsync();
    }

    // Spara eller uppdatera ett event
    public async Task<Event> SaveEventAsync(Event eventObj)
    {
        // Detach any existing tracked entities with the same key
        var existingEntity = await _context.Events
            .FirstOrDefaultAsync(f => f.EventId == eventObj.EventId);

        if (existingEntity != null)
        {
            _context.Entry(existingEntity).State = EntityState.Detached;
        }

        if (eventObj.EventId == 0) // Nytt event
        {
            _context.Events.Add(eventObj);
        }
        else // Uppdatera befintligt event
        {
            _context.Entry(eventObj).State = EntityState.Modified;
        }

        await _context.SaveChangesAsync();

        // Clear the change tracker after saving
        _context.ChangeTracker.Clear();

        return eventObj;
    }

    // Ta bort ett event via ID
    public async Task<bool> DeleteEventByEventIdAsync(int eventId)
    {
        // First clear any tracked entities
        _context.ChangeTracker.Clear();

        var eventObj = await _context.Events
            .Include(f => f.MeetingEvents) // Include related entities
            .FirstOrDefaultAsync(f => f.EventId == eventId);

        if (eventObj == null)
            return false;

        try
        {
            // Clean up related entities first to prevent foreign key constraint issues
            var meetingEvents = await _context.MeetingEvents
                .Where(mf => mf.EventId == eventId)
                .ToListAsync();

            _context.MeetingEvents.RemoveRange(meetingEvents);
            _context.Events.Remove(eventObj);

            await _context.SaveChangesAsync();

            // Clear the change tracker after deleting
            _context.ChangeTracker.Clear();

            return true;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Error deleting event.", ex);
        }
    }
}