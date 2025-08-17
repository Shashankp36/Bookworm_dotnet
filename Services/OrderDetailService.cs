using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bookworm.Data; 
using Bookworm.Model; 
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{

    public class OrderDetailService : IOrderDetailService
    {
        private readonly BookwormDbContext _context;
        public OrderDetailService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<OrderDetail> SaveOrUpdateOrderDetailAsync(OrderDetail orderDetail)
        {
            _context.OrderDetails.Update(orderDetail);
            await _context.SaveChangesAsync();
            return orderDetail;
        }

        public async Task<List<OrderDetail>> GetAllOrderDetailsAsync()
        {
            return await _context.OrderDetails.ToListAsync();
        }

        public async Task<OrderDetail?> GetOrderDetailByIdAsync(int id)
        {
            return await _context.OrderDetails.FindAsync(id);
        }

        public async Task<List<OrderDetail>> GetOrderDetailsByOrderAsync(Order order)
        {
            return await _context.OrderDetails
                .Where(od => od.Order == order)
                .ToListAsync();
        }

        public async Task<List<OrderDetail>> GetOrderDetailsByOrderIdAsync(int orderId)
        {
            return await _context.OrderDetails
                .Where(od => od.Order.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<List<OrderDetail>> GetOrderDetailsByProductAsync(Product product)
        {
            return await _context.OrderDetails
                .Where(od => od.Product == product)
                .ToListAsync();
        }

        public async Task DeleteOrderDetailByIdAsync(int id)
        {
            var detail = await _context.OrderDetails.FindAsync(id);
            if (detail != null)
            {
                _context.OrderDetails.Remove(detail);
                await _context.SaveChangesAsync();
            }
        }

        public async Task SaveOrderDetailsAsync(Order order, ICollection<CartItem> items)
        {
            foreach (var item in items)
            {
                var detail = new OrderDetail
                {
                    Order = order,
                    Product = item.Product,
                    ProductType = item.Product?.Format?.FormatName?.ToUpper()
                    switch
                    {
                        "AUDIOBOOK" => ProductType.AUDIOBOOK,
                        "EBOOK" => ProductType.EBOOK,
                        _ => throw new InvalidOperationException(
                                $"Unknown product format: {item.Product?.Format?.FormatName}")
                    }
            
                };

                _context.OrderDetails.Add(detail);
            }

            await _context.SaveChangesAsync();
        }

    }
}
