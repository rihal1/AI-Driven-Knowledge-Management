using System;
using KnowledgeServiceApi.Models.DTOs;

namespace KnowledgeServiceApi.Services
{
    public interface ILLMClient
    {
        /// <summary>
        /// Generates AI enrichment JSON for a given note content.
        /// </summary>
        /// <param name="noteContent">The text of the note.</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Structured JSON output</returns>
        Task<AiResultDto> GenerateNoteEnrichmentAsync(string noteContent, CancellationToken cancellationToken = default);
        Task<AiResultDto> GenerateMockNoteEnrichmentAsync(string noteContent, CancellationToken cancellationToken = default);
    }

}

