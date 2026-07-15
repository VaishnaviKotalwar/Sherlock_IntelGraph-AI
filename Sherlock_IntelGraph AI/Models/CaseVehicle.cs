using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EvidenceRelationship.API.Models;

[PrimaryKey(nameof(CaseId), nameof(VehicleId))]
[Table("CaseVehicles")]
public class CaseVehicle
{
    public int CaseId { get; set; }
    public int VehicleId { get; set; }

    [Required]
    [MaxLength(20)]
    [Column(TypeName = "nvarchar(20)")]
    public string CaseRole { get; set; } = "Suspect";

    [Column(TypeName = "decimal(5,2)")]
    public decimal ConfidenceScore { get; set; }

    public Case Case { get; set; } = null!;
    public Vehicle Vehicle { get; set; } = null!;
}
