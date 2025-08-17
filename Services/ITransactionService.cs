using Bookworm.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bookworm.Services
{
    public interface ITransactionService
    {
        Task<Transaction> SaveTransactionAsync(Transaction transaction);
        Task<Transaction?> GetTransactionByIdAsync(int id);
        Task<List<Transaction>> GetAllTransactionsAsync();
        Task DeleteTransactionAsync(int id);

        Task<List<Transaction>> GetTransactionsByUserIdAsync(int userId);
        Task<List<Transaction>> GetTransactionsByOrderIdAsync(int orderId);
        Task<List<Transaction>> GetTransactionsByStatusAsync(PaymentStatusEnum status);
        Task<List<Transaction>> GetTransactionsByDateRangeAsync(DateTime from, DateTime to);
        Task UpdateTransactionOrderAsync(Transaction txn);
        Task<Transaction> CreateTransactionAsync(int userId, Order order, decimal amount, string paymentMode, bool success);
    }
}
