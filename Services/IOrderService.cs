using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model;  // Replace with actual namespace for Order, User
using System;

namespace Bookworm.Services
{
    public interface IOrderService
    {
        Task<Order> SaveOrderAsync(Order order);
        Task<Order?> GetOrderByIdAsync(int id);
        Task<List<Order>> GetAllOrdersAsync();
        Task DeleteOrderAsync(int id);
        Task<List<Order>> GetOrdersByUserAsync(User user);
        Task<List<Order>> GetOrdersByUserIdAsync(int userId);
        Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status);
        Task<Order> CreateOrderAsync(int userId, decimal amount);
    }
}
