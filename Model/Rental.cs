using Bookworm.Model;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookworm.Model
{
    [Table("Rentals")]
    public class Rental
    {
        [Key]
        [Column("Rental_ID")]
        public int RentalId { get; set; }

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
        [Column("Rental_Start", TypeName = "date")]
        public DateTime RentalStart { get; set; }

        [Required]
        [Column("Rental_End", TypeName = "date")]
        public DateTime RentalEnd { get; set; }

        [Required]
        [Column("Price_Paid", TypeName = "decimal(38,2)")]
        public decimal PricePaid { get; set; }

        [Required]
        [Column("Author_Royalty", TypeName = "decimal(38,2)")]
        public decimal AuthorRoyalty { get; set; }

        [Required]
        [Column("Publisher_Royalty", TypeName = "decimal(38,2)")]
        public decimal PublisherRoyalty { get; set; }

        [ForeignKey("Order")]
        [Column("Order_ID")]
        public int? OrderId { get; set; }
        public virtual Order Order { get; set; }
    }
}
