using System;
namespace KnowledgeServiceApi.Models.DTOs
{
    public record CreateKnowledgeNoteDto(
    string Title,
    string Content,
    List<string>? Tags
);
}

