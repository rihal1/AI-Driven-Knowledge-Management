using System;
namespace KnowledgeServiceApi.Models.DTOs
{
    public record KnowledgeNoteResponseDto(
    Guid Id,
    string Title,
    string Content,
    List<string>? Tags,
    string CreatedBy,
    DateTime CreatedAtUtc,
    string? AiSummary,
    List<string>? AiKeyPoints,
    List<string>? AiActions,
    string? AiRiskLevel
);
}

