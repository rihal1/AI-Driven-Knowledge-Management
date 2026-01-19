using KnowledgeNoteServiceApi.Models.Domain;
using KnowledgeNoteServiceApi.Services;
using KnowledgeServiceApi.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KnowledgeNoteServiceApi.Controllers
{
    [ApiController]
    [Route("api/notes")]
    [Authorize]
    public class NotesController : ControllerBase
    {
        private readonly IKnowledgeService _service;

        public NotesController(IKnowledgeService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<KnowledgeNote?>> CreateNote(CreateKnowledgeNoteDto request)
        {
           var note = await _service.CreateNoteAsync(request);
           return note is null ? NotFound() : CreatedAtAction("GetById", "Notes", new { id = note.Id }, note);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<KnowledgeNote>> GetById(Guid id)
        {
            var note = await _service.GetNoteByIdAsync(id);
            return note is null ? NotFound() : note;
        }

        [HttpGet]
        public async Task<ActionResult<List<KnowledgeNote>>> GetAllNotes()
        {
            var notes = await _service.GetAllNotesAsync();
            return notes;
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteNote(Guid id)
        {
            await _service.DeleteNoteAsync(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<KnowledgeNote>> UpdateNote(Guid id , UpdateKnowledgeNoteDto note)
        {
           var updatedNote = await _service.UpdateNoteAsync(id, note);
            return updatedNote is null ? NotFound() : updatedNote;
        }

        [HttpPost("{id}/ai")]
        public async Task<ActionResult<AiResultDto>> GenerateAiForNote(Guid id)
        {
            var enrichment = await _service.GenerateAiEnrichmentAsync(id);
            return enrichment; // structured JSON returned
            
        }
    }

}
