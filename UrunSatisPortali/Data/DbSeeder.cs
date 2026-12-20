using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models.Entities;

namespace UrunSatisPortali.Data
{
    // Uygulama ilk açıldığında:
    //  1) Bekleyen migration'ları veritabanına uygular (Update-Database'i unutsanız da çalışır)
    //  2) Rolleri ve deneme kullanıcılarını Identity üzerinden oluşturur
    //  3) Dashboard'un boş görünmemesi için örnek sipariş, yorum ve mesaj ekler
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();

            if (!context.Database.GetMigrations().Any())
            {
                throw new InvalidOperationException(
                    "Projede hiç migration yok! Package Manager Console'da önce 'Add-Migration InitialCreate' komutunu çalıştırın, sonra projeyi tekrar başlatın.");
            }

            await context.Database.MigrateAsync();

            // ---------- Roller ----------
            var roles = new Dictionary<string, string>
            {
                [RoleNames.Admin] = "Sistem yöneticisi - tüm yetkiler",
                [RoleNames.Personel] = "Mağaza personeli - ürün, sipariş, yorum ve mesaj yönetimi",
                [RoleNames.Uye] = "Site üyesi (müşteri)"
            };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role.Key))
                {
                    await roleManager.CreateAsync(new AppRole(role.Key) { Description = role.Value });
                }
            }

            // ---------- Kullanıcılar ----------
            var admin = await CreateUserAsync(userManager, "admin@urunsatis.com", "Admin123!", "Site Yöneticisi", "05550000000", "Merkez Ofis, Ankara", RoleNames.Admin);
            await CreateUserAsync(userManager, "personel@urunsatis.com", "Personel123", "Mağaza Personeli", "05551110000", "Depo, Ankara", RoleNames.Personel);
            var uye = await CreateUserAsync(userManager, "uye@urunsatis.com", "123456", "Deneme Üye", "05551112233", "Atatürk Cad. No:1 Çankaya / Ankara", RoleNames.Uye);
            var ayse = await CreateUserAsync(userManager, "ayse@mail.com", "123456", "Ayşe Yılmaz", "05321234567", "Bağdat Cad. No:25 Kadıköy / İstanbul", RoleNames.Uye);
            var mehmet = await CreateUserAsync(userManager, "mehmet@mail.com", "123456", "Mehmet Demir", "05427654321", "Kordon Boyu No:8 Konak / İzmir", RoleNames.Uye);

            // ---------- Örnek siparişler (son 7 gün) ----------
            if (!context.Orders.Any())
            {
                var products = context.Products.ToDictionary(p => p.Id);
                var samples = new[]
                {
                    (User: uye,    DaysAgo: 6, Status: OrderStatus.TeslimEdildi, Items: new[] { (1, 1), (8, 3) }),
                    (User: ayse,   DaysAgo: 5, Status: OrderStatus.TeslimEdildi, Items: new[] { (4, 2), (5, 1) }),
                    (User: mehmet, DaysAgo: 4, Status: OrderStatus.Kargoda,      Items: new[] { (11, 1) }),
                    (User: uye,    DaysAgo: 3, Status: OrderStatus.IptalEdildi,  Items: new[] { (6, 1) }),
                    (User: ayse,   DaysAgo: 2, Status: OrderStatus.Hazirlaniyor, Items: new[] { (2, 1), (9, 1) }),
                    (User: mehmet, DaysAgo: 1, Status: OrderStatus.Beklemede,    Items: new[] { (3, 1), (10, 2) }),
                    (User: uye,    DaysAgo: 0, Status: OrderStatus.Beklemede,    Items: new[] { (7, 1) })
                };

                int no = 1;
                foreach (var s in samples)
                {
                    var date = DateTime.Today.AddDays(-s.DaysAgo).AddHours(10 + no);
                    var order = new Order
                    {
                        OrderNumber = "SP" + date.ToString("yyMMdd") + no.ToString("D4"),
                        AppUserId = s.User.Id,
                        ReceiverName = s.User.FullName,
                        Phone = s.User.PhoneNumber ?? "",
                        ShippingAddress = s.User.Address ?? "",
                        Status = s.Status,
                        CreatedDate = date
                    };
                    foreach (var (productId, qty) in s.Items)
                    {
                        var p = products[productId];
                        order.OrderItems.Add(new OrderItem
                        {
                            ProductId = p.Id,
                            ProductName = p.Name,
                            Quantity = qty,
                            UnitPrice = p.Price,
                            CreatedDate = date
                        });
                    }
                    var subTotal = order.OrderItems.Sum(i => i.Quantity * i.UnitPrice);
                    order.TotalAmount = subTotal >= 1000 ? subTotal : subTotal + 49.90m;
                    context.Orders.Add(order);
                    no++;
                }
                await context.SaveChangesAsync();
            }

            // ---------- Örnek yorumlar ----------
            if (!context.Reviews.Any())
            {
                context.Reviews.AddRange(
                    new Review { ProductId = 1, AppUserId = uye.Id, Rating = 5, Comment = "Ses kalitesi harika, gürültü engelleme gerçekten çalışıyor.", IsApproved = true, CreatedDate = DateTime.Now.AddDays(-5) },
                    new Review { ProductId = 1, AppUserId = ayse.Id, Rating = 4, Comment = "Pil ömrü çok iyi, kutu biraz özensizdi.", IsApproved = true, CreatedDate = DateTime.Now.AddDays(-4) },
                    new Review { ProductId = 4, AppUserId = ayse.Id, Rating = 5, Comment = "Kumaşı çok yumuşak, beden tablosu doğru.", IsApproved = true, CreatedDate = DateTime.Now.AddDays(-3) },
                    new Review { ProductId = 11, AppUserId = mehmet.Id, Rating = 4, Comment = "Kurulumu kolay, yağmurda su almadı.", IsApproved = false, CreatedDate = DateTime.Now.AddDays(-1) }
                );
                await context.SaveChangesAsync();
            }

            // ---------- Örnek iletişim mesajı ----------
            if (!context.ContactMessages.Any())
            {
                context.ContactMessages.Add(new ContactMessage
                {
                    FullName = "Zeynep Kaya",
                    Email = "zeynep@mail.com",
                    Subject = "Kargo süresi hakkında",
                    Message = "Merhaba, İzmir'e siparişler kaç günde ulaşıyor? Teşekkürler.",
                    IsRead = false,
                    CreatedDate = DateTime.Now.AddHours(-3)
                });
                await context.SaveChangesAsync();
            }
        }

        private static async Task<AppUser> CreateUserAsync(UserManager<AppUser> userManager, string email, string password,
                                                           string fullName, string phone, string address, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new AppUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FullName = fullName,
                    PhoneNumber = phone,
                    Address = address,
                    IsActive = true,
                    CreatedDate = DateTime.Now.AddDays(-10)
                };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException("Seed kullanıcısı oluşturulamadı: " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }
            return user;
        }
    }
}
