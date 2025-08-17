using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Bookworm.Model
{
    [Table("Formats")]
    public class Format
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("format_id")]
        public int FormatId { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("format_name")]
        public string FormatName { get; set; }

        public Format()
        {
        }

        public Format(string formatName)
        {
            FormatName = formatName;
        }

        [JsonIgnore]
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
