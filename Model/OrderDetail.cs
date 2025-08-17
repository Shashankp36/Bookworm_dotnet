using Bookworm.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookworm.Model
{
    [Table("OrderDetails")]
    public class OrderDetail
    {
        [Key]
        [Column("Order_Detail_ID")]
        public int OrderDetailId { get; set; }

        [Required]
        [ForeignKey("Order")]
        [Column("Order_ID")]
        public int OrderId { get; set; }
        public virtual Order Order { get; set; }

        [Required]
        [ForeignKey("Product")]
        [Column("Product_ID")]
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        [Required]
        [Column("Product_Type")]
        public ProductType ProductType { get; set; }
    }

    public enum ProductType
    {
        AUDIOBOOK,
        EBOOK
    }


}
