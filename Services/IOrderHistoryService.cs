using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bookworm.Data; // Assuming your AppDbContext lives here
using Bookworm.DTO;
using Bookworm.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public interface IOrderHistoryService
    {
        Task<List<OrderItemHistoryDTO>> GetOrderHistoryByUserIdAsync(int userId);
    }
}