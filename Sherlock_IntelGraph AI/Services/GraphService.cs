using EvidenceRelationship.API.DTOs;
using EvidenceRelationship.API.Models;

namespace EvidenceRelationship.API.Services;

public sealed class GraphService
{
    public GraphResponseDto BuildGraph(
        int investigationCaseId,
        IReadOnlyCollection<Case> cases)
    {
        ArgumentNullException.ThrowIfNull(cases);

        if (!cases.Any(c => c.CaseId == investigationCaseId))
        {
            throw new KeyNotFoundException($"Case {investigationCaseId} was not found.");
        }

        var nodes = new Dictionary<string, GraphNodeDto>(StringComparer.OrdinalIgnoreCase);
        var edges = new List<GraphEdgeDto>();
        var edgeKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var casesById = cases.ToDictionary(c => c.CaseId);

        foreach (var investigationCase in cases)
        {
            AddCaseNode(nodes, investigationCase);

            foreach (var casePerson in investigationCase.CasePersons)
            {
                var person = casePerson.Person;
                if (person is null)
                {
                    continue;
                }

                AddNode(nodes, new GraphNodeDto
                {
                    Id = $"person:{person.PersonId}",
                    Label = $"{person.FirstName} {person.LastName}".Trim(),
                    NodeType = "Person",
                    Color = "#2CA02C",
                    Icon = "bi-person-fill",
                    Description = string.IsNullOrWhiteSpace(person.Alias)
                        ? $"Person in case {investigationCase.CaseNumber}"
                        : $"Alias: {person.Alias}"
                });

                AddEdge(
                    edges,
                    edgeKeys,
                    $"case:{investigationCase.CaseId}",
                    $"person:{person.PersonId}",
                    string.IsNullOrWhiteSpace(casePerson.CaseRole) ? "Person" : casePerson.CaseRole,
                    casePerson.ConfidenceScore);
            }

            foreach (var caseVehicle in investigationCase.CaseVehicles)
            {
                var vehicle = caseVehicle.Vehicle;
                if (vehicle is null)
                {
                    continue;
                }

                AddNode(nodes, new GraphNodeDto
                {
                    Id = $"vehicle:{vehicle.VehicleId}",
                    Label = string.IsNullOrWhiteSpace(vehicle.PlateNumber)
                        ? $"Vehicle {vehicle.VehicleId}"
                        : vehicle.PlateNumber,
                    NodeType = "Vehicle",
                    Color = "#FF7F0E",
                    Icon = "bi-truck",
                    Description = $"{vehicle.Make} {vehicle.Model}".Trim()
                });

                AddEdge(
                    edges,
                    edgeKeys,
                    $"case:{investigationCase.CaseId}",
                    $"vehicle:{vehicle.VehicleId}",
                    "Vehicle",
                    caseVehicle.ConfidenceScore);
            }

            foreach (var casePhone in investigationCase.CasePhones)
            {
                var phone = casePhone.Phone;
                if (phone is null)
                {
                    continue;
                }

                AddNode(nodes, new GraphNodeDto
                {
                    Id = $"phone:{phone.PhoneId}",
                    Label = string.IsNullOrWhiteSpace(phone.PhoneNumber)
                        ? $"Phone {phone.PhoneId}"
                        : phone.PhoneNumber,
                    NodeType = "Phone",
                    Color = "#9467BD",
                    Icon = "bi-telephone-fill",
                    Description = string.IsNullOrWhiteSpace(phone.Carrier)
                        ? "Phone record"
                        : $"Carrier: {phone.Carrier}"
                });

                AddEdge(
                    edges,
                    edgeKeys,
                    $"case:{investigationCase.CaseId}",
                    $"phone:{phone.PhoneId}",
                    "Phone",
                    casePhone.ConfidenceScore);
            }

            foreach (var caseLocation in investigationCase.CaseLocations)
            {
                var location = caseLocation.Location;
                if (location is null)
                {
                    continue;
                }

                AddNode(nodes, new GraphNodeDto
                {
                    Id = $"location:{location.LocationId}",
                    Label = !string.IsNullOrWhiteSpace(location.Name)
                        ? location.Name
                        : location.Address ?? $"Location {location.LocationId}",
                    NodeType = "Location",
                    Color = "#D62728",
                    Icon = "bi-geo-alt-fill",
                    Description = location.Address ?? "Case location"
                });

                AddEdge(
                    edges,
                    edgeKeys,
                    $"case:{investigationCase.CaseId}",
                    $"location:{location.LocationId}",
                    "Location",
                    caseLocation.ConfidenceScore);
            }

            foreach (var relationship in investigationCase.Relationships)
            {
                var evidenceNodeId = $"evidence:{relationship.RelationshipId}";

                AddNode(nodes, new GraphNodeDto
                {
                    Id = evidenceNodeId,
                    Label = BuildEvidenceLabel(relationship),
                    NodeType = "Evidence",
                    Color = "#6C757D",
                    Icon = "bi-file-earmark-text-fill",
                    Description = relationship.Description ?? "Relationship evidence"
                });

                AddEdge(
                    edges,
                    edgeKeys,
                    $"case:{investigationCase.CaseId}",
                    evidenceNodeId,
                    "Evidence",
                    relationship.ConfidenceScore ?? 0m);

                if (TryExtractTargetCaseId(relationship.Description, out var targetCaseId)
                    && targetCaseId != investigationCase.CaseId
                    && casesById.TryGetValue(targetCaseId, out var connectedCase)
                    && !ContainsDifferentMo(relationship.RelationshipType))
                {
                    AddCaseNode(nodes, connectedCase);

                    AddEdge(
                        edges,
                        edgeKeys,
                        $"case:{investigationCase.CaseId}",
                        $"case:{connectedCase.CaseId}",
                        BuildCaseRelationshipLabel(relationship),
                        relationship.ConfidenceScore ?? 0m);
                }
            }
        }

        return new GraphResponseDto
        {
            Nodes = nodes.Values.ToHashSet(new GraphNodeDtoComparer()),
            Edges = edges.ToHashSet(new GraphEdgeDtoComparer())
        };
    }

