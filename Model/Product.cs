using Bookworm.Model;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace Bookworm.Model
{
    [Table("Products")]
    public class Product
    {
        [Key]
        [Column("product_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        [Column("title")]
        [StringLength(255)]
        [Required]
        public string Title { get; set; }

        [Column("description", TypeName = "text")]
        public string Description { get; set; }

        [Column("isbn")]
        [StringLength(255)]
        public string Isbn { get; set; }

        [Column("rent_per_day", TypeName = "decimal(38,2)")]
        public decimal RentPerDay { get; set; }

        [Column("price", TypeName = "decimal(38,2)")]
        [Required]
        public decimal Price { get; set; }

        [Column("royalty_author", TypeName = "decimal(38,2)")]
        [Required]
        public decimal RoyaltyAuthor { get; set; }

        [Column("royalty_publisher", TypeName = "decimal(38,2)")]
        [Required]
        public decimal RoyaltyPublisher { get; set; }

        [Column("product_url")]
        [StringLength(255)]
        public string ProductUrl { get; set; }

        [Column("cover_url")]
        [StringLength(255)]
        public string CoverUrl { get; set; }

        [Column("available")]
        public bool? Available { get; set; } = true;

        [Column("is_active")]
        public bool? IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [ForeignKey("AuthorId")]
        public Author? Author { get; set; }
        [Column("author_id")]
        public int AuthorId { get; set; }

        [ForeignKey("PublisherId")]
        public Publisher? Publisher { get; set; }
        [Column("publisher_id")]
        public int PublisherId { get; set; }

        [ForeignKey("LanguageId")]
        public Language? Language { get; set; }
        [Column("language_id")]
        public int LanguageId { get; set; }

        [ForeignKey("DiscountId")]
        public Discount? Discount { get; set; }
        [Column("discount_id")]
        public int? DiscountId { get; set; }

        [ForeignKey("FormatId")]
        public Format? Format { get; set; }
        [Column("format_id")]
        public int FormatId { get; set; }

        [ForeignKey("GenreId")]
        public Genre? Genre { get; set; }
        [Column("genre_id")]
        public int GenreId { get; set; }

        [NotMapped]
        public decimal DiscountedPrice
        {
            get
            {
                if (Discount == null)
                    return Price;

                return Discount.DiscountType switch
                {
                    DiscountType.FLAT => Math.Max(Price - Discount.Value, 0),
                    DiscountType.PERCENTAGE => Math.Max(Price - (Price * (Discount.Value / 100)), 0),
                    _ => Price
                };
            }
        }
    }
}
