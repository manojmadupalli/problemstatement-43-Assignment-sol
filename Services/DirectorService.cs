using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


public class DirectorService : IDirectorService
{
    private readonly AppDbContext _context;
    public DirectorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Director>> GetAllAsync()
    {
        return await _context.Directors.Include(d => d.Movies).ToListAsync();
    }

    public async Task<Director> GetByIdAsync(int id)
    {
        return await _context.Directors.Include(d => d.Movies).FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<Director> CreateAsync(Director director)
    {
        _context.Directors.Add(director);
        await _context.SaveChangesAsync();
        return director;
    }

    public async Task<Director> UpdateAsync(int id, Director director)
    {
        var existing = await _context.Directors.FindAsync(id);
        if (existing == null) return null;

        existing.Name = director.Name;
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var director = await _context.Directors.FindAsync(id);
        if (director == null) return false;
        _context.Directors.Remove(director);
        await _context.SaveChangesAsync();
        return true;
    }
}
