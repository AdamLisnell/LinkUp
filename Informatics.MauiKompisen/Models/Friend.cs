using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiKompisen.Models;

[Table("Friend")]
public class Friend
{
    [Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("FriendId")]
    public int FriendId { get; set; }
 
    [Required]
    [Column("FriendName")]
    [MaxLength(50)]
    public string FriendName { get; set; }

    [Required]
    [Column("FriendDescription")]
    public string FriendDescription { get; set; }

    [Required]
    [Column("FriendCity")]
    public string FriendCity { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;
    
    [Column("DeletedDate")]
    public DateTime? DeletedDate { get; set; }
    
    [Column("DeletedBy")]
    [MaxLength(100)]
    public string? DeletedBy { get; set; }

    //Navigation property for many-to-many relationship
    public virtual ICollection<MeetingFriend> MeetingFriends { get; set; } = new List<MeetingFriend>();
}



