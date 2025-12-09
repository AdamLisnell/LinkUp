using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiKompisen.Models;

[Table("Meeting")]
public class Meeting
{
    [Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("MeetingId")]
    public int MeetingId { get; set; }

    [Required]
    [Column("MeetingName")]
    [MaxLength(255)]  // Matching the varchar(255) in database
    public string MeetingName { get; set; }
 
    [Required]
    [Column("MeetingDate")]
    public DateTime MeetingDate { get; set; }

    [Required]
    [Column("MeetingIsConfirmed")]
    public bool MeetingIsConfirmed { get; set; }

    [Required]
    [Column("MeetingLocationId")]
    public int MeetingLocationId { get; set; } 

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;
    
    [Column("DeletedDate")]
    public DateTime? DeletedDate { get; set; }
    
    [Column("DeletedBy")]
    [MaxLength(100)]
    public string? DeletedBy { get; set; }


    // Navigation property for the 1-M relation with MeetingLocation
    public virtual MeetingLocation MeetingLocation { get; set; } 

    // Many-to-many relationships
    public virtual ICollection<MeetingFriend> MeetingFriends { get; set; } = new List<MeetingFriend>();
    public virtual ICollection<MeetingEvent> MeetingEvents { get; set; } = new List<MeetingEvent>();
    
}

