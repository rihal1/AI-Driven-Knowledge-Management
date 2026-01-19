using KnowledgeNoteServiceApi.Models.Domain;

namespace KnowledgeNoteServiceApi.Repositories;

public interface IKnowledgeNoteRepository
{
    Task<KnowledgeNote?> AddAsync(KnowledgeNote note);
    Task<KnowledgeNote?> GetByIdAsync(Guid id);
    Task<List<KnowledgeNote>> GetAllAsync();
    Task<KnowledgeNote?> UpdateAsync(KnowledgeNote note);
    Task DeleteAsync(KnowledgeNote note);
}

