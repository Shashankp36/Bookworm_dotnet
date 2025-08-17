
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookworm.Model
{
    [Table("ShelfItems")]
    public class ShelfItem
    {
        [Key]
        [Column("shelf_item_id")]
        public int ShelfItemId { get; set; }

        // Access Type (enum in DB as string)
        [Required]
        [Column("access_type", TypeName = "varchar(10)")]
        public AccessType AccessType { get; set; }

        // Foreign Keys
        [Required]
        [Column("format_id")]
        public int FormatId { get; set; }
        public Format Format { get; set; }

        [Column("purchase_id")]
        public int? PurchaseId { get; set; }
        public Purchase Purchase { get; set; }

        [Column("rental_id")]
        public int? RentalId { get; set; }
        public Rental Rental { get; set; }

        [Required]
        [Column("shelf_id")]
        public int ShelfId { get; set; }
        public Shelf Shelf { get; set; }
    }

    public enum AccessType
    {
        PURCHASE,
        RENTAL
    }
}
