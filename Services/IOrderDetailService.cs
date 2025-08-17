using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bookworm.Data; 
using Bookworm.Model;
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public interface IOrderDetailService
    {
        Task<OrderDetail> SaveOrUpdateOrderDetailAsync(OrderDetail orderDetail);
        Task<List<OrderDetail>> GetAllOrderDetailsAsync();
        Task<OrderDetail?> GetOrderDetailByIdAsync(int id);
        Task<List<OrderDetail>> GetOrderDetailsByOrderAsync(Order order);
        Task<List<OrderDetail>> GetOrderDetailsByProductAsync(Product product);
        Task DeleteOrderDetailByIdAsync(int id);
        Task<List<OrderDetail>> GetOrderDetailsByOrderIdAsync(int orderId);
        Task SaveOrderDetailsAsync(Order order, ICollection<CartItem> items);
    }
}