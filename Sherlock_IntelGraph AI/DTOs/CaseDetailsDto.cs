namespace EvidenceRelationship.API.DTOs;

public sealed class CaseDetailsDto
{
    public int CaseId { get; init; }
    public string CaseNumber { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? Status { get; init; }
    public DateTime OpenedOn { get; init; }
    public DateTime? ClosedOn { get; init; }
    public IReadOnlyList<CasePersonDto> Persons { get; init; } = [];
    public IReadOnlyList<CaseVehicleDto> Vehicles { get; init; } = [];
    public IReadOnlyList<CasePhoneDto> Phones { get; init; } = [];
    public IReadOnlyList<CaseLocationDto> Locations { get; init; } = [];
    public IReadOnlyList<EvidenceDto> Evidence { get; init; } = [];
}

public sealed class CasePersonDto
{
    public int CaseId { get; init; }
    public int PersonId { get; init; }
    public string CaseRole { get; init; } = string.Empty;
    public decimal ConfidenceScore { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? Alias { get; init; }
    public DateOnly? DateOfBirth { get; init; }
    public string? GovernmentId { get; init; }
    public bool IsPersonOfInterest { get; init; }
}

public sealed class CaseVehicleDto
{
    public int CaseId { get; init; }
    public int VehicleId { get; init; }
    public string CaseRole { get; init; } = string.Empty;
    public decimal ConfidenceScore { get; init; }
    public string PlateNumber { get; init; } = string.Empty;
    public string? Vin { get; init; }
    public string? Make { get; init; }
    public string? Model { get; init; }
    public string? Color { get; init; }
    public short? Year { get; init; }
    public bool IsStolen { get; init; }
}

public sealed class CasePhoneDto
{
    public int CaseId { get; init; }
    public int PhoneId { get; init; }
    public string CaseRole { get; init; } = string.Empty;
    public decimal ConfidenceScore { get; init; }
    public string PhoneNumber { get; init; } = string.Empty;
    public string? Imei { get; init; }
    public string? Imsi { get; init; }
    public string? Carrier { get; init; }
    public bool IsBurner { get; init; }
}

public sealed class CaseLocationDto
{
    public int CaseId { get; init; }
    public int LocationId { get; init; }
    public string CaseRole { get; init; } = string.Empty;
    public decimal ConfidenceScore { get; init; }
    public string? Name { get; init; }
    public string? Address { get; init; }
    public decimal? Latitude { get; init; }
    public decimal? Longitude { get; init; }
    public DateTime? ObservedAt { get; init; }
}

public sealed class EvidenceDto
{
    public int RelationshipId { get; init; }
    public string RelationshipType { get; init; } = string.Empty;
    public string? Description { get; init; }
    public decimal? ConfidenceScore { get; init; }
    public DateTime DetectedOn { get; init; }
    public int? SourcePersonId { get; init; }
    public int? SourceVehicleId { get; init; }
    public int? SourcePhoneId { get; init; }
    public int? SourceLocationId { get; init; }
    public int? TargetPersonId { get; init; }
    public int? TargetVehicleId { get; init; }
    public int? TargetPhoneId { get; init; }
    public int? TargetLocationId { get; init; }
}
