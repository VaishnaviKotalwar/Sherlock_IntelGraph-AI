using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EvidenceRelationship.API.Models;

[PrimaryKey(nameof(CaseId), nameof(PhoneId))]
[Table("CasePhones")]
public class CasePhone
{
    public int CaseId { get; set; }
    public int PhoneId { get; set; }

    [Required]
    [MaxLength(20)]
    [Column(TypeName = "nvarchar(20)")]
    public string CaseRole { get; set; } = "Suspect";

    [Column(TypeName = "decimal(5,2)")]
    public decimal ConfidenceScore { get; set; }

    public Case Case { get; set; } = null!;
    public Phone Phone { get; set; } = null!;
}
