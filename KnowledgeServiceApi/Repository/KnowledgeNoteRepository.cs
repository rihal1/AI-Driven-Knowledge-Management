using KnowledgeNoteServiceApi.Models.Domain;
using KnowledgeNoteServiceApi.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KnowledgeServiceApi.Repositories;

public class KnowledgeNoteRepository : IKnowledgeNoteRepository
{
    private readonly ApplicationDbContext _context;

    public KnowledgeNoteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<KnowledgeNote?> AddAsync(KnowledgeNote note)
    {
        _context.KnowledgeNotes.Add(note);
        await _context.SaveChangesAsync();
        return await GetByIdAsync(note.Id);
    }

    public async Task<KnowledgeNote?> GetByIdAsync(Guid id)
    {
        return await _context.KnowledgeNotes
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.Id == id);
    }

    public async Task<KnowledgeNote?> UpdateAsync(KnowledgeNote note)
    {
        _context.KnowledgeNotes.Update(note);
         await _context.SaveChangesAsync();
        return await GetByIdAsync(note.Id);
    }

    public async Task DeleteAsync(KnowledgeNote note)
    {
        _context.KnowledgeNotes.Remove(note);
        await _context.SaveChangesAsync();
    }

    public async Task<List<KnowledgeNote>> GetAllAsync()
    {
        return await _context.KnowledgeNotes.OrderByDescending(x => x.CreatedAtUtc).AsNoTracking().ToListAsync();
    }
    
}
