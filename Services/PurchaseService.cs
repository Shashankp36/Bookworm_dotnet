using Bookworm.Data;
using Bookworm.Model;
using Bookworm.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bookworm.Services
{
    public class PurchaseService : IPurchaseService
    {
        private readonly BookwormDbContext _context;
        private readonly IShelfService _shelfService;
        private readonly IShelfItemService _shelfItemService;

        public PurchaseService(
            BookwormDbContext context,
            IShelfService shelfService,
            IShelfItemService shelfItemService)
        {
            _context = context;
            _shelfService = shelfService;
            _shelfItemService = shelfItemService;
        }

        public async Task<Purchase> SavePurchaseAsync(Purchase purchase)
        {
            if (purchase.PurchaseDate == default)
            {
                purchase.PurchaseDate = DateTime.UtcNow;
            }

            _context.Purchases.Update(purchase);
            await _context.SaveChangesAsync();
            return purchase;
        }

        public async Task<IEnumerable<Purchase>> GetAllPurchasesAsync()
        {
            return await _context.Purchases
                .Include(p => p.User)
                .Include(p => p.Product)
                .ToListAsync();
        }

        public async Task<Purchase> GetPurchaseByIdAsync(int id)
        {
            return await _context.Purchases
                .Include(p => p.User)
                .Include(p => p.Product)
                .FirstOrDefaultAsync(p => p.PurchaseId == id);
        }

        public async Task DeletePurchaseAsync(int id)
        {
            var purchase = await _context.Purchases.FindAsync(id);
            if (purchase != null)
            {
                _context.Purchases.Remove(purchase);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Purchase>> GetPurchasesByUserAsync(int userId)
        {
            return await _context.Purchases
                .Where(p => p.UserId == userId)
                .Include(p => p.Product)
                .ToListAsync();
        }

        public async Task<IEnumerable<Purchase>> GetPurchasesByProductAsync(int productId)
        {
            return await _context.Purchases
                .Where(p => p.ProductId == productId)
                .Include(p => p.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<Purchase>> GetPurchasesBetweenDatesAsync(DateTime start, DateTime end)
        {
            return await _context.Purchases
                .Where(p => p.PurchaseDate >= start && p.PurchaseDate <= end)
                .ToListAsync();
        }

        public async Task<long> CountPurchasesByUserAsync(int userId)
        {
            return await _context.Purchases
                .LongCountAsync(p => p.UserId == userId);
        }

        public async Task<Purchase> SaveAsync(Order order, CartItem item)
        {
            // Reload the product with Author and Publisher included
            var product = await _context.Products
                .Include(p => p.Author)
                .Include(p => p.Publisher)
                .Include(product => product.Discount)
                .FirstOrDefaultAsync(p => p.ProductId == item.Product.ProductId);

            if (product == null)
                throw new Exception("Product not found");

            var price = product.Price;

            var authorRoyalty = price * (product.RoyaltyAuthor / 100m);
            var publisherRoyalty = price * (product.RoyaltyPublisher / 100m);

            var purchase = new Purchase
            {
                Order = order,
                User = order.User,
                Product = product,
                PricePaid = product.DiscountedPrice,
                AuthorRoyalty = authorRoyalty,
                PublisherRoyalty = publisherRoyalty,
                PurchaseDate = DateTime.UtcNow
            };

            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();

            var shelf = await _shelfService.GetShelfByUserIdAsync(purchase.User.UserId);
            var shelfItem = new ShelfItem
            {
                Purchase = purchase,
                Format = product.Format,
                Shelf = shelf,
                AccessType = AccessType.PURCHASE
            };

            await _shelfItemService.SaveShelfItemAsync(shelfItem);

            return purchase;
        }

    }
}
