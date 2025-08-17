using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookworm.Model
{
    [Table("Transactions")]
    public class Transaction
    {
        [Key]
        [Column("Transaction_ID")]
        public int TransactionId { get; set; }

        [Required]
        [ForeignKey("User")]
        [Column("User_ID")]
        public int UserId { get; set; }
        public virtual User User { get; set; }

        [Required]
        [ForeignKey("Order")]
        [Column("Order_ID")]
        public int OrderId { get; set; }
        public virtual Order Order { get; set; }

        [Required]
        [Column("Amount", TypeName = "decimal(38,2)")]
        public decimal Amount { get; set; }

        [Required]
        [Column("Payment_Mode")]
        [MaxLength(255)]
        public string PaymentMode { get; set; }

        [Required]
        [Column("Payment_Status")]
        public PaymentStatusEnum PaymentStatus { get; set; } = PaymentStatusEnum.SUCCESS;

        [Required]
        [Column("Payment_Date", TypeName = "datetime2(6)")]
        public DateTime PaymentDate { get; set; }
    }

    public enum PaymentStatusEnum
    {
        SUCCESS,
        FAILED
    }
}
