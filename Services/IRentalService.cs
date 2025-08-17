using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model;

namespace Bookworm.Services
{
    public interface IRentalService
    {
        Task<Rental> SaveRentalAsync(Rental rental);
        Task<Rental> GetRentalByIdAsync(int id);
        Task<IEnumerable<Rental>> GetAllRentalsAsync();
        Task DeleteRentalAsync(int id);

        Task<IEnumerable<Rental>> GetRentalsByUserAsync(User user);
        Task<IEnumerable<Rental>> GetRentalsByProductAsync(Product product);
        Task<IEnumerable<Rental>> GetActiveRentalsAsync();

        Task CheckExpiryAsync(User user);

        Task<Rental> SaveAsync(Order order, CartItem item);
    }
}
