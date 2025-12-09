using Microsoft.EntityFrameworkCore;
using Informatics.MauiKompisen.Models;

namespace Informatics.MauiKompisen.Contexts;

public class MauiKompisenContext : DbContext
{
    public DbSet<Meeting> Meetings { get; set; }
    public DbSet<Friend> Friends { get; set; }
    public DbSet<MeetingLocation> MeetingLocations { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<MeetingFriend> MeetingFriends { get; set; }
    public DbSet<MeetingEvent> MeetingEvents { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<Hosts> Hosts { get; set; }

    public MauiKompisenContext(DbContextOptions<MauiKompisenContext> options) : base(options) { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
       // **Många-till-många relationer**
        
        // Meeting <-> Friend (MeetingFriend)
        modelBuilder.Entity<MeetingFriend>()
            .HasKey(mf => new { mf.MeetingId, mf.FriendId });
        
        modelBuilder.Entity<MeetingFriend>()
            .HasOne(mf => mf.Meeting)
            .WithMany(m => m.MeetingFriends)
            .HasForeignKey(mf => mf.MeetingId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<MeetingFriend>()
            .HasOne(mf => mf.Friend)
            .WithMany(f => f.MeetingFriends)
            .HasForeignKey(mf => mf.FriendId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // **Meeting <-> MeetingLocation (1-M relation)**
        modelBuilder.Entity<Meeting>()
            .HasOne(m => m.MeetingLocation)
            .WithMany(ml => ml.Meetings)
            .HasForeignKey(m => m.MeetingLocationId)
            .OnDelete(DeleteBehavior.Cascade);
            
        
        // Meeting <-> Event (MeetingEvent)
        modelBuilder.Entity<MeetingEvent>()
            .HasKey(me => new { me.MeetingId, me.EventId });

        modelBuilder.Entity<MeetingEvent>()
            .HasOne(me => me.Meeting)
            .WithMany(m => m.MeetingEvents)
            .HasForeignKey(me => me.MeetingId)
            .OnDelete(DeleteBehavior.Cascade); 

        modelBuilder.Entity<MeetingEvent>()
            .HasOne(me => me.Event)
            .WithMany(e => e.MeetingEvents)
            .HasForeignKey(me => me.EventId)
            .OnDelete(DeleteBehavior.Cascade);  

        // Event <-> Company (Hosts relationship)
        modelBuilder.Entity<Hosts>()
            .HasKey(h => new { h.EventId, h.CompanyId });

        modelBuilder.Entity<Hosts>()
            .HasOne(h => h.Event)
            .WithMany(e => e.Hosts)
            .HasForeignKey(h => h.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Hosts>()
            .HasOne(h => h.Company)
            .WithMany(c => c.Hosts)
            .HasForeignKey(h => h.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        base.OnModelCreating(modelBuilder);
    }
}
