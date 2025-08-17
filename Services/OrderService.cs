using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bookworm.Model;  // Replace with actual namespace for Order, User, OrderStatus
using Bookworm.Data;   // Replace with actual namespace for DbContext
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public class OrderService : IOrderService
    {
        private readonly BookwormDbContext _context;
        private readonly IUserService _userService; // Adjust to your actual interface name

        public OrderService(BookwormDbContext context, IUserService userService)
        {
            _context = context;
            _userService = userService;
        }

        public async Task<Order> SaveOrderAsync(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders.ToListAsync();
        }

        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            return await _context.Orders.FindAsync(id);
        }

        public async Task DeleteOrderAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Order>> GetOrdersByUserAsync(User user)
        {
            return await _context.Orders
                .Where(o => o.User.UserId == user.UserId)
                .ToListAsync();
        }

        public async Task<List<Order>> GetOrdersByUserIdAsync(int userId)
        {
            return await _context.Orders
                .Where(o => o.User.UserId == userId)
                .ToListAsync();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.OrderStatus = status;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<Order> CreateOrderAsync(int userId, decimal amount)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                throw new ArgumentException($"User with ID {userId} not found");

            var order = new Order
            {
                User = user,
                TotalAmount = amount,
                OrderDate = DateTime.UtcNow,
                OrderStatus = OrderStatus.COMPLETED // Assuming you have a matching enum
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return order;
        }
    }
}
