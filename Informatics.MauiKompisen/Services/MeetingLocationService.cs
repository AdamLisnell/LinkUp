using Informatics.MauiKompisen.Contexts;
using Informatics.MauiKompisen.Interfaces;
using Informatics.MauiKompisen.Models;
using Microsoft.EntityFrameworkCore;

namespace Informatics.MauiKompisen.Services;

public class MeetingLocationService : IMeetingLocationService
{
    private readonly MauiKompisenContext _context;
    
    public MeetingLocationService(MauiKompisenContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }
    
    public async Task<IEnumerable<MeetingLocation>> GetMeetingLocationsAsync()
    {
        return await _context.MeetingLocations
            .AsNoTracking()
            .ToListAsync();
    }
    
    public async Task<MeetingLocation?> GetMeetingLocationByMeetingLocationIdAsync(int locationId)
    {
        return await _context.MeetingLocations
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.MeetingLocationId == locationId);
    }
    
    public async Task<MeetingLocation> SaveMeetingLocationAsync(MeetingLocation location)
    {
        if (location == null)
            throw new ArgumentNullException(nameof(location));
            
        try
        {
            if (location.MeetingLocationId > 0)
            {
                // Update existing location
                _context.MeetingLocations.Update(location);
            }
            else
            {
                // Ensure EF doesn't try to insert with an explicit ID
                location.MeetingLocationId = 0;
                await _context.MeetingLocations.AddAsync(location);
            }
            
            await _context.SaveChangesAsync();
            return location;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Error saving location.", ex);
        }
    }
}