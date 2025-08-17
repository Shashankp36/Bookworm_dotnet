using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bookworm.Data; // Assuming your AppDbContext lives here
using Bookworm.Dto;
using Bookworm.Model;
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public interface IOrderHistoryService
    {
        Task<List<OrderItemHistoryDTO>> GetOrderHistoryByUserIdAsync(int userId);
    }

    public class OrderHistoryService : IOrderHistoryService
    {
        private readonly BookwormDbContext _context;

        public OrderHistoryService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderItemHistoryDTO>> GetOrderHistoryByUserIdAsync(int userId)
        {
            var history = new List<OrderItemHistoryDTO>();

            // Purchases
            var purchases = await _context.Purchases
         .Include(p => p.Order)
         .Include(p => p.Product)
             .ThenInclude(prod => prod.Format) // <-- ADD THIS
         .Include(p => p.Product.Author)
         .Include(p => p.Product.Publisher)
         .Where(p => p.User.UserId == userId)
         .ToListAsync();

            foreach (var p in purchases)
            {
                history.Add(new OrderItemHistoryDTO(
                    p.Order?.OrderId ?? 0,
                    p.Product.ProductId,
                    "purchase",
                    p.PricePaid,
                    p.PurchaseDate,
                    null,
                    null,
                    new ProductDTO(p.Product)
                ));
            }

            // Rentals
            var rentals = await _context.Rentals
     .Include(r => r.Order)
     .Include(r => r.Product)
         .ThenInclude(prod => prod.Format) // <-- ADD THIS
     .Include(r => r.Product.Author)
     .Include(r => r.Product.Publisher)
     .Where(r => r.User.UserId == userId)
     .ToListAsync();

            foreach (var r in rentals)
            {
                history.Add(new OrderItemHistoryDTO(
                    r.Order?.OrderId ?? 0,
                    r.Product.ProductId,
                    "rental",
                    r.PricePaid,
                    null,
                    r.RentalStart,
                    r.RentalEnd,
                    new ProductDTO(r.Product)
                ));
            }

            return history;
        }
    }
}
