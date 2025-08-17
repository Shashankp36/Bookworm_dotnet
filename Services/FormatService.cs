using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace for Format model
using Bookworm.Data;  // Replace with actual namespace for DbContext
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public class FormatService : IFormatService
    {
        private readonly BookwormDbContext _context;

        public FormatService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<Format> SaveFormatAsync(Format format)
        {
            _context.Formats.Add(format);
            await _context.SaveChangesAsync();
            return format;
        }

        public async Task<Format?> GetFormatByIdAsync(int id)
        {
            return await _context.Formats.FindAsync(id);
        }

        public async Task<IEnumerable<Format>> GetAllFormatsAsync()
        {
            return await _context.Formats.ToListAsync();
        }

        public async Task DeleteFormatAsync(int id)
        {
            var format = await _context.Formats.FindAsync(id);
            if (format != null)
            {
                _context.Formats.Remove(format);
                await _context.SaveChangesAsync();
            }
        }
    }
}
