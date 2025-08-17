using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookworm.Model
{
    [Table("RoyaltyPayments")]
    public class RoyaltyPayment
    {
        [Key]
        [Column("Royalty_ID")]
        public int RoyaltyId { get; set; }

        [Required]
        [Column("Order_ID")]
        public int OrderId { get; set; }
        public virtual Order Order { get; set; }

        [Required]
        [Column("Product_ID")]
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        [Required]
        [Column("Royalty_Type")]
        public RoyaltyType RoyaltyType { get; set; }

        [Required]
        [Column("Payee_Type")]
        public PayeeType PayeeType { get; set; }

        [Required]
        [Column("Payee_ID")]
        public int PayeeId { get; set; } // Can point to Author or Publisher

        [Required]
        [Column("Amount", TypeName = "decimal(38,2)")]
        public decimal Amount { get; set; }

        [Required]
        [Column("Payment_Date", TypeName = "datetime2(6)")]
        public DateTime PaymentDate { get; set; }
    }

    public enum RoyaltyType
    {
        PURCHASE,
        RENTAL
    }

    public enum PayeeType
    {
        AUTHOR,
        PUBLISHER
    }
}
