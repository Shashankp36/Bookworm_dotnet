using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace for models
using Bookworm.Dto;   // Replace with actual namespace for AddCartItemRequest DTO

namespace Bookworm.Services
{
    public interface ICartItemService
    {
        Task<CartItem> SaveCartItemAsync(CartItem cartItem);

        Task<CartItem?> GetCartItemByIdAsync(int id);

        Task<List<CartItem>> GetAllCartItemsAsync();

        Task<List<CartItem>> GetItemsByCartIdAsync(int cartId);

        Task DeleteCartItemAsync(int productId, int cartId);

        Task ClearCartAsync(int cartId);

        Task<CartItem?> ApplyDiscountToCartItemAsync(int cartItemId, Discount discount);

        Task<CartItem?> FindItemByCartAndProductAsync(int cartId, int productId);

        Task<CartItem> AddOrUpdateItemAsync(Cart cart, AddCartItemRequest cartItemRequest, Product product);
    }
}
