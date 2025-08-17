using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace for models
using Bookworm.Dto;   // Replace with actual namespace for AddCartItemRequest DTO
using Bookworm.Data;  // Replace with actual namespace for DbContext
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public class CartItemService : ICartItemService
    {
        private readonly BookwormDbContext _context;

        public CartItemService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<CartItem> SaveCartItemAsync(CartItem cartItem)
        {
            _context.CartItems.Update(cartItem);
            await _context.SaveChangesAsync();
            return cartItem;
        }

        public async Task<CartItem?> GetCartItemByIdAsync(int id)
        {
            return await _context.CartItems.FindAsync(id);
        }

        public async Task<List<CartItem>> GetAllCartItemsAsync()
        {
            return await _context.CartItems.ToListAsync();
        }

        public async Task<List<CartItem>> GetItemsByCartIdAsync(int cartId)
        {

            return await _context.CartItems
                .Where(ci => ci.Cart.CartId == cartId).Include(c => c.Product.Author).Include(c => c.Product.Publisher).Include(c => c.Product.Discount).Include(c => c.Product.Genre).Include(c => c.Product.Discount).Include(c => c.Product.Genre).Include(c => c.Product.Language).Include(c => c.Product.Discount).Include(c => c.Product.Genre).Include(c => c.Product.Format)
                .ToListAsync();
        }

        public async Task DeleteCartItemAsync(int productId, int cartId)
        {
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.Cart.CartId == cartId && ci.Product.ProductId == productId);

            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }
        }

        public async Task ClearCartAsync(int cartId)
        {
            var items = await _context.CartItems
                .Where(ci => ci.Cart.CartId == cartId)
                .ToListAsync();

            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }

        public async Task<CartItem?> ApplyDiscountToCartItemAsync(int cartItemId, Discount discount)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem != null)
            {
                cartItem.AppliedDiscount = discount;
                _context.CartItems.Update(cartItem);
                await _context.SaveChangesAsync();
                return cartItem;
            }
            return null;
        }

        public async Task<CartItem?> FindItemByCartAndProductAsync(int cartId, int productId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.Cart.CartId == cartId && ci.Product.ProductId == productId);
        }

        public async Task<CartItem> AddOrUpdateItemAsync(Cart cart, AddCartItemRequest cartItemRequest, Product product)
        {
            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.Cart.CartId == cart.CartId && ci.Product.ProductId == product.ProductId);

            if (existingItem != null)
            {
                existingItem.Days = cartItemRequest.Days;
                existingItem.ItemType = cartItemRequest.ItemType;
                _context.CartItems.Update(existingItem);
                await _context.SaveChangesAsync();
                return existingItem;
            }
            else
            {
                var newItem = new CartItem
                {
                    Cart = cart,
                    Days = cartItemRequest.Days,
                    ItemType = cartItemRequest.ItemType,
                    Product = product
                };
                _context.CartItems.Add(newItem);
                await _context.SaveChangesAsync();
                return newItem;
            }
        }
    }
}
