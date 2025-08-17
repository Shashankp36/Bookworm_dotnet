using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with your actual namespace for Author model
using Bookworm.Data;  // Replace with your actual namespace for DbContext
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly BookwormDbContext _context;

        public AuthorService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<Author> SaveAuthorAsync(Author author)
        {
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            return author;
        }

        public async Task<Author?> GetAuthorByIdAsync(int id)
        {
            return await _context.Authors.FindAsync(id);
        }

        public async Task<IEnumerable<Author>> GetAllAuthorsAsync()
        {
            return await _context.Authors.ToListAsync();
        }

        public async Task DeleteAuthorAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author != null)
            {
                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();
            }
        }
    }
}
