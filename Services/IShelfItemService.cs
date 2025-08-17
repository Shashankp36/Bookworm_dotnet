using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace for ShelfItem model

namespace Bookworm.Services
{
    public interface IShelfItemService
    {
        Task<ShelfItem> SaveShelfItemAsync(ShelfItem shelfItem);
        Task<ShelfItem?> GetShelfItemByIdAsync(int id);
        Task<IEnumerable<ShelfItem>> GetAllShelfItemsAsync();
        Task DeleteShelfItemAsync(int id);

        Task<IEnumerable<ShelfItem>> GetItemsByShelfIdAsync(int shelfId);
        Task<IEnumerable<ShelfItem>> GetPurchasedItemsByShelfIdAsync(int shelfId);
        Task<IEnumerable<ShelfItem>> GetRentedItemsByShelfIdAsync(int shelfId);
        Task<ShelfItem> UpdateShelfItemAsync(ShelfItem shelfItem);
        Task DeleteShelfItemByRentalIdAsync(int rentalId);
    }
}
