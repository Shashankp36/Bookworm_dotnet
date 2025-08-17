using Bookworm.Model;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bookworm.Services
{
    public interface IPurchaseService
    {
        Task<Purchase> SavePurchaseAsync(Purchase purchase);
        Task<Purchase> GetPurchaseByIdAsync(int id);
        Task<IEnumerable<Purchase>> GetAllPurchasesAsync();
        Task DeletePurchaseAsync(int id);

        Task<IEnumerable<Purchase>> GetPurchasesByUserAsync(int userId);
        Task<IEnumerable<Purchase>> GetPurchasesByProductAsync(int productId);
        Task<IEnumerable<Purchase>> GetPurchasesBetweenDatesAsync(DateTime start, DateTime end);
        Task<long> CountPurchasesByUserAsync(int userId);
        Task<Purchase> SaveAsync(Order order, CartItem item);
    }
}
