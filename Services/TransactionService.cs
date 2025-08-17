using Bookworm.Data;
using Bookworm.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bookworm.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly BookwormDbContext _context;

        public TransactionService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<Transaction> SaveTransactionAsync(Transaction transaction)
        {
            if (transaction.PaymentDate == null)
            {
                transaction.PaymentDate = DateTime.Now;
            }

            _context.Transactions.Update(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        public async Task<Transaction?> GetTransactionByIdAsync(int id)
        {
            return await _context.Transactions
                .Include(t => t.User)
                .Include(t => t.Order)
                .FirstOrDefaultAsync(t => t.TransactionId == id);
        }

        public async Task<List<Transaction>> GetAllTransactionsAsync()
        {
            return await _context.Transactions
                .Include(t => t.User)
                .Include(t => t.Order)
                .ToListAsync();
        }

        public async Task DeleteTransactionAsync(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction != null)
            {
                _context.Transactions.Remove(transaction);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Transaction>> GetTransactionsByUserIdAsync(int userId)
        {
            return await _context.Transactions
                .Where(t => t.User.UserId == userId)
                .Include(t => t.User)
                .Include(t => t.Order)
                .ToListAsync();
        }

        public async Task<List<Transaction>> GetTransactionsByOrderIdAsync(int orderId)
        {
            return await _context.Transactions
                .Where(t => t.Order.OrderId == orderId)
                .Include(t => t.User)
                .Include(t => t.Order)
                .ToListAsync();
        }

        public async Task<List<Transaction>> GetTransactionsByStatusAsync(PaymentStatusEnum status)
        {
            return await _context.Transactions
                .Where(t => t.PaymentStatus == status)
                .Include(t => t.User)
                .Include(t => t.Order)
                .ToListAsync();
        }

        public async Task<List<Transaction>> GetTransactionsByDateRangeAsync(DateTime from, DateTime to)
        {
            return await _context.Transactions
                .Where(t => t.PaymentDate >= from && t.PaymentDate <= to)
                .Include(t => t.User)
                .Include(t => t.Order)
                .ToListAsync();
        }

        public async Task<Transaction> CreateTransactionAsync(int userId, Order order, decimal amount, string paymentMode, bool success)
        {
            var user = await _context.Users.FindAsync(userId)
                ?? throw new Exception($"User not found with ID: {userId}");

            var txn = new Transaction
            {
                User = user,
                Order = success ? order : null,
                Amount = amount,
                PaymentMode = paymentMode,
                PaymentStatus = success ? PaymentStatusEnum.SUCCESS : PaymentStatusEnum.FAILED,
                PaymentDate = DateTime.Now
            };

            _context.Transactions.Add(txn);
            await _context.SaveChangesAsync();

            return txn;
        }

        public async Task UpdateTransactionOrderAsync(Transaction txn)
        {
            _context.Transactions.Update(txn);
            await _context.SaveChangesAsync();
        }
    }
}
