using MovieCore.Models;

namespace MovieCore.DomainContracts
{
    public interface IGenreRepository
    {
        Task<IEnumerable<Genre>> GetAllAsync();
        Task<Genre?> GetByNameAsync(string name);
    }
}