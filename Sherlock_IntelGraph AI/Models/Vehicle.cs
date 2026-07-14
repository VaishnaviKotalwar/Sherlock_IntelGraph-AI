using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EvidenceRelationship.API.Models;

[Table("Vehicles")]
public class Vehicle
{
    [Key]
    public int VehicleId { get; set; }

    [Required]
    public int CaseId { get; set; }

    [Required]
    [MaxLength(20)]
    [Column(TypeName = "nvarchar(20)")]
    public string PlateNumber { get; set; } = string.Empty;

    [MaxLength(17)]
    [Column(TypeName = "nvarchar(17)")]
    public string? Vin { get; set; }

    [MaxLength(60)]
    [Column(TypeName = "nvarchar(60)")]
    public string? Make { get; set; }

    [MaxLength(60)]
    [Column(TypeName = "nvarchar(60)")]
    public string? Model { get; set; }

    [MaxLength(40)]
    [Column(TypeName = "nvarchar(40)")]
    public string? Color { get; set; }

    [Column(TypeName = "smallint")]
    public short? Year { get; set; }

    public bool IsStolen { get; set; }

    [ForeignKey(nameof(CaseId))]
    public Case Case { get; set; } = null!;

    [InverseProperty(nameof(Relationship.SourceVehicle))]
    public ICollection<Relationship> SourceRelationships { get; set; } = new List<Relationship>();

    [InverseProperty(nameof(Relationship.TargetVehicle))]
    public ICollection<Relationship> TargetRelationships { get; set; } = new List<Relationship>();
}
