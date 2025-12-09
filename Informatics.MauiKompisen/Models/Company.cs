using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiKompisen.Models;

[Table("Company")]
public class Company
{
    [Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

 
    [Required]
    [Column("CompanyName")]
    [MaxLength(50)]
    public string CompanyName { get; set; }

    [Required]
    [Column("CompanyMail")]
    public string CompanyMail { get; set; }

    [Required]
    [Column("CompanyTelephoneNumber")]
    public string CompanyTelephoneNumber { get; set; }

    [Required]
    [Column("CompanyAddress")]
    public string CompanyAddress { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;

    [Column("DeletedDate")]
    public DateTime? DeletedDate { get; set; }

    [Column("DeletedBy")]
    [MaxLength(100)]
    public string? DeletedBy { get; set; }



    //Navigation property for many-to-many relationship
    public virtual ICollection<Hosts> Hosts { get; set; } = new List<Hosts>();

}



