using Bookworm.Model;
 
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bookworm.Services
{
    public interface IShelfService
    {
        Task<Shelf> CreateOrUpdateShelfAsync(Shelf shelf);
        Task<Shelf?> GetShelfByIdAsync(int id);
        Task<Shelf?> GetShelfByUserIdAsync(int userId);
        Task DeleteShelfByIdAsync(int id);
    }
}
