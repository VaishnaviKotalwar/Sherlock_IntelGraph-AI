using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EvidenceRelationship.API.Models;

[Table("Cases")]
public class Case
{
    [Key]
    public int CaseId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column(TypeName = "nvarchar(50)")]
    public string CaseNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [Column(TypeName = "nvarchar(200)")]
    public string Title { get; set; } = string.Empty;

    [Column(TypeName = "nvarchar(max)")]
    public string? Description { get; set; }

    [Column(TypeName = "datetime2")]
    public DateTime OpenedOn { get; set; }

    [Column(TypeName = "datetime2")]
    public DateTime? ClosedOn { get; set; }

    [MaxLength(30)]
    [Column(TypeName = "nvarchar(30)")]
    public string? Status { get; set; }

    public ICollection<Person> Persons { get; set; } = new List<Person>();
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    public ICollection<Phone> Phones { get; set; } = new List<Phone>();
    public ICollection<Location> Locations { get; set; } = new List<Location>();
    public ICollection<Relationship> Relationships { get; set; } = new List<Relationship>();
}
