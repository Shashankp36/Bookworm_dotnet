using Bookworm.Model;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookworm.Model
{
    [Table("Shelfs")]
    public class Shelf
    {
        [Key]
        [Column("shelf_id")]
        public int ShelfId { get; set; }

        // One-to-One relationship with User
        [Required]
        [ForeignKey("User")]
        [Column("user_id")]
        public int UserId { get; set; }
        public User User { get; set; }

        // One-to-Many relationship with ShelfItem


        public ICollection<ShelfItem> ShelfItems { get; set; } = new List<ShelfItem>();
    }
}
