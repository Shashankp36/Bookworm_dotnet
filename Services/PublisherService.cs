using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace of Publisher model
using Bookworm.Data;  // Replace with actual namespace of DbContext
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public class PublisherService : IPublisherService
    {
        private readonly BookwormDbContext _context;

        public PublisherService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<Publisher> SavePublisherAsync(Publisher publisher)
        {
            _context.Publishers.Add(publisher);
            await _context.SaveChangesAsync();
            return publisher;
        }

        public async Task<Publisher?> GetPublisherByIdAsync(int id)
        {
            return await _context.Publishers.FindAsync(id);
        }

        public async Task<IEnumerable<Publisher>> GetAllPublishersAsync()
        {
            return await _context.Publishers.ToListAsync();
        }

        public async Task DeletePublisherAsync(int id)
        {
            var publisher = await _context.Publishers.FindAsync(id);
            if (publisher != null)
            {
                _context.Publishers.Remove(publisher);
                await _context.SaveChangesAsync();
            }
        }
    }
}
