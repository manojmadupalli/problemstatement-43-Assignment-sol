public interface IMovieService
{
    Task<IEnumerable<Movie>> GetAllAsync();
    Task<Movie> GetByIdAsync(int id);
    Task<IEnumerable<Movie>> GetByDirectorIdAsync(int directorId);
    Task<Movie> CreateAsync(Movie movie);
    Task<Movie> UpdateAsync(int id, Movie movie);
    Task<bool> DeleteAsync(int id);
}