    private static void AddCaseNode(IDictionary<string, GraphNodeDto> nodes, Case investigationCase)
    {
        AddNode(nodes, new GraphNodeDto
        {
            Id = $"case:{investigationCase.CaseId}",
            Label = string.IsNullOrWhiteSpace(investigationCase.CaseNumber)
                ? investigationCase.Title
                : $"{investigationCase.CaseNumber} - {investigationCase.Title}",
            NodeType = "Case",
            Color = "#1F77B4",
            Icon = "bi-folder-fill",
            Description = investigationCase.Description ?? investigationCase.Title
        });
    }

    private static void AddNode(IDictionary<string, GraphNodeDto> nodes, GraphNodeDto node)
    {
        if (!nodes.ContainsKey(node.Id))
        {
            nodes[node.Id] = node;
        }
    }

    private static void AddEdge(
        ICollection<GraphEdgeDto> edges,
        ISet<string> edgeKeys,
        string source,
        string target,
        string label,
        decimal confidenceScore,
        string? relationshipType = null,
        string lineStyle = "solid",
        string color = "#94a3b8",
        string? explanation = null)
    {
        var normalizedLabel = string.IsNullOrWhiteSpace(label) ? "Related" : label.Trim();
        var key = $"{source}|{target}|{normalizedLabel}";

        if (!edgeKeys.Add(key))
        {
            return;
        }

        edges.Add(new GraphEdgeDto
        {
            Source = source,
            Target = target,
            Label = normalizedLabel,
            RelationshipType = string.IsNullOrWhiteSpace(relationshipType) ? normalizedLabel : relationshipType,
            ConfidenceScore = confidenceScore,
            LineStyle = lineStyle,
            Color = color,
            Explanation = explanation ?? string.Empty
        });
    }

    private static bool ContainsDifferentMo(string? relationshipType)
    {
        return !string.IsNullOrWhiteSpace(relationshipType)
               && relationshipType.Contains("Different MO", StringComparison.OrdinalIgnoreCase);
    }

    private static string BuildEvidenceLabel(Relationship relationship)
    {
        if (!string.IsNullOrWhiteSpace(relationship.Description))
        {
            var description = relationship.Description.Trim();
            const int maxLength = 80;
            return description.Length <= maxLength
                ? description
                : $"{description[..maxLength]}...";
        }

        return string.IsNullOrWhiteSpace(relationship.RelationshipType)
            ? $"Evidence #{relationship.RelationshipId}"
            : relationship.RelationshipType;
    }

    private static string BuildCaseRelationshipLabel(Relationship relationship)
    {
        var relationshipType = string.IsNullOrWhiteSpace(relationship.RelationshipType)
            ? "Related"
            : relationship.RelationshipType.Trim();

        if (!relationship.ConfidenceScore.HasValue)
        {
            return relationshipType;
        }

        return $"{relationshipType} ({Math.Round(relationship.ConfidenceScore.Value)}%)";
    }

    private static bool TryExtractTargetCaseId(string? description, out int caseId)
    {
        caseId = 0;
        if (string.IsNullOrWhiteSpace(description))
        {
            return false;
        }

        const string marker = "TargetCaseId=";
        var markerIndex = description.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (markerIndex < 0)
        {
            return false;
        }

        var start = markerIndex + marker.Length;
        var end = start;

        while (end < description.Length && char.IsDigit(description[end]))
        {
            end++;
        }

        if (end == start)
        {
            return false;
        }

        return int.TryParse(description[start..end], out caseId) && caseId > 0;
    }

    private static string? ResolveNodeId(
        int? personId,
        int? vehicleId,
        int? phoneId,
        int? locationId)
    {
        if (personId.HasValue)
        {
            return $"person:{personId.Value}";
        }

        if (vehicleId.HasValue)
        {
            return $"vehicle:{vehicleId.Value}";
        }

        if (phoneId.HasValue)
        {
            return $"phone:{phoneId.Value}";
        }

        if (locationId.HasValue)
        {
            return $"location:{locationId.Value}";
        }

        return null;
    }
}
