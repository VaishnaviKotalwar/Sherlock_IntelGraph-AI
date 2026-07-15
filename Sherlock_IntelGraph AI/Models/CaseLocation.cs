using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EvidenceRelationship.API.Models;

[PrimaryKey(nameof(CaseId), nameof(LocationId))]
[Table("CaseLocations")]
public class CaseLocation
{
    public int CaseId { get; set; }
    public int LocationId { get; set; }

    [Required]
    [MaxLength(20)]
    [Column(TypeName = "nvarchar(20)")]
    public string CaseRole { get; set; } = "Suspect";

    [Column(TypeName = "decimal(5,2)")]
    public decimal ConfidenceScore { get; set; }

    public Case Case { get; set; } = null!;
    public Location Location { get; set; } = null!;
}
