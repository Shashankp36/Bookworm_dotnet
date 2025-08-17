using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace of Publisher model

namespace Bookworm.Services
{
    public interface IPublisherService
    {
        Task<Publisher> SavePublisherAsync(Publisher publisher);
        Task<Publisher?> GetPublisherByIdAsync(int id);
        Task<IEnumerable<Publisher>> GetAllPublishersAsync();
        Task DeletePublisherAsync(int id);
    }
}
