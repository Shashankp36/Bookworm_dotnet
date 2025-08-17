using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace for ShelfItem
using Bookworm.Data;  // Replace with actual namespace for DbContext
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public class ShelfItemService : IShelfItemService
    {
        private readonly BookwormDbContext _context;

        public ShelfItemService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<ShelfItem> SaveShelfItemAsync(ShelfItem item)
        {
            _context.ShelfItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<IEnumerable<ShelfItem>> GetAllShelfItemsAsync()
        {
            return await _context.ShelfItems.ToListAsync();
        }

        public async Task<ShelfItem?> GetShelfItemByIdAsync(int id)
        {
            return await _context.ShelfItems.FindAsync(id);
        }

        public async Task DeleteShelfItemAsync(int id)
        {
            var item = await _context.ShelfItems.FindAsync(id);
            if (item != null)
            {
                _context.ShelfItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<ShelfItem>> GetItemsByShelfIdAsync(int shelfId)
        {
            return await _context.ShelfItems
                .Where(s => s.ShelfId == shelfId)
                .ToListAsync();
        }

        public async Task<IEnumerable<ShelfItem>> GetPurchasedItemsByShelfIdAsync(int shelfId)
        {
            return await _context.ShelfItems
      .Include(s => s.Purchase.User)
    .Include(s => s.Purchase.Product)          // Assuming ShelfItem has a Product navigation property
               // Assuming ShelfItem has a User navigation property
    .Include(s => s.Format)           // Assuming ShelfItem has a Format navigation property
    .Where(s => s.ShelfId == shelfId && s.AccessType == AccessType.PURCHASE)
    .ToListAsync();
        }

        public async Task<IEnumerable<ShelfItem>> GetRentedItemsByShelfIdAsync(int shelfId)
        {
            return await _context.ShelfItems
                .Include(s => s.Rental.User)
    .Include(s => s.Rental.Product)          // Assuming ShelfItem has a Product navigation property                                          // Assuming ShelfItem has a User navigation property
    .Include(s => s.Format)
                .Where(s => s.ShelfId == shelfId && s.AccessType == AccessType.RENTAL)
                .ToListAsync();
        }

        public async Task<ShelfItem> UpdateShelfItemAsync(ShelfItem item)
        {
            _context.ShelfItems.Update(item);
            await _context.SaveChangesAsync();
            return item;
        }


        public async Task DeleteShelfItemByRentalIdAsync(int rentalId)
        {
            var items = await _context.ShelfItems
                .Where(s => s.RentalId == rentalId)
                .ToListAsync();

            if (items.Any())
            {
                _context.ShelfItems.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
        }

    }
}
