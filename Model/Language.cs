using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Bookworm.Model
{
    [Table("Languages")]
    public class Language
    {
        [Key]
        [Column("language_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LanguageId { get; set; }

        [Column("language_name")]
        [Required]
        [StringLength(255)]
        public string LanguageName { get; set; }


        [JsonIgnore]
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
