using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiKompisen.Models;

[Table("MeetingLocation")]
public class MeetingLocation {
    [Key]
    [Column("MeetingLocationId")]
    public int MeetingLocationId { get; set; }
    
    [Required]
    [Column("MeetingLocationName")] 
    [MaxLength(255)]  
    public required string MeetingLocationName { get; set; }
    
    [Required]
    [Column("MeetingLocationAddress")]
    [MaxLength(255)]  
    public required string MeetingLocationAddress { get; set; }
    
    [Required]
    [Column("MeetingLocationCity")]
    [MaxLength(255)]  
    public required string MeetingLocationCity { get; set; }
    
    [Column("IsActive")]
    public bool IsActive { get; set; } = true;
    
    [Column("DeletedDate")]
    public DateTime? DeletedDate { get; set; }
    
    [Column("DeletedBy")]
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
    
    // Navigation property for the 1-M relation with Meeting
    public virtual ICollection<Meeting> Meetings { get; set; } = new List<Meeting>();
}

