using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EvidenceRelationship.API.Models;

[Table("Persons")]
public class Person
{
    [Key]
    public int PersonId { get; set; }

    [Required]
    public int CaseId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column(TypeName = "nvarchar(100)")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column(TypeName = "nvarchar(100)")]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(100)]
    [Column(TypeName = "nvarchar(100)")]
    public string? Alias { get; set; }

    [Column(TypeName = "date")]
    public DateOnly? DateOfBirth { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "nvarchar(50)")]
    public string? GovernmentId { get; set; }

    public bool IsPersonOfInterest { get; set; }

    [ForeignKey(nameof(CaseId))]
    public Case Case { get; set; } = null!;

    [InverseProperty(nameof(Relationship.SourcePerson))]
    public ICollection<Relationship> SourceRelationships { get; set; } = new List<Relationship>();

    [InverseProperty(nameof(Relationship.TargetPerson))]
    public ICollection<Relationship> TargetRelationships { get; set; } = new List<Relationship>();
}
