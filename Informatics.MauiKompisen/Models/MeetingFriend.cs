using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiKompisen.Models;

[Table("MeetingFriend")]
public class MeetingFriend
{
    
    [Column("FriendId")]
    public int FriendId { get; set; }

    
    [Column("MeetingId")]
    public int MeetingId { get; set; }

    [ForeignKey("FriendId")]
    public virtual Friend Friend { get; set; }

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
