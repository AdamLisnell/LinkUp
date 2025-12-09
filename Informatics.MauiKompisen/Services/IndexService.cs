using Informatics.MauiKompisen.Models;
using Informatics.MauiKompisen.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Informatics.MauiKompisen.Services;

public class IndexService
{
    private readonly MauiKompisenContext _context;

    public IndexService(MauiKompisenContext context)
    {
        _context = context;
    }

    // Get upcoming meetings for display on the index page
    public async Task<IEnumerable<Meeting>> GetUpcomingMeetingsAsync(int count = 4)
    {
        return await _context.Meetings
            .Include(m => m.MeetingLocation)
            .Where(m => m.MeetingDate > DateTime.Now)
            .OrderBy(m => m.MeetingDate)
            .Take(count)
            .ToListAsync();
    }
}