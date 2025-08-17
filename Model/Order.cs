using Bookworm.Model;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookworm.Model
{
    [Table("Orders")] // Avoid using "Order" as it's a reserved keyword
    public class Order
    {
        [Key]
        [Column("Order_ID")]
        public int OrderId { get; set; }

        [Required]
        [ForeignKey("User")]
        [Column("User_ID")]
        public int UserId { get; set; }
        public virtual User User { get; set; }

        [Required]
        [Column("Order_Date")]
        public DateTime OrderDate { get; set; }

        [Required]
        [Column("Total_Amount", TypeName = "decimal(38,2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [Column("Order_Status")]
        public OrderStatus OrderStatus { get; set; } = OrderStatus.PENDING;


        // Add this navigation property:
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }

    public enum OrderStatus
    {
        PENDING,
        COMPLETED,
        CANCELLED
    }

}
