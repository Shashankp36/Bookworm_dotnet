using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace for Shelf model
using Bookworm.Data;  // Replace with actual namespace for DbContext
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public class ShelfService : IShelfService
    {
        private readonly BookwormDbContext _context;

        public ShelfService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<Shelf> CreateOrUpdateShelfAsync(Shelf shelf)
        {
            _context.Shelves.Update(shelf);
            await _context.SaveChangesAsync();
            return shelf;
        }

        public async Task<Shelf?> GetShelfByIdAsync(int id)
        {
            return await _context.Shelves.FindAsync(id);
        }

        public async Task<Shelf?> GetShelfByUserIdAsync(int userId)
        {
            return await _context.Shelves
                .Include(s => s.User) // Ensures User is loaded if needed
                .FirstOrDefaultAsync(s => s.User.UserId == userId);
        }

        public async Task DeleteShelfByIdAsync(int id)
        {
            var shelf = await _context.Shelves.FindAsync(id);
            if (shelf != null)
            {
                _context.Shelves.Remove(shelf);
                await _context.SaveChangesAsync();
            }
        }
    }
}
