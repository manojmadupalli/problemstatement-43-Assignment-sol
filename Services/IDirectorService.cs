using System.Collections.Generic;
using System.Threading.Tasks;


public interface IDirectorService
{
    Task<IEnumerable<Director>> GetAllAsync();
    Task<Director> GetByIdAsync(int id);
    Task<Director> CreateAsync(Director director);
    Task<Director> UpdateAsync(int id, Director director);
    Task<bool> DeleteAsync(int id);
}
