using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace for Genre model
using Bookworm.Data;  // Replace with actual namespace for DbContext
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public class GenreService : IGenreService
    {
        private readonly BookwormDbContext _context;

        public GenreService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<Genre> SaveGenreAsync(Genre genre)
        {
            _context.Genres.Add(genre);
            await _context.SaveChangesAsync();
            return genre;
        }

        public async Task<Genre?> GetGenreByIdAsync(int id)
        {
            return await _context.Genres.FindAsync(id);
        }

        public async Task<IEnumerable<Genre>> GetAllGenresAsync()
        {
            return await _context.Genres.ToListAsync();
        }

        public async Task DeleteGenreAsync(int id)
        {
            var genre = await _context.Genres.FindAsync(id);
            if (genre != null)
            {
                _context.Genres.Remove(genre);
                await _context.SaveChangesAsync();
            }
        }
    }
}
