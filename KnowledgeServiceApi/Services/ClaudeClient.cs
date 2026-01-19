using Claudia;
using KnowledgeServiceApi.Models.DTOs;
using KnowledgeServiceApi.Services;
using System.Text.Json;

public class ClaudeClient : ILLMClient
{
    private readonly Anthropic _anthropic;
    private readonly ILogger<ClaudeClient> _logger;

    public ClaudeClient(Anthropic anthropic, ILogger<ClaudeClient> logger)
    {
        _anthropic = anthropic;
        _logger = logger;
    }

    /// <summary>
    /// Development-only mock for testing without calling Claude.
    /// </summary>
    public Task<AiResultDto> GenerateMockNoteEnrichmentAsync(string noteContent, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("MockClaudeClient called with noteContent: {Content}", noteContent);

        var enrichment = new AiResultDto
        {
            Summary = "This is a mock summary of the note content.",
            KeyPoints = new List<string>
            {
                "Key point 1 extracted from note",
                "Key point 2 extracted from note"
            },
            RecommendedActions = new List<string>
            {
                "Action 1 suggested",
                "Action 2 suggested"
            },
            RiskLevel = "Medium"
        };

        return Task.FromResult(enrichment);
    }

    /// <summary>
    /// Calls Claude to generate AI enrichment with strict JSON validation.
    /// </summary>
    public async Task<AiResultDto> GenerateNoteEnrichmentAsync(string noteContent, CancellationToken cancellationToken = default)
    {
        // Build prompt (verbatim string for C# 10)
        var prompt = $@"You are an AI assistant. Given the following note content, return a JSON object with these fields:
- summary: 2-3 line summary
- keyPoints: list of 2-5 key points
- recommendedActions: list of 1-3 actions
- riskLevel: Low|Medium|High

Note content:
{ noteContent}
        

Respond strictly as JSON only, no extra commentary.";

        try
        {
            var response = await _anthropic.Messages.CreateAsync(new()
            {
                Model = Models.Claude3_7Sonnet,
                MaxTokens = 1024,
                Messages = new[]
                {
                    new Message { Role = "user", Content = prompt }
                }
            }, null, cancellationToken);

            // Extract AI content
            var aiRaw = response.Content?.ToString() ?? "{}";

            // Validate JSON strictly
            AiResultDto? result;
            try
            {
                result = JsonSerializer.Deserialize<AiResultDto>(aiRaw,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
            }
            catch (JsonException jsonEx)
            {
                _logger.LogWarning(jsonEx, "AI returned invalid JSON: {RawContent}", aiRaw);
                throw new InvalidDataException("AI returned invalid JSON", jsonEx);
            }

            if (result == null)
            {
                _logger.LogWarning("AI returned null JSON object: {RawContent}", aiRaw);
                throw new InvalidDataException("AI returned null JSON");
            }

            // Optional: Validate required fields
            if (string.IsNullOrWhiteSpace(result.Summary) ||
                result.KeyPoints == null || result.RecommendedActions == null ||
                string.IsNullOrWhiteSpace(result.RiskLevel))
            {
                _logger.LogWarning("AI returned JSON with missing fields: {RawContent}", aiRaw);
                throw new InvalidDataException("AI returned JSON with missing required fields");
            }

            return result;
        }
        catch (Exception ex) when (!(ex is InvalidDataException))
        {
            // Log without exposing the prompt (to avoid leaking secrets)
            _logger.LogError(ex, "Failed to generate AI enrichment");
            throw new ApplicationException("AI enrichment failed, please try again later", ex);
        }
    }
}
