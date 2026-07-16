namespace EvidenceRelationship.API.DTOs;

public sealed class GraphNodeDto
{
    public string Id { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public string NodeType { get; init; } = string.Empty;
    public string Color { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}

public sealed class GraphEdgeDto
{
    public string Source { get; init; } = string.Empty;
    public string Target { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public string RelationshipType { get; init; } = string.Empty;
    public decimal ConfidenceScore { get; init; }
    public string LineStyle { get; init; } = string.Empty;
    public string Color { get; init; } = string.Empty;
    public string Explanation { get; init; } = string.Empty;
}

public sealed class GraphResponseDto
{
    public HashSet<GraphNodeDto> Nodes { get; init; } = new(new GraphNodeDtoComparer());
    public HashSet<GraphEdgeDto> Edges { get; init; } = new(new GraphEdgeDtoComparer());
}

public sealed class GraphNodeDtoComparer : IEqualityComparer<GraphNodeDto>
{
    public bool Equals(GraphNodeDto? x, GraphNodeDto? y)
    {
        if (ReferenceEquals(x, y))
        {
            return true;
        }

        if (x is null || y is null)
        {
            return false;
        }

        return string.Equals(x.Id, y.Id, StringComparison.OrdinalIgnoreCase);
    }

    public int GetHashCode(GraphNodeDto obj)
    {
        return StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Id);
    }
}

public sealed class GraphEdgeDtoComparer : IEqualityComparer<GraphEdgeDto>
{
    public bool Equals(GraphEdgeDto? x, GraphEdgeDto? y)
    {
        if (ReferenceEquals(x, y))
        {
            return true;
        }

        if (x is null || y is null)
        {
            return false;
        }

        return string.Equals(x.Source, y.Source, StringComparison.OrdinalIgnoreCase)
               && string.Equals(x.Target, y.Target, StringComparison.OrdinalIgnoreCase)
               && string.Equals(x.RelationshipType, y.RelationshipType, StringComparison.OrdinalIgnoreCase)
               && string.Equals(x.Label, y.Label, StringComparison.OrdinalIgnoreCase);
    }

    public int GetHashCode(GraphEdgeDto obj)
    {
        return HashCode.Combine(
            StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Source),
            StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Target),
            StringComparer.OrdinalIgnoreCase.GetHashCode(obj.RelationshipType),
            StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Label));
    }
}
