using Bookworm.Data;
using Bookworm.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bookworm.Services
{
    public class RoyaltyService : IRoyaltyService
    {
        private readonly BookwormDbContext _context;

        public RoyaltyService(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ViewTotalRoyaltiesByPayee>> GetTotalRoyaltiesAsync()
        {
            return await _context.ViewTotalRoyaltiesByPayee.ToListAsync();
        }

        public async Task<IEnumerable<ViewDetailedRoyaltyPayments>> GetDetailedRoyaltiesAsync()
        {
            return await _context.ViewDetailedRoyaltyPayments.ToListAsync();
        }
    }
}
