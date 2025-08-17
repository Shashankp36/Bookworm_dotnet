using Bookworm.Model;

namespace Bookworm.Dto
{
    public class AddCartItemRequest
    {
        public int ProductId { get; set; }
        public ItemType ItemType { get; set; }
        public int? Days { get; set; } // Optional rental duration
    }
}
