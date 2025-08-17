using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with your namespace
using System.Linq;
using System.Threading.Tasks;
using System.Numerics; // For decimal

namespace Bookworm.Services
{
    public interface ICartService
    {
        Task<Cart> SaveCartAsync(Cart cart);
        Task<Cart?> GetCartByIdAsync(int id);
        Task<List<Cart>> GetAllCartsAsync();
        Task DeleteCartAsync(int id);

        // Custom user-specific operations
        Task<Cart> CreateCartForUserAsync(User user);
        Task<Cart?> GetCartByUserIdAsync(int userId);
        Task<bool> DoesCartExistForUserAsync(int userId);
        Task DeleteCartByUserIdAsync(int userId);

        // Cart total calculation
        decimal CalculateCartTotal(Cart cart);

        // Clear cart after order placement
        Task ClearCartAsync(Cart cart);

        Task<Cart> GetCartEntityByUserIdAsync(int userId);

        Task<List<CartItem>> GetCartItemsWithProductsAsync(int userId);
    }
}
