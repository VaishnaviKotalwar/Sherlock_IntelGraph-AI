using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EvidenceRelationship.API.Models;

[PrimaryKey(nameof(CaseId), nameof(PersonId))]
[Table("CasePersons")]
public class CasePerson
{
    public int CaseId { get; set; }
    public int PersonId { get; set; }

    [Required]
    [MaxLength(20)]
    [Column(TypeName = "nvarchar(20)")]
    public string CaseRole { get; set; } = "Suspect";

    [Column(TypeName = "decimal(5,2)")]
    public decimal ConfidenceScore { get; set; }

    public Case Case { get; set; } = null!;
    public Person Person { get; set; } = null!;
}
