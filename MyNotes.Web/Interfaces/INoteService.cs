using Microsoft.EntityFrameworkCore;
using MyNotes.Web.Models;
using MyNotes.Web.Repository;

namespace MyNotes.Web.Interfaces;

public interface INoteService
{
    Task<IEnumerable<Note>> GetAll(string search, int page, int pageSize);
    Task<int> Count(string search);
    Task<Note> GetById(int id);
    Task Create(Note product);
    Task Update(Note product);
    Task SoftDelete(int id);
}

public class NoteService : INoteService
{
    private readonly MyNotesDbContext _db;
    public NoteService(MyNotesDbContext db) => _db = db;

    public async Task<IEnumerable<Note>> GetAll(string search, int page, int pageSize)
    {
        var query = _db.Notes
            .Include(p => p.Category)
            .Where(p => !p.IsDeleted);

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(p => p.Title.Contains(search));
        }

        return await query
            .OrderBy(p => p.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> Count(string search)
    {
        var query = _db.Notes.Where(p => !p.IsDeleted);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(p => p.Title.Contains(search));

        return await query.CountAsync();
    }

    public async Task<Note> GetById(int id)
    {
        return await _db.Notes
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
    }

    public async Task Create(Note note)
    {
        _db.Notes.Add(note);
        await _db.SaveChangesAsync();
    }

    public async Task Update(Note note)
    {
        _db.Notes.Update(note);
        await _db.SaveChangesAsync();
    }

    public async Task SoftDelete(int id)
    {
        var note = await _db.Notes.FindAsync(id);
        note.IsDeleted = true;
        await _db.SaveChangesAsync();
    }
}
