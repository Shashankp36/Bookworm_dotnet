using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Bookworm.Model
{
    [Table("Publishers")]
    public class Publisher
    {
        [Key]
        [Column("publisher_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PublisherId { get; set; }

        [Column("publisher_name")]
        [Required]
        [StringLength(255)]
        public string PublisherName { get; set; }

        [Column("address")]
        [StringLength(255)]
        public string Address { get; set; }

        [Column("contact_email")]
        [StringLength(255)]
        public string ContactEmail { get; set; }


        [JsonIgnore]
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
