using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model;  // Replace with actual namespace for Discount model
using Bookworm.Data;   // Replace with actual namespace for DbContext
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public class DiscountService : IDiscountService
    {
        private readonly BookwormDbContext _context;

        public DiscountService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<Discount> SaveDiscountAsync(Discount discount)
        {
            _context.Discounts.Update(discount);
            await _context.SaveChangesAsync();
            return discount;
        }

        public async Task<List<Discount>> GetAllDiscountsAsync()
        {
            return await _context.Discounts.ToListAsync();
        }

        public async Task<Discount?> GetDiscountByIdAsync(int id)
        {
            return await _context.Discounts.FindAsync(id);
        }

        public async Task DeleteDiscountAsync(int id)
        {
            var discount = await _context.Discounts.FindAsync(id);
            if (discount != null)
            {
                _context.Discounts.Remove(discount);
                await _context.SaveChangesAsync();
            }
        }
    }
}
