using System;
namespace KnowledgeServiceApi.Models.DTOs;

public class AiResultDto
{
    public string Summary { get; set; } = string.Empty;
    public List<string> KeyPoints { get; set; } = new();
    public List<string> RecommendedActions { get; set; } = new();
    public string RiskLevel { get; set; } = "Low"; // Low|Medium|High
}
