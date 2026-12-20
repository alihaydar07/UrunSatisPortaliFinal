# TrendSepet – Ürün Satış Portalı

İnternet Programcılığı I dersi proje ödevi — Konu 6: **Ürün Satış Portalı**

ASP.NET Core MVC (.NET 10), Entity Framework Core (Code-First), SQL Server, Repository deseni,
**ASP.NET Identity** (cookie bazlı oturum + rol yönetimi), **SignalR**, jQuery **AJAX** ve **Bootstrap 5.3** ile hazırlanmıştır.

---

## Kurulum

1. `UrunSatisPortali.slnx` dosyasını **Visual Studio 2026** ile açın (NuGet paketleri otomatik iner).
2. **Tools > NuGet Package Manager > Package Manager Console** açın, üstteki *Default project* kutusunda `UrunSatisPortali` seçili olsun:
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
3. `F5` ile çalıştırın.

> Uygulama açılırken bekleyen migration'ları kendisi uygular, rolleri, deneme kullanıcılarını ve örnek
> sipariş/yorum/mesaj verilerini oluşturur (`Data/DbSeeder.cs`).

### Bağlantı cümlesi
`appsettings.json` → varsayılan **LocalDB**:
```
Server=(localdb)\MSSQLLocalDB;Database=TrendSepetFinalDb;...
```
SQL Server Express kullanıyorsanız `Server=.\SQLEXPRESS;` yapın.

### Deneme hesapları

| Rol | E-posta | Parola | Yetki |
|---|---|---|---|
| Admin | admin@urunsatis.com | Admin123! | Tüm panel + kullanıcı ve rol yönetimi |
| Personel | personel@urunsatis.com | Personel123 | Ürün, kategori, sipariş, yorum, mesaj yönetimi |
| Üye | uye@urunsatis.com | 123456 | Alışveriş, sipariş, favori, yorum |
| Üye | ayse@mail.com / mehmet@mail.com | 123456 | — |

Yönetim paneli: **/Admin**

---

## İş paketleri ve projedeki karşılıkları

| İş paketi | Nerede? |
|---|---|
| Veritabanının tasarımı | `Models/Entities` — Category, Product, Order, OrderItem, CartItem, Favorite, Review, ContactMessage + Identity tabloları (AppUser, AppRole). İlişkiler: `Data/AppDbContext.cs` |
| Model ve ViewModeller | `Models/Entities`, `Models/ViewModels` |
| Veritabanı bağlantısı ve Migration | `appsettings.json`, `Program.cs` (AddDbContext), `Add-Migration` / `Update-Database`, `HasData` + `DbSeeder` |
| Repository yapısı | `Repositories/GenericRepository.cs` + Category, Product, Order, Cart, Favorite, Review, ContactMessage repository'leri |
| Yönetici paneli tasarımı | `Areas/Admin` — ayrı layout, sidebar, dashboard (Chart.js grafikleri) |
| Cookie bazlı oturum ve yetkilendirme | Identity'nin uygulama çerezi: `ConfigureApplicationCookie` (Program.cs), `SignInManager` (AccountController), `[Authorize(Roles = ...)]` |
| Yönetici sayfaları | Dashboard, Kategoriler, Ürünler (görsel yükleme), Siparişler, Yorumlar, Mesajlar, Kullanıcılar, Roller |
| AJAX | Admin: aktif/pasif anahtarları, silme, sipariş durumu, yorum onayı, kilit açma, dashboard verileri. Site: sepete ekle, sepet güncelle/sil, favori ekle/çıkar, yorum gönderme |
| Kullanıcı arayüzü tasarımı | `Views/Shared/_Layout.cshtml`, `wwwroot/css/site.css` |
| Kullanıcı sayfaları | Ana sayfa, ürün listeleme (kategori, arama, fiyat filtresi, sıralama, sayfalama), ürün detay + yorumlar, sepet, sipariş verme, siparişlerim (iptal), favorilerim, profil, parola değiştir, iletişim, hakkımızda |
| **SignalR** (yönetici paneli) | `Hubs/NotificationHub.cs`, `Services/NotificationService.cs`, `wwwroot/js/admin.js` |
| **ASP.NET Identity** | `AppUser : IdentityUser<int>`, `AppRole : IdentityRole<int>`, `AppDbContext : IdentityDbContext`, `AddIdentity` (Program.cs), Türkçe hata mesajları, hesap kilitleme |
| **Rol (yetki) yönetimi** | `Areas/Admin/Controllers/RoleController.cs` (rol ekle/düzenle/sil), `UserController.cs` (kullanıcıya rol atama), Admin / Personel / Uye yetki ayrımı |
| GitHub | Aşağıda |
| YouTube videosu | `VIDEO_METNI.md` dosyasındaki akışı takip edin |

### SignalR ile neler canlı?

- Yeni **sipariş**, yeni **üye**, yeni **yorum**, yeni **iletişim mesajı** ve **kritik stok** olduğunda panelde zil bildirimi + toast
- Dashboard sayaçları, sol menü rozetleri, **satış grafiği**, **sipariş durumu grafiği** ve **son siparişler** tablosu sayfa yenilenmeden güncellenir
- Sitede o an bulunan **çevrimiçi ziyaretçi / üye sayısı**
- Yönetici sipariş durumunu değiştirince **müşteriye** anlık bildirim gider; yorum onaylanınca yorumu yapan kişi haberdar olur

---

## Klasör yapısı

```
UrunSatisPortali/
├── Areas/Admin/             Yönetim paneli (Controllers + Views)
├── Controllers/             Kullanıcı arayüzü controller'ları
├── Data/                    AppDbContext (Identity + ilişkiler + seed), DbSeeder
├── Helpers/                 Claims factory, Türkçe Identity hataları, uzantı metotları
├── Hubs/                    SignalR NotificationHub
├── Models/Entities/         Veritabanı tabloları
├── Models/ViewModels/       Form ve sayfa modelleri
├── Repositories/            Generic + tabloya özel repository sınıfları
├── Services/                NotificationService (SignalR'a controller'dan mesaj)
├── Views/                   Kullanıcı arayüzü
└── wwwroot/                 css, js, görseller, kütüphaneler (bootstrap, icons, signalr, chart.js)
```

---

## GitHub'a yükleme / güncelleme

Vizede depo oluşturduysanız, eski proje klasörünün içindeki `.git` klasörünü bu yeni klasöre kopyalayın, sonra:
```bash
git add .
git commit -m "Final: Identity, rol yönetimi, SignalR, kullanıcı arayüzü"
git push
```
İlk kez yüklüyorsanız:
```bash
git init
git add .
git commit -m "Ürün Satış Portalı - final"
git branch -M main
git remote add origin https://github.com/KULLANICI_ADINIZ/UrunSatisPortali.git
git push -u origin main
```
(Visual Studio'da: **Git > Commit or Stash** ve **Git > Push** menüleri de kullanılabilir.)

---

## Sorun giderme

| Hata | Çözüm |
|---|---|
| *Projede hiç migration yok!* | Package Manager Console'da `Add-Migration InitialCreate` |
| *transient failure* / *network-related or instance-specific error* | LocalDB kurulu değil: Visual Studio Installer → Değiştir → Tek tek bileşenler → **SQL Server Express LocalDB**. Ya da bağlantıyı `.\SQLEXPRESS` yapın |
| *Invalid column name ...* | Aynı isimde eski bir veritabanı var: `appsettings.json` içinde `Database=` adını değiştirin |
| Migration'da model hatası | `Migrations` klasörünü silin, `Add-Migration InitialCreate` komutunu tekrar çalıştırın |
