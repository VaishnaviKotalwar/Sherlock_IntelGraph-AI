using EvidenceRelationship.API.DTOs;
using EvidenceRelationship.API.Models;

namespace EvidenceRelationship.API.Services;

public sealed class GraphService
{
    public GraphResponseDto BuildGraph(
        Case investigationCase,
        IReadOnlyCollection<Person> persons,
        IReadOnlyCollection<Vehicle> vehicles,
        IReadOnlyCollection<Phone> phones,
        IReadOnlyCollection<Location> locations,
        IReadOnlyCollection<Relationship> relationships)
    {
        ArgumentNullException.ThrowIfNull(investigationCase);

        var nodes = new Dictionary<string, GraphNodeDto>(StringComparer.OrdinalIgnoreCase);
        var edges = new List<GraphEdgeDto>();

        AddNode(nodes, new GraphNodeDto
        {
            Id = $"case:{investigationCase.CaseId}",
            Label = string.IsNullOrWhiteSpace(investigationCase.CaseNumber)
                ? investigationCase.Title
                : $"{investigationCase.CaseNumber} - {investigationCase.Title}",
            Type = "Case",
            Color = "#1F77B4"
        });

        foreach (var person in persons)
        {
            AddNode(nodes, new GraphNodeDto
            {
                Id = $"person:{person.PersonId}",
                Label = $"{person.FirstName} {person.LastName}".Trim(),
                Type = "Person",
                Color = "#2CA02C"
            });
        }

        foreach (var vehicle in vehicles)
        {
            AddNode(nodes, new GraphNodeDto
            {
                Id = $"vehicle:{vehicle.VehicleId}",
                Label = string.IsNullOrWhiteSpace(vehicle.PlateNumber)
                    ? $"Vehicle {vehicle.VehicleId}"
                    : vehicle.PlateNumber,
                Type = "Vehicle",
                Color = "#FF7F0E"
            });
        }

        foreach (var phone in phones)
        {
            AddNode(nodes, new GraphNodeDto
            {
                Id = $"phone:{phone.PhoneId}",
                Label = string.IsNullOrWhiteSpace(phone.PhoneNumber)
                    ? $"Phone {phone.PhoneId}"
                    : phone.PhoneNumber,
                Type = "Phone",
                Color = "#9467BD"
            });
        }

        foreach (var location in locations)
        {
            AddNode(nodes, new GraphNodeDto
            {
                Id = $"location:{location.LocationId}",
                Label = !string.IsNullOrWhiteSpace(location.Name)
                    ? location.Name
                    : location.Address ?? $"Location {location.LocationId}",
                Type = "Location",
                Color = "#D62728"
            });
        }

        foreach (var relationship in relationships)
        {
            var source = ResolveNodeId(
                relationship.SourcePersonId,
                relationship.SourceVehicleId,
                relationship.SourcePhoneId,
                relationship.SourceLocationId);

            var target = ResolveNodeId(
                relationship.TargetPersonId,
                relationship.TargetVehicleId,
                relationship.TargetPhoneId,
                relationship.TargetLocationId);

            if (source is null || target is null)
            {
                continue;
            }

            EnsureNodeExists(nodes, source);
            EnsureNodeExists(nodes, target);

            edges.Add(new GraphEdgeDto
            {
                Source = source,
                Target = target,
                Label = relationship.RelationshipType,
                ConfidenceScore = relationship.ConfidenceScore ?? 0m
            });
        }

        return new GraphResponseDto
        {
            Nodes = nodes.Values.ToList(),
            Edges = edges
        };
    }

    private static void AddNode(IDictionary<string, GraphNodeDto> nodes, GraphNodeDto node)
    {
        if (!nodes.ContainsKey(node.Id))
        {
            nodes[node.Id] = node;
        }
    }

    private static void EnsureNodeExists(IDictionary<string, GraphNodeDto> nodes, string nodeId)
    {
        if (nodes.ContainsKey(nodeId))
        {
            return;
        }

        AddNode(nodes, CreateFallbackNode(nodeId));
    }

    private static GraphNodeDto CreateFallbackNode(string nodeId)
    {
        var parts = nodeId.Split(':', 2, StringSplitOptions.TrimEntries);
        var typeKey = parts[0].ToLowerInvariant();
        var entityId = parts.Length > 1 ? parts[1] : "Unknown";

        return typeKey switch
        {
            "person" => new GraphNodeDto
            {
                Id = nodeId,
                Label = $"Person {entityId}",
                Type = "Person",
                Color = "#2CA02C"
            },
            "vehicle" => new GraphNodeDto
            {
                Id = nodeId,
                Label = $"Vehicle {entityId}",
                Type = "Vehicle",
                Color = "#FF7F0E"
            },
            "phone" => new GraphNodeDto
            {
                Id = nodeId,
                Label = $"Phone {entityId}",
                Type = "Phone",
                Color = "#9467BD"
            },
            "location" => new GraphNodeDto
            {
                Id = nodeId,
                Label = $"Location {entityId}",
                Type = "Location",
                Color = "#D62728"
            },
            _ => new GraphNodeDto
            {
                Id = nodeId,
                Label = $"Entity {entityId}",
                Type = "Unknown",
                Color = "#6C757D"
            }
        };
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
