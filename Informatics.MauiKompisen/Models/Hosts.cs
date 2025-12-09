using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiKompisen.Models;

[Table("Hosts")]
public class Hosts {
    [Required]
    [Column("EventId")]
    public int EventId { get; set; }
    
    [Required]
    [Column("CompanyId")]
    public int CompanyId { get; set; }
    
    [ForeignKey("EventId")]
    public virtual Event Event { get; set; }
    
    [ForeignKey("CompanyId")]
    public virtual Company Company { get; set; }
    
    [Column("IsActive")]
    public bool IsActive { get; set; } = true;
    
    [Column("DeletedDate")]
    public DateTime? DeletedDate { get; set; }
    
    [Column("DeletedBy")]
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
