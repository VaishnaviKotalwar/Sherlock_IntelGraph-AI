using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EvidenceRelationship.API.Models;

[Table("Phones")]
public class Phone
{
    [Key]
    public int PhoneId { get; set; }

    [Required]
    public int CaseId { get; set; }

    [Required]
    [MaxLength(25)]
    [Column(TypeName = "nvarchar(25)")]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(25)]
    [Column(TypeName = "nvarchar(25)")]
    public string? Imei { get; set; }

    [MaxLength(25)]
    [Column(TypeName = "nvarchar(25)")]
    public string? Imsi { get; set; }

    [MaxLength(100)]
    [Column(TypeName = "nvarchar(100)")]
    public string? Carrier { get; set; }

    public bool IsBurner { get; set; }

    [ForeignKey(nameof(CaseId))]
    public Case Case { get; set; } = null!;

    [InverseProperty(nameof(Relationship.SourcePhone))]
    public ICollection<Relationship> SourceRelationships { get; set; } = new List<Relationship>();

    [InverseProperty(nameof(Relationship.TargetPhone))]
    public ICollection<Relationship> TargetRelationships { get; set; } = new List<Relationship>();
}
