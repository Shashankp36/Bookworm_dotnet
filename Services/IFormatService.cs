using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace for Format model

namespace Bookworm.Services
{
    public interface IFormatService
    {
        Task<Format> SaveFormatAsync(Format format);
        Task<Format?> GetFormatByIdAsync(int id);
        Task<IEnumerable<Format>> GetAllFormatsAsync();
        Task DeleteFormatAsync(int id);
    }
}
