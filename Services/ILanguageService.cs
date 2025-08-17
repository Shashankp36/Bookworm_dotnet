using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace for Language model

namespace Bookworm.Services
{
    public interface ILanguageService
    {
        Task<Language> SaveLanguageAsync(Language language);
        Task<Language?> GetLanguageByIdAsync(int id);
        Task<IEnumerable<Language>> GetAllLanguagesAsync();
        Task DeleteLanguageAsync(int id);
    }
}
