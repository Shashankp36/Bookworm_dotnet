using Bookworm.Model;

using Microsoft.EntityFrameworkCore;

namespace Bookworm.Data
{
    public class BookwormDbContext : DbContext
    {
        public BookwormDbContext(DbContextOptions<BookwormDbContext> options) : base(options) { }

        // DbSets
        public DbSet<Author> Authors { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Language> Languages { get; set; }
        public DbSet<Format> Formats { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Cart> Carts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Shelf> Shelves { get; set; }

        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<ShelfItem> ShelfItems { get; set; }

        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        public DbSet<Rental> Rentals { get; set; }
        public DbSet<RoyaltyPayment> RoyaltyPayments { get; set; }

        public DbSet<ViewTotalRoyaltiesByPayee> ViewTotalRoyaltiesByPayee { get; set; }
        public DbSet<ViewDetailedRoyaltyPayments> ViewDetailedRoyaltyPayments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<ShelfItem>()
                .Property(si => si.AccessType)
                .HasConversion<string>();

            modelBuilder.Entity<CartItem>()
                .Property(ci => ci.ItemType)
                .HasConversion<string>();

            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.ProductType)
                .HasConversion<string>();

            modelBuilder.Entity<Discount>()
                .Property(d => d.DiscountType)
                .HasConversion<string>();

            modelBuilder.Entity<RoyaltyPayment>()
                .Property(rp => rp.RoyaltyType)
                .HasConversion<string>();

            modelBuilder.Entity<RoyaltyPayment>()
                .Property(rp => rp.PayeeType)
                .HasConversion<string>();

            modelBuilder.Entity<Order>()
                .Property(c=>c.OrderStatus)
                .HasConversion<string>();


            modelBuilder.Entity<Transaction>()
       .HasOne(t => t.User)
       .WithMany()
       .HasForeignKey(t => t.UserId)
       .OnDelete(DeleteBehavior.NoAction); // or NoAction

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Order)
                .WithMany()
                .HasForeignKey(t => t.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
             .Property(u => u.Role)
             .HasConversion<string>();

            // Relationships
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithOne(u => u.Cart)  
                .HasForeignKey<Cart>(c => c.UserId);


            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.AppliedDiscount)
                 .WithMany()
                    .HasForeignKey(ci => ci.AppliedDiscountId)
                .IsRequired(false);


            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany()
                .HasForeignKey(od => od.ProductId);

            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Product)
                .WithMany()
                .HasForeignKey(p => p.ProductId);

            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Order)
                .WithMany()
                .HasForeignKey(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Rental>()
                .HasOne(r => r.Product)
                .WithMany()
                .HasForeignKey(r => r.ProductId);

            modelBuilder.Entity<Rental>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId);

            modelBuilder.Entity<Rental>()
                 .HasOne(r => r.Order)
                  .WithMany()
                    .HasForeignKey(r => r.OrderId)
                    .IsRequired(false); ;

            modelBuilder.Entity<ShelfItem>()
                .HasOne(si => si.Shelf)
                .WithMany(s => s.ShelfItems)
                .HasForeignKey(si => si.ShelfId);

            modelBuilder.Entity<ShelfItem>()
                .HasOne(si => si.Format)
                .WithMany()
                .HasForeignKey(si => si.FormatId);

            modelBuilder.Entity<ShelfItem>()
                .HasOne(si => si.Purchase)
                .WithMany()
                .HasForeignKey(si => si.PurchaseId);

            modelBuilder.Entity<ShelfItem>()
                .HasOne(si => si.Rental)
                .WithMany()
                .HasForeignKey(si => si.RentalId);

            modelBuilder.Entity<Product>()
    .HasOne(p => p.Author)
    .WithMany(a => a.Products)
    .HasForeignKey(p => p.AuthorId);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Publisher)
                .WithMany(pub => pub.Products)
                .HasForeignKey(p => p.PublisherId);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Language)
                .WithMany(l => l.Products)
                .HasForeignKey(p => p.LanguageId);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Discount)
                .WithMany(d => d.Products)
                .HasForeignKey(p => p.DiscountId);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Format)
                .WithMany(f => f.Products)
                .HasForeignKey(p => p.FormatId);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Genre)
                .WithMany(g => g.Products)
                .HasForeignKey(p => p.GenreId);

            modelBuilder.Entity<ViewTotalRoyaltiesByPayee>()
       .HasNoKey()
       .ToView("view_total_royalties_by_payee");

            modelBuilder.Entity<ViewDetailedRoyaltyPayments>()
                .HasNoKey()
                .ToView("view_detailed_royalty_payments");

        }
    }
}
