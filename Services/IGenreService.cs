using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace for Genre model

namespace Bookworm.Services
{
    public interface IGenreService
    {
        Task<Genre> SaveGenreAsync(Genre genre);
        Task<Genre?> GetGenreByIdAsync(int id);
        Task<IEnumerable<Genre>> GetAllGenresAsync();
        Task DeleteGenreAsync(int id);
    }
}
