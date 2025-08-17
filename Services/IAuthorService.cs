using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with your actual namespace for Author model

namespace Bookworm.Services
{
    public interface IAuthorService
    {
        Task<Author> SaveAuthorAsync(Author author);
        Task<Author?> GetAuthorByIdAsync(int id);
        Task<IEnumerable<Author>> GetAllAuthorsAsync();
        Task DeleteAuthorAsync(int id);
    }
}
