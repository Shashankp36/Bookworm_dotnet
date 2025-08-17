using Bookworm.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bookworm.Data;     // DbContext
using Bookworm.Model;   // Entities



namespace Bookworm.Services
{
    public class RoyaltyPaymentService : IRoyaltyPaymentService
    {
        private readonly BookwormDbContext _context;

        public RoyaltyPaymentService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<RoyaltyPayment> SaveRoyaltyPaymentAsync(RoyaltyPayment royaltyPayment)
        {
            if (royaltyPayment.PaymentDate == default)
            {
                royaltyPayment.PaymentDate = DateTime.UtcNow;
            }

            _context.RoyaltyPayments.Add(royaltyPayment);
            await _context.SaveChangesAsync();
            return royaltyPayment;
        }

        public async Task<RoyaltyPayment?> GetRoyaltyPaymentByIdAsync(int id)
        {
            return await _context.RoyaltyPayments.FindAsync(id);
        }

        public async Task<List<RoyaltyPayment>> GetAllRoyaltyPaymentsAsync()
        {
            return await _context.RoyaltyPayments.ToListAsync();
        }

        public async Task DeleteRoyaltyPaymentAsync(int id)
        {
            var entity = await _context.RoyaltyPayments.FindAsync(id);
            if (entity != null)
            {
                _context.RoyaltyPayments.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<RoyaltyPayment>> GetByPayeeAsync(PayeeType payeeType, int payeeId)
        {
            return await _context.RoyaltyPayments
                .Where(r => r.PayeeType == payeeType && r.PayeeId == payeeId)
                .ToListAsync();
        }

        public async Task<List<RoyaltyPayment>> GetByProductIdAsync(int productId)
        {
            return await _context.RoyaltyPayments
                .Where(r => r.Product.ProductId == productId)
                .ToListAsync();
        }

        public async Task<List<RoyaltyPayment>> GetByOrderIdAsync(int orderId)
        {
            return await _context.RoyaltyPayments
                .Where(r => r.Order.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalRoyaltyAmountAsync(PayeeType payeeType, int payeeId)
        {
            return await _context.RoyaltyPayments
                .Where(r => r.PayeeType == payeeType && r.PayeeId == payeeId)
                .SumAsync(r => (decimal?)r.Amount) ?? 0m;
        }

        public async Task<List<RoyaltyPayment>> GetByRoyaltyTypeAsync(RoyaltyType royaltyType)
        {
            return await _context.RoyaltyPayments
                .Where(r => r.RoyaltyType == royaltyType)
                .ToListAsync();
        }

        public async Task SaveRoyaltyAsync(Purchase purchase, CartItem item, Order order)
        {
            var payment1 = new RoyaltyPayment
            {
                Amount = purchase.AuthorRoyalty,
                PayeeId = purchase.Product.Author.AuthorId,
                PaymentDate = purchase.PurchaseDate,
                Order = order,
                Product = purchase.Product,
                PayeeType = PayeeType.AUTHOR,
                RoyaltyType = RoyaltyType.PURCHASE
            };

            var payment2 = new RoyaltyPayment
            {
                Amount = purchase.PublisherRoyalty,
                PayeeId = purchase.Product.Publisher.PublisherId,
                PaymentDate = purchase.PurchaseDate,
                Order = order,
                Product = purchase.Product,
                PayeeType = PayeeType.PUBLISHER,
                RoyaltyType = RoyaltyType.PURCHASE
            };

            _context.RoyaltyPayments.AddRange(payment1, payment2);
            await _context.SaveChangesAsync();
        }

        public async Task SaveRoyaltyAsync(Rental rental, CartItem item, Order order)
        {
            var payment1 = new RoyaltyPayment
            {
                Amount = rental.AuthorRoyalty,
                PayeeId = rental.Product.Author.AuthorId,
                PaymentDate = order.OrderDate,
                Order = order,
                Product = rental.Product,
                PayeeType = PayeeType.AUTHOR,
                RoyaltyType = RoyaltyType.RENTAL
            };

            var payment2 = new RoyaltyPayment
            {
                Amount = rental.PublisherRoyalty,
                PayeeId = rental.Product.Publisher.PublisherId,
                PaymentDate = order.OrderDate,
                Order = order,
                Product = rental.Product,
                PayeeType = PayeeType.PUBLISHER,
                RoyaltyType = RoyaltyType.RENTAL
            };

            _context.RoyaltyPayments.AddRange(payment1, payment2);
            await _context.SaveChangesAsync();
        }
    }
}
