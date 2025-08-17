using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Bookworm.Model
{
    [Table("Genres")]
    public class Genre
    {
        [Key]
        [Column("genre_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GenreId { get; set; }

        [Required]
        [Column("genre_name")]
        [MaxLength(255)]
        public string GenreName { get; set; }

        public Genre()
        {
        }

        public Genre(string genreName)
        {
            GenreName = genreName;
        }

        [JsonIgnore]
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
