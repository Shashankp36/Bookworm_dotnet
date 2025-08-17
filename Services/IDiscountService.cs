using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace for Discount model

namespace Bookworm.Services
{
    public interface IDiscountService
    {
        Task<Discount> SaveDiscountAsync(Discount discount);
        Task<Discount?> GetDiscountByIdAsync(int id);
        Task<List<Discount>> GetAllDiscountsAsync();
        Task DeleteDiscountAsync(int id);
    }
}
