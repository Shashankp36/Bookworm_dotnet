using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Bookworm.Model
{
    [Table("Authors")]
    public class Author
    {
        [Key]
        [Column("author_id")]
        public int AuthorId { get; set; }

        [Required]
        [Column("author_name")]
        [StringLength(255)]
        public string AuthorName { get; set; }

        [Column("bio")]
        [StringLength(255)]
        public string? Bio { get; set; }

        [Column("contact_email")]
        [StringLength(255)]
        public string? ContactEmail { get; set; }


        [JsonIgnore]
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
