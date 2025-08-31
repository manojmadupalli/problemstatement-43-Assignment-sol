using System.Collections.Generic;

using Microsoft.EntityFrameworkCore;


public class MovieService : IMovieService
{
    private readonly AppDbContext _context;
    public MovieService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Movie>> GetAllAsync()
    {
        return await _context.Movies.Include(m => m.Director).ToListAsync();
    }

    public async Task<Movie> GetByIdAsync(int id)
    {
        return await _context.Movies.Include(m => m.Director).FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<IEnumerable<Movie>> GetByDirectorIdAsync(int directorId)
    {
        return await _context.Movies.Include(m => m.Director)
            .Where(m => m.DirectorId == directorId).ToListAsync();
    }

    public async Task<Movie> CreateAsync(Movie movie)
    {
        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();
        return movie;
    }

    public async Task<Movie> UpdateAsync(int id, Movie movie)
    {
        var existing = await _context.Movies.FindAsync(id);
        if (existing == null) return null;

        existing.Title = movie.Title;
        existing.ReleaseYear = movie.ReleaseYear;
        existing.DirectorId = movie.DirectorId;
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return false;
        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
        return true;
    }
}
