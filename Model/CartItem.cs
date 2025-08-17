using Bookworm.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookworm.Model
{
    [Table("CartItems")]
    public class CartItem
    {
        [Key]
        [Column("cart_item_id")]
        public int CartItemId { get; set; }

        // Optional rental duration
        [Column("days")]
        public int? Days { get; set; }

        // Foreign Keys & Navigation Properties
        [Required]
        [Column("cart_id")]
        public int CartId { get; set; }
        public Cart Cart { get; set; }

        [Required]
        [Column("product_id")]
        public int ProductId { get; set; }
        public Product Product { get; set; }

        [Column("applied_discount_id")]
        public int? AppliedDiscountId { get; set; }
        public Discount AppliedDiscount { get; set; }

        // Enum mapping
        [Required]
        [Column("item_type", TypeName = "varchar(10)")]
        public ItemType ItemType { get; set; }
    }

    public enum ItemType
    {
        PURCHASE,
        RENTAL
    }
}
