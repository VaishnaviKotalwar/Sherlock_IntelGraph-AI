using System.ClientModel;
using System.Text.Json;
using EvidenceRelationship.API.DTOs;
using EvidenceRelationship.API.Models;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;

namespace EvidenceRelationship.API.Services;

public sealed class AIRelationshipAnalyzer : IAIRelationshipAnalyzer
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly ChatClient _chatClient;

    public AIRelationshipAnalyzer(IConfiguration configuration)
    {
        // For Groq, this is a Groq API key (create one at https://console.groq.com/keys).
        var apiKey = configuration["OpenAI:ApiKey"]
                     ?? Environment.GetEnvironmentVariable("GROQ_API_KEY")
                     ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("API key is not configured. Set OpenAI:ApiKey (Groq API key) or GROQ_API_KEY.");
        }

        var endpoint = configuration["OpenAI:Endpoint"] ?? "https://api.groq.com/openai/v1";
        var model = configuration["OpenAI:Model"] ?? "llama-3.3-70b-versatile";

        var clientOptions = new OpenAIClientOptions
        {
            Endpoint = new Uri(endpoint)
        };

        _chatClient = new ChatClient(model, new ApiKeyCredential(apiKey), clientOptions);
    }

    public async Task<IReadOnlyList<RelationshipResultDto>> AnalyzeAsync(
        Case sourceCase,
        IReadOnlyList<Case> candidateCases,
        CancellationToken cancellationToken)
    {
        var results = new List<RelationshipResultDto>();

        foreach (var candidateCase in candidateCases)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (candidateCase.CaseId == sourceCase.CaseId)
            {
                continue;
            }

            var result = await AnalyzePairAsync(sourceCase, candidateCase, cancellationToken);
            if(!result.RelationshipType.Contains("Different MO"))
            results.Add(result);
        }

        return results;
    }

    private async Task<RelationshipResultDto> AnalyzePairAsync(
        Case sourceCase,
        Case targetCase,
        CancellationToken cancellationToken)
    {
        var prompt = BuildComparisonPrompt(sourceCase, targetCase);

        var messages = new List<ChatMessage>
        {
            new SystemChatMessage("You are an investigation analyst. Compare two case descriptions for similar modus operandi and return strict JSON only."),
            new UserChatMessage(prompt)
        };

        var options = new ChatCompletionOptions
        {
            Temperature = 0.1f,
            ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat()
        };

        var completion = await _chatClient.CompleteChatAsync(messages, options, cancellationToken);
        var raw = completion.Value.Content.FirstOrDefault()?.Text ?? string.Empty;

        if (!TryParseResult(raw, out var parsedResult))
        {
            return new RelationshipResultDto
            {
                SourceCaseId = sourceCase.CaseId,
                TargetCaseId = targetCase.CaseId,
                RelationshipType = "Unknown MO",
                ConfidenceScore = 0,
                Explanation = "Unable to parse model JSON response.",
                EvidenceSummary = Truncate(raw, 500)
            };
        }

        return new RelationshipResultDto
        {
            SourceCaseId = sourceCase.CaseId,
            TargetCaseId = targetCase.CaseId,
            RelationshipType = parsedResult.RelationshipType ?? "Unknown MO",
            ConfidenceScore = parsedResult.ConfidenceScore,
            Explanation = parsedResult.Explanation ?? "No explanation provided.",
            EvidenceSummary = parsedResult.EvidenceSummary ?? BuildEvidenceSummary(sourceCase, targetCase)
        };
    }

    private static string BuildComparisonPrompt(Case sourceCase, Case targetCase)
    {
        return $@"Compare the following two investigation cases and determine whether they show a similar modus operandi (MO).

Return JSON only with this exact shape:
{{
  ""relationshipType"": ""Similar MO|Different MO|Unknown MO"",
  ""confidenceScore"": 0-100,
  ""explanation"": ""short explanation""
}}

Case A
- CaseId: {sourceCase.CaseId}
- Case Number: {sourceCase.CaseNumber}
- Title: {sourceCase.Title}
- Evidence Description: {sourceCase.Description ?? "N/A"}

Case B
- CaseId: {targetCase.CaseId}
- Case Number: {targetCase.CaseNumber}
- Title: {targetCase.Title}
- Evidence Description: {targetCase.Description ?? "N/A"}";
    }

    private static bool TryParseResult(string raw, out AiRelationshipResponse parsed)
    {
        parsed = new AiRelationshipResponse();

        if (string.IsNullOrWhiteSpace(raw))
        {
            return false;
        }

        var json = ExtractJsonObject(raw);

        try
        {
            var dto = JsonSerializer.Deserialize<AiRelationshipResponse>(json, JsonOptions);
            if (dto is null || string.IsNullOrWhiteSpace(dto.RelationshipType))
            {
                return false;
            }

            parsed = dto;
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static string ExtractJsonObject(string value)
    {
        var start = value.IndexOf('{');
        var end = value.LastIndexOf('}');

        if (start >= 0 && end > start)
        {
            return value[start..(end + 1)];
        }

        return value;
    }

    private static string BuildEvidenceSummary(Case sourceCase, Case targetCase)
    {
        return $"Compared case {sourceCase.CaseNumber} with {targetCase.CaseNumber} using case evidence descriptions.";
    }

    private static string Truncate(string value, int maxLength)
    {
        if (value.Length <= maxLength)
        {
            return value;
        }

        return value[..maxLength];
    }

    private sealed class AiRelationshipResponse
    {
        public string? RelationshipType { get; init; }
        public decimal ConfidenceScore { get; init; }
        public string? Explanation { get; init; }
        public string? EvidenceSummary { get; init; }
    }
}
