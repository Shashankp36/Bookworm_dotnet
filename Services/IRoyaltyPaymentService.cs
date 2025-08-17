using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;
using Bookworm.Model; //Replace with actual namespace


namespace Bookworm.Services
{
    public interface IRoyaltyPaymentService
    {
        Task<RoyaltyPayment> SaveRoyaltyPaymentAsync(RoyaltyPayment royaltyPayment);
        Task<RoyaltyPayment?> GetRoyaltyPaymentByIdAsync(int id);
        Task<List<RoyaltyPayment>> GetAllRoyaltyPaymentsAsync();
        Task DeleteRoyaltyPaymentAsync(int id);

        Task<List<RoyaltyPayment>> GetByPayeeAsync(PayeeType payeeType, int payeeId);
        Task<List<RoyaltyPayment>> GetByProductIdAsync(int productId);
        Task<List<RoyaltyPayment>> GetByOrderIdAsync(int orderId);
        Task<decimal> GetTotalRoyaltyAmountAsync(PayeeType payeeType, int payeeId);
        Task<List<RoyaltyPayment>> GetByRoyaltyTypeAsync(RoyaltyType royaltyType);
        Task SaveRoyaltyAsync(Purchase purchase, CartItem item, Order order);
        Task SaveRoyaltyAsync(Rental rental, CartItem item, Order order);
    }
}
