namespace EvidenceRelationship.API.DTOs;

public sealed class GraphNodeDto
{
    public string Id { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public string Color { get; init; } = string.Empty;
}

public sealed class GraphEdgeDto
{
    public string Source { get; init; } = string.Empty;
    public string Target { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public decimal ConfidenceScore { get; init; }
}

public sealed class GraphResponseDto
{
    public List<GraphNodeDto> Nodes { get; init; } = [];
    public List<GraphEdgeDto> Edges { get; init; } = [];
}
