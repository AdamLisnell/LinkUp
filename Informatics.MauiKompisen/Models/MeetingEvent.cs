using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiKompisen.Models;

[Table("MeetingEvent")]
public class MeetingEvent
{
    
    [Column("EventId")]
    public int EventId { get; set; }

    
    [Column("MeetingId")]
    public int MeetingId { get; set; }

    [ForeignKey("EventId")]
    public virtual Event Event { get; set; }

    [ForeignKey("MeetingId")]
    public virtual Meeting Meeting { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;
    
    [Column("DeletedDate")]
    public DateTime? DeletedDate { get; set; }
    
    [Column("DeletedBy")]
    [MaxLength(100)]
    public string? DeletedBy { get; set; }

}
