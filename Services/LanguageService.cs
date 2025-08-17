using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace for Language model
using Bookworm.Data;  // Replace with actual namespace for DbContext
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public class LanguageService : ILanguageService
    {
        private readonly BookwormDbContext _context;

        public LanguageService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<Language> SaveLanguageAsync(Language language)
        {
            _context.Languages.Add(language);
            await _context.SaveChangesAsync();
            return language;
        }

        public async Task<Language?> GetLanguageByIdAsync(int id)
        {
            return await _context.Languages.FindAsync(id);
        }

        public async Task<IEnumerable<Language>> GetAllLanguagesAsync()
        {
            return await _context.Languages.ToListAsync();
        }

        public async Task DeleteLanguageAsync(int id)
        {
            var language = await _context.Languages.FindAsync(id);
            if (language != null)
            {
                _context.Languages.Remove(language);
                await _context.SaveChangesAsync();
            }
        }
    }
}
