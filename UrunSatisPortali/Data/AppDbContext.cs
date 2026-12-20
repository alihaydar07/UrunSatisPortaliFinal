using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models.Entities;

namespace UrunSatisPortali.Data
{
    // IdentityDbContext: AspNetUsers, AspNetRoles, AspNetUserRoles ... tablolarını otomatik oluşturur.
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Identity tablolarının yapılandırması için mutlaka önce base çağrılmalı
            base.OnModelCreating(modelBuilder);

            // ---- İlişkiler ----
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);   // Ürünü olan kategori silinemez

            modelBuilder.Entity<Order>()
                .HasOne(o => o.AppUser)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);   // Siparişi olan kullanıcı silinemez

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);   // Siparişi olan ürün silinemez

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.AppUser)
                .WithMany(u => u.CartItems)
                .HasForeignKey(ci => ci.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.AppUser)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Product)
                .WithMany()
                .HasForeignKey(f => f.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Favorite>()
                .HasIndex(f => new { f.AppUserId, f.ProductId })
                .IsUnique();

            modelBuilder.Entity<Review>()
                .HasOne(r => r.AppUser)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            // ---- Başlangıç verileri (Seed) ----
            // Kullanıcılar ve roller parolaların doğru hash'lenmesi için
            // Data/DbSeeder.cs içinde UserManager / RoleManager ile oluşturulur.
            var seedDate = new DateTime(2026, 11, 1, 10, 0, 0);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Elektronik", Description = "Telefon, bilgisayar ve aksesuarlar", Icon = "bi-laptop", IsActive = true, CreatedDate = seedDate },
                new Category { Id = 2, Name = "Giyim", Description = "Kadın, erkek ve çocuk giyim", Icon = "bi-bag", IsActive = true, CreatedDate = seedDate },
                new Category { Id = 3, Name = "Ev & Yaşam", Description = "Mutfak, dekorasyon ve ev gereçleri", Icon = "bi-house", IsActive = true, CreatedDate = seedDate },
                new Category { Id = 4, Name = "Kitap & Kırtasiye", Description = "Kitap, defter, kalem ve ofis malzemeleri", Icon = "bi-book", IsActive = true, CreatedDate = seedDate },
                new Category { Id = 5, Name = "Spor & Outdoor", Description = "Spor ekipmanları ve kamp malzemeleri", Icon = "bi-bicycle", IsActive = true, CreatedDate = seedDate }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, ImagePath = "/img/products/seed-1.svg", Name = "Kablosuz Bluetooth Kulaklık", Description = "Aktif gürültü engelleme, 30 saat pil ömrü ve hızlı şarj desteği.", Price = 1299.90m, Stock = 25, CategoryId = 1, IsActive = true, IsFeatured = true, CreatedDate = seedDate },
                new Product { Id = 2, ImagePath = "/img/products/seed-2.svg", Name = "Akıllı Saat", Description = "Nabız ve uyku takibi, su geçirmez kasa, 7 gün pil ömrü.", Price = 2499.00m, Stock = 12, CategoryId = 1, IsActive = true, IsFeatured = true, CreatedDate = seedDate },
                new Product { Id = 3, ImagePath = "/img/products/seed-3.svg", Name = "Mekanik Klavye", Description = "RGB aydınlatmalı, kırmızı switch, Türkçe Q klavye.", Price = 1749.50m, Stock = 8, CategoryId = 1, IsActive = true, IsFeatured = false, CreatedDate = seedDate },
                new Product { Id = 4, ImagePath = "/img/products/seed-4.svg", Name = "Pamuklu Basic Tişört", Description = "%100 pamuk, regular fit, farklı renk seçenekleri.", Price = 249.90m, Stock = 100, CategoryId = 2, IsActive = true, IsFeatured = true, CreatedDate = seedDate },
                new Product { Id = 5, ImagePath = "/img/products/seed-5.svg", Name = "Kapüşonlu Sweatshirt", Description = "İçi şardonlu, kışlık, unisex kesim.", Price = 599.90m, Stock = 40, CategoryId = 2, IsActive = true, IsFeatured = false, CreatedDate = seedDate },
                new Product { Id = 6, ImagePath = "/img/products/seed-6.svg", Name = "Seramik Kupa Seti (4'lü)", Description = "Bulaşık makinesi ve mikrodalgada kullanılabilir.", Price = 349.00m, Stock = 30, CategoryId = 3, IsActive = true, IsFeatured = true, CreatedDate = seedDate },
                new Product { Id = 7, ImagePath = "/img/products/seed-7.svg", Name = "Filtre Kahve Makinesi", Description = "1.2 litre kapasite, zaman ayarlı, sıcak tutma özelliği.", Price = 1899.00m, Stock = 4, CategoryId = 3, IsActive = true, IsFeatured = false, CreatedDate = seedDate },
                new Product { Id = 8, ImagePath = "/img/products/seed-8.svg", Name = "Spiralli Defter A4", Description = "120 yaprak, kareli, sert kapak.", Price = 89.90m, Stock = 200, CategoryId = 4, IsActive = true, IsFeatured = false, CreatedDate = seedDate },
                new Product { Id = 9, ImagePath = "/img/products/seed-9.svg", Name = "Yazılım Mühendisliği Kitabı", Description = "Temel yazılım geliştirme süreçleri ve tasarım desenleri.", Price = 320.00m, Stock = 15, CategoryId = 4, IsActive = true, IsFeatured = true, CreatedDate = seedDate },
                new Product { Id = 10, ImagePath = "/img/products/seed-10.svg", Name = "Yoga Matı", Description = "6 mm kalınlık, kaymaz yüzey, taşıma askılı.", Price = 399.90m, Stock = 3, CategoryId = 5, IsActive = true, IsFeatured = false, CreatedDate = seedDate },
                new Product { Id = 11, ImagePath = "/img/products/seed-11.svg", Name = "Kamp Çadırı (3 Kişilik)", Description = "Su geçirmez, kolay kurulum, taşıma çantalı.", Price = 2799.00m, Stock = 6, CategoryId = 5, IsActive = true, IsFeatured = true, CreatedDate = seedDate },
                new Product { Id = 12, ImagePath = "/img/products/seed-12.svg", Name = "Dambıl Seti 2x5 kg", Description = "Kaymaz kauçuk kaplamalı dambıl seti.", Price = 699.00m, Stock = 0, CategoryId = 5, IsActive = false, IsFeatured = false, CreatedDate = seedDate }
            );
        }
    }
}
