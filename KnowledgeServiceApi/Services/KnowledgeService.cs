using KnowledgeNoteServiceApi.Models.Domain;
using KnowledgeNoteServiceApi.Repositories;
using KnowledgeServiceApi.Models.DTOs;
using KnowledgeServiceApi.Services;
using Microsoft.EntityFrameworkCore;

namespace KnowledgeNoteServiceApi.Services;

public class KnowledgeService : IKnowledgeService
{
    private readonly IKnowledgeNoteRepository _repository;
    private readonly ILogger<KnowledgeService>_logger;
    private readonly ILLMClient _llmClient;

    public KnowledgeService(IKnowledgeNoteRepository repository, ILogger<KnowledgeService> logger, ILLMClient lLMClient)
    {
        _repository = repository;
        _logger = logger;
        _llmClient = lLMClient;
    }

    public async Task<KnowledgeNote?> CreateNoteAsync(CreateKnowledgeNoteDto dto)
    {
        //Instead we can use automapper and cretae mapping profile and mapper to map
        var note = new KnowledgeNote
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Content = dto.Content,
            Tags = dto.Tags == null ? null : string.Join(",", dto.Tags),
            CreatedBy = "system",
            CreatedAtUtc = DateTime.UtcNow
        };

        return await _repository.AddAsync(note);
    }

    public async Task<KnowledgeNote?> GetNoteByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<KnowledgeNote?> UpdateNoteAsync(Guid id, UpdateKnowledgeNoteDto dto)
    {
        var existingNote = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Knowledge note not found");

        existingNote.Title = dto.Title;
        existingNote.Content = dto.Content;
        existingNote.Tags = dto.Tags == null ? null : string.Join(",", dto.Tags);

       return await _repository.UpdateAsync(existingNote);
    }

    public async Task DeleteNoteAsync(Guid id)
    {
        var note = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Knowledge note not found");

        await _repository.DeleteAsync(note);
    }

    public async Task<List<KnowledgeNote>> GetAllNotesAsync()
    {
        var notes = await _repository.GetAllAsync();
        return notes;

    }

    public async Task<AiResultDto> GenerateAiEnrichmentAsync(Guid noteId)
    {
        var note = await _repository.GetByIdAsync(noteId)
            ?? throw new KeyNotFoundException($"Note {noteId} not found");

        try
        {
            // Call Claude or mock
            var enrichment = await _llmClient.GenerateMockNoteEnrichmentAsync(note.Content);

            // Store AI results in the note
            note.AiSummary = enrichment.Summary;
            note.AiKeyPoints = string.Join(";", enrichment.KeyPoints);
            note.AiActions = string.Join(";", enrichment.RecommendedActions);
            note.AiRiskLevel = enrichment.RiskLevel;
            note.AiUpdatedAtUtc = DateTime.UtcNow;

            await _repository.UpdateAsync(note);

            return enrichment;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate AI enrichment for note {NoteId}", noteId);
            throw;
        }
    }
}
