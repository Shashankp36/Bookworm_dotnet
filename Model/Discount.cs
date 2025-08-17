using Bookworm.Model;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Bookworm.Model
{
    [Table("Discounts")]
    public class Discount
    {
        [Key]
        [Column("discount_id")]
        public int DiscountId { get; set; }

        [Required]
        [Column("discount_type")]
        public DiscountType DiscountType { get; set; }

        [Required]
        [Column("value", TypeName = "decimal(38,2)")]
        public decimal Value { get; set; }

        // Navigation property for CartItems

        [JsonIgnore]
        public ICollection<CartItem>? CartItems { get; set; }

        [JsonIgnore]
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }

    public enum DiscountType
    {
        FLAT,
        PERCENTAGE
    }
}
