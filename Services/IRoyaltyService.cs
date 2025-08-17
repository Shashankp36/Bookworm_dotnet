using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model;

namespace Bookworm.Services
{
    public interface IRoyaltyService
    {
        Task<IEnumerable<ViewTotalRoyaltiesByPayee>> GetTotalRoyaltiesAsync();
        Task<IEnumerable<ViewDetailedRoyaltyPayments>> GetDetailedRoyaltiesAsync();
    }
}
