using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EvidenceRelationship.API.Models;

[Table("Relationships")]
public class Relationship
{
    [Key]
    public int RelationshipId { get; set; }

    [Required]
    public int CaseId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column(TypeName = "nvarchar(50)")]
    public string RelationshipType { get; set; } = string.Empty;

    [MaxLength(500)]
    [Column(TypeName = "nvarchar(500)")]
    public string? Description { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal? ConfidenceScore { get; set; }

    [Column(TypeName = "datetime2")]
    public DateTime DetectedOn { get; set; }

    public int? SourcePersonId { get; set; }
    public int? SourceVehicleId { get; set; }
    public int? SourcePhoneId { get; set; }
    public int? SourceLocationId { get; set; }

    public int? TargetPersonId { get; set; }
    public int? TargetVehicleId { get; set; }
    public int? TargetPhoneId { get; set; }
    public int? TargetLocationId { get; set; }

    [ForeignKey(nameof(CaseId))]
    public Case Case { get; set; } = null!;

    [ForeignKey(nameof(SourcePersonId))]
    public Person? SourcePerson { get; set; }

    [ForeignKey(nameof(SourceVehicleId))]
    public Vehicle? SourceVehicle { get; set; }

    [ForeignKey(nameof(SourcePhoneId))]
    public Phone? SourcePhone { get; set; }

    [ForeignKey(nameof(SourceLocationId))]
    public Location? SourceLocation { get; set; }

    [ForeignKey(nameof(TargetPersonId))]
    public Person? TargetPerson { get; set; }

    [ForeignKey(nameof(TargetVehicleId))]
    public Vehicle? TargetVehicle { get; set; }

    [ForeignKey(nameof(TargetPhoneId))]
    public Phone? TargetPhone { get; set; }

    [ForeignKey(nameof(TargetLocationId))]
    public Location? TargetLocation { get; set; }
}
