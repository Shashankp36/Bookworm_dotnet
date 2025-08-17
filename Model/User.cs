using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Bookworm.Model
{
    [Table("Users")]
    public class User
    {
        [Key]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required]
        [Column("user_name", TypeName = "varchar(80)")]
        public string UserName { get; set; }

        [Required]
        [Column("user_email", TypeName = "varchar(80)")]
        public string UserEmail { get; set; }

        [Required]
        [Column("user_phone", TypeName = "varchar(20)")]
        public string UserPhone { get; set; }

        [Column("user_address", TypeName = "text")]
        public string UserAddress { get; set; }

        [Required]
        [Column("user_password", TypeName = "varchar(255)")]
        public string UserPassword { get; set; }

        [Required]
        [Column("is_admin")]
        public bool IsAdmin { get; set; } = false;

        [Required]
        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Required]
        [Column("join_date")]
        public DateTime JoinDate { get; set; } = DateTime.UtcNow;

        // Enum stored as string in DB
        [Required]
        [Column("role", TypeName = "varchar(10)")]
        public Role Role { get; set; } = Role.USER;

        // Navigation property for Shelf (One-to-One)

      
        public Shelf? Shelf { get; set; }

        // Navigation property for Cart (One-to-One)
       
        public Cart? Cart { get; set; }
    }

    public enum Role
    {
        USER,
        ADMIN
    }
}
