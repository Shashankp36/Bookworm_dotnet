using Bookworm.Data;
using Bookworm.Model;
using Bookworm.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bookworm.Services
{
    public class RentalService : IRentalService
    {
        private readonly BookwormDbContext _context;
        private readonly IShelfService _shelfService;
        private readonly IShelfItemService _shelfItemService;

        public RentalService(
            BookwormDbContext context,
            IShelfService shelfService,
            IShelfItemService shelfItemService)
        {
            _context = context;
            _shelfService = shelfService;
            _shelfItemService = shelfItemService;
        }

        public async Task<Rental> SaveRentalAsync(Rental rental)
        {
            _context.Rentals.Update(rental);
            await _context.SaveChangesAsync();
            return rental;
        }

        public async Task<IEnumerable<Rental>> GetAllRentalsAsync()
        {
            return await _context.Rentals
                .Include(r => r.User)
                .Include(r => r.Product)
                .ToListAsync();
        }

        public async Task<Rental> GetRentalByIdAsync(int id)
        {
            var rental = await _context.Rentals
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.RentalId == id);

            if (rental == null)
                throw new KeyNotFoundException($"Rental with ID {id} not found.");

            return rental;
        }


        public async Task<IEnumerable<Rental>> GetRentalsByUserAsync(User user)
        {
            return await _context.Rentals
                .Where(r => r.UserId == user.UserId)
                .Include(r => r.Product)
                .ToListAsync();
        }

        public async Task<IEnumerable<Rental>> GetRentalsByProductAsync(Product product)
        {
            return await _context.Rentals
                .Where(r => r.ProductId == product.ProductId)
                .Include(r => r.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<Rental>> GetActiveRentalsAsync()
        {
            var today = DateTime.UtcNow.Date;
            return await _context.Rentals
                .Where(r => r.RentalEnd > today)
                .ToListAsync();
        }

        public async Task DeleteRentalAsync(int id)
        {
            var rental = await _context.Rentals.FindAsync(id);
            if (rental != null)
            {
                _context.Rentals.Remove(rental);
                await _context.SaveChangesAsync();
            }
            else
            {
                // Log: rental not found
                Console.WriteLine("qazxswedcrfvtgbyhnujmikol");
            }
        }



        public async Task CheckExpiryAsync(User user)
        {
            Console.WriteLine("s");
            var rentals = await GetRentalsByUserAsync(user);

            var today = DateTime.Now.Date; // instead of UtcNow if DB stores local times


            foreach (var rental in rentals)
            {
                if (rental.RentalEnd != null && today > rental.RentalEnd)
                {
                    await _shelfItemService.DeleteShelfItemByRentalIdAsync(rental.RentalId);
                    await DeleteRentalAsync(rental.RentalId);

                }
            }
        }


        public async Task<Rental> SaveAsync(Order order, CartItem item)
        {
            var product = await _context.Products
            .Include(p => p.Author)
            .Include(p => p.Publisher)
            .FirstOrDefaultAsync(p => p.ProductId == item.Product.ProductId);
            var startDate = DateTime.UtcNow.Date;
            var endDate = startDate.AddDays((double)item.Days);

            var rentalPrice = product.RentPerDay * item.Days;

            var authorRoyalty = rentalPrice * (product.RoyaltyAuthor / 100m);
            var publisherRoyalty = rentalPrice * (product.RoyaltyPublisher / 100m);

            var rental = new Rental
            {
                Order = order,
                User = order.User,
                Product = product,
                RentalStart = startDate,
                RentalEnd = endDate,
                PricePaid = (decimal)rentalPrice,
                AuthorRoyalty = (decimal)authorRoyalty,
                PublisherRoyalty = (decimal)publisherRoyalty
            };

            _context.Rentals.Add(rental);
            await _context.SaveChangesAsync();

            var shelf = await _shelfService.GetShelfByUserIdAsync(order.User.UserId);
            var shelfItem = new ShelfItem
            {
                Rental = rental,
                Format = product.Format,
                Shelf = shelf,
                AccessType = AccessType.RENTAL
            };

            await _shelfItemService.SaveShelfItemAsync(shelfItem);

            return rental;
        }
    }
}
