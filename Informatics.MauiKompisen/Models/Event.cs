using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiKompisen.Models;

[Table("Event")]
public class Event
{
    [Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("EventId")]
    public int EventId { get; set; }

 
    [Required]
    [Column("EventName")]
    [MaxLength(50)]
    public string EventName { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;
    
    [Column("DeletedDate")]
    public DateTime? DeletedDate { get; set; }
    
    [Column("DeletedBy")]
    [MaxLength(100)]
    public string? DeletedBy { get; set; }

    //Navigation property for many-to-many relationship
    public virtual ICollection<MeetingEvent> MeetingEvents { get; set; } = new List<MeetingEvent>();
    public virtual ICollection<Hosts> Hosts { get; set; } = new List<Hosts>();

}



