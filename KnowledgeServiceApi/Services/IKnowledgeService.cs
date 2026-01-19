using KnowledgeNoteServiceApi.Models.Domain;
using KnowledgeServiceApi.Models.DTOs;

namespace KnowledgeNoteServiceApi.Services;

public interface IKnowledgeService
{
    Task<KnowledgeNote?> CreateNoteAsync(CreateKnowledgeNoteDto note);
    Task<KnowledgeNote?> GetNoteByIdAsync(Guid id);
    Task<List<KnowledgeNote>> GetAllNotesAsync();
    Task<KnowledgeNote?> UpdateNoteAsync(Guid id, UpdateKnowledgeNoteDto note);
    Task DeleteNoteAsync(Guid id);
    Task<AiResultDto> GenerateAiEnrichmentAsync(Guid noteId);
}
