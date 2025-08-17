using Bookworm.Model;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookworm.Model
{
    [Table("Purchases")]
    public class Purchase
    {
        [Key]
        [Column("Purchase_ID")]
        public int PurchaseId { get; set; }

        [Required]
        [ForeignKey("User")]
        [Column("User_ID")]
        public int UserId { get; set; }
        public virtual User User { get; set; }

        [Required]
        [ForeignKey("Product")]
        [Column("Product_ID")]
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        [Required]
        [Column("Purchase_Date")]
        public DateTime PurchaseDate { get; set; }

        [Required]
        [Column("Price_Paid", TypeName = "decimal(38,2)")]
        public decimal PricePaid { get; set; }

        [Required]
        [Column("Author_Royalty", TypeName = "decimal(38,2)")]
        public decimal AuthorRoyalty { get; set; }

        [Required]
        [Column("Publisher_Royalty", TypeName = "decimal(38,2)")]
        public decimal PublisherRoyalty { get; set; }

        [Required]
        [ForeignKey("Order")]
        [Column("Order_ID")]
        public int OrderId { get; set; }
        public virtual Order Order { get; set; }
    }
}
