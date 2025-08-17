using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with your namespace
using Bookworm.Data;  // Your DbContext namespace
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public class CartService : ICartService
    {
        private readonly BookwormDbContext _context;

        public CartService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<Cart> CreateCartForUserAsync(User user)
        {
            var cart = new Cart
            {
                User = user,
                CreatedAt = DateTime.UtcNow
            };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
            return cart;
        }

        public async Task<Cart?> GetCartByUserIdAsync(int userId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.AppliedDiscount)
                .FirstOrDefaultAsync(c => c.User.UserId == userId);
        }

        public async Task<bool> DoesCartExistForUserAsync(int userId)
        {
            return await _context.Carts.AnyAsync(c => c.User.UserId == userId);
        }

        public async Task<Cart?> GetCartByIdAsync(int id)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.AppliedDiscount)
                .FirstOrDefaultAsync(c => c.CartId == id);
        }

        public async Task<Cart> SaveCartAsync(Cart cart)
        {
            _context.Carts.Update(cart);
            await _context.SaveChangesAsync();
            return cart;
        }

        public async Task<List<Cart>> GetAllCartsAsync()
        {
            return await _context.Carts.ToListAsync();
        }

        public async Task DeleteCartAsync(int id)
        {
            var cart = await _context.Carts.FindAsync(id);
            if (cart != null)
            {
                _context.Carts.Remove(cart);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteCartByUserIdAsync(int userId)
        {
            var cart = await _context.Carts
                .FirstOrDefaultAsync(c => c.User.UserId == userId);
            if (cart != null)
            {
                _context.Carts.Remove(cart);
                await _context.SaveChangesAsync();
            }
        }

        public decimal CalculateCartTotal(Cart cart)
        {
            decimal total = 0;

            foreach (var item in cart.CartItems)
            {
                decimal finalPrice;

                if (item.ItemType == ItemType.RENTAL)
                {
                    var rentPerDay = item.Product.RentPerDay ;
                    finalPrice = rentPerDay * 7;
                }
                else
                {
                    finalPrice = item.Product.Price ;

                    var discount = item.AppliedDiscount;
                    if (discount != null && discount.DiscountType != null)
                    {
                        switch (discount.DiscountType)
                        {
                            case DiscountType.FLAT:
                                finalPrice -= discount.Value ;
                                break;
                            case DiscountType.PERCENTAGE:
                                var discountAmount = finalPrice * ((discount.Value ) / 100);
                                finalPrice -= discountAmount;
                                break;
                        }
                    }
                }

                if (finalPrice < 0) finalPrice = 0;
                total += finalPrice;
            }

            return total;
        }

        public async Task ClearCartAsync(Cart cart)
        {
            cart.CartItems.Clear();
            _context.Carts.Update(cart);
            await _context.SaveChangesAsync();
        }

        public async Task<Cart> GetCartEntityByUserIdAsync(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                   
                .ThenInclude(ci => ci.Product)
            .ThenInclude(p => p.Format)
                .FirstOrDefaultAsync(c => c.User.UserId == userId);

            if (cart == null)
                throw new Exception($"❌ Cart not found for user ID: {userId}");

            return cart;
        }
        public async Task<List<CartItem>> GetCartItemsWithProductsAsync(int userId)
        {
            return await _context.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.Cart.UserId == userId)
                .ToListAsync();
        }
    }
}
