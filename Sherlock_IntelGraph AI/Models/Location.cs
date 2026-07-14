using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EvidenceRelationship.API.Models;

[Table("Locations")]
public class Location
{
    [Key]
    public int LocationId { get; set; }

    [Required]
    public int CaseId { get; set; }

    [MaxLength(150)]
    [Column(TypeName = "nvarchar(150)")]
    public string? Name { get; set; }

    [MaxLength(250)]
    [Column(TypeName = "nvarchar(250)")]
    public string? Address { get; set; }

    [Column(TypeName = "decimal(9,6)")]
    public decimal? Latitude { get; set; }

    [Column(TypeName = "decimal(9,6)")]
    public decimal? Longitude { get; set; }

    [Column(TypeName = "datetime2")]
    public DateTime? ObservedAt { get; set; }

    [ForeignKey(nameof(CaseId))]
    public Case Case { get; set; } = null!;

    [InverseProperty(nameof(Relationship.SourceLocation))]
    public ICollection<Relationship> SourceRelationships { get; set; } = new List<Relationship>();

    [InverseProperty(nameof(Relationship.TargetLocation))]
    public ICollection<Relationship> TargetRelationships { get; set; } = new List<Relationship>();
}
