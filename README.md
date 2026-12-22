# TrendSepet – Ürün Satış Portalı

İnternet Programcılığı I dersi proje ödevi — Konu 6: **Ürün Satış Portalı**

ASP.NET Core MVC (.NET 10), Entity Framework Core (Code-First), SQL Server, Repository deseni,
**ASP.NET Identity** (cookie bazlı oturum + rol yönetimi), **SignalR**, jQuery **AJAX** ve **Bootstrap 5.3** ile hazırlanmıştır.

---

## Projenin anlatımı

### Projenin amacı

TrendSepet, bir mağazanın ürünlerini internetten satabildiği bir e-ticaret sitesidir. İki bölümden oluşur:

- **Kullanıcı arayüzü:** Ziyaretçiler ürünlere bakar; üyeler sepete ürün ekler, sipariş verir, favori listesi tutar ve satın aldığı ürüne yorum yapar.
- **Yönetim paneli (`/Admin`):** Mağaza çalışanları ürün, kategori, sipariş, yorum ve mesajları yönetir. Kullanıcıları ve rolleri yalnızca Admin yönetir.

### Projenin çalışma mantığı

Proje MVC yapısındadır. Tarayıcıdan gelen istek şu yolu izler:

```mermaid
flowchart LR
    T[Tarayıcı] -->|istek| C[Controller]
    C --> R[Repository]
    R --> D[AppDbContext<br/>EF Core]
    D --> S[(SQL Server)]
    C -->|ViewModel| V[View - Razor]
    V -->|HTML| T
    C --> N[NotificationService]
    N -->|SignalR| T
```

- **Controller** isteği karşılar, kuralları kontrol eder ve sonucu View'a ya da AJAX isteklerinde JSON olarak tarayıcıya gönderir.
- **Repository** veritabanı sorgularını controller'dan ayırır. Ekleme, güncelleme, silme ve listeleme gibi ortak işlemler `GenericRepository<T>` içinde bir kez yazılmıştır; diğer repository'ler bu sınıftan türer ve yalnızca kendilerine özel sorguları ekler.
- **ViewModel** sayfanın ihtiyaç duyduğu verileri tek bir sınıfta toplar. Örneğin sepetin ara toplamı, kargo ücreti ve genel toplamı `CartViewModel` içinde hesaplanır.

### Veritabanı tabloları ve ilişkileri

Veritabanı Code-First yaklaşımıyla, C# sınıflarından migration ile oluşturulur.

```mermaid
erDiagram
    Category ||--o{ Product : "içerir"
    AppUser ||--o{ Order : "verir"
    Order ||--|{ OrderItem : "satırları"
    Product ||--o{ OrderItem : "satılır"
    AppUser ||--o{ CartItem : "sepeti"
    Product ||--o{ CartItem : "sepette"
    AppUser ||--o{ Favorite : "favorileri"
    Product ||--o{ Favorite : "favoride"
    AppUser ||--o{ Review : "yazar"
    Product ||--o{ Review : "yorumları"
    AppUser }o--o{ AppRole : "rolleri"
```

| Tablo | Görevi |
|---|---|
| Category | Ürün kategorileri |
| Product | Ürün adı, açıklama, fiyat, stok, görsel, aktif ve öne çıkan bilgisi |
| Order / OrderItem | Sipariş ve siparişin ürün satırları. Ürün adı ve fiyatı sipariş anındaki haliyle saklanır; fiyat sonradan değişse de eski sipariş bozulmaz |
| CartItem | Üyenin sepetindeki ürünler |
| Favorite | Üyenin favorileri. Aynı ürün iki kez eklenemez (benzersiz indeks) |
| Review | Yıldız ve yorum; yönetici onayından sonra yayınlanır |
| ContactMessage | İletişim formundan gelen mesajlar |
| AppUser / AppRole | Identity'nin kullanıcı ve rol tabloları |

Siparişi olan ürün ve kullanıcı ile ürünü olan kategori silinemez (`DeleteBehavior.Restrict`). Böylece geçmiş kayıtlar korunur.

### Kullanıcı arayüzü

| Sayfa | Ne yapar? |
|---|---|
| Ana sayfa | Öne çıkan, yeni ve çok satan ürünler ile kategoriler |
| Ürünler | Kategori, arama ve fiyat aralığı filtresi; fiyata, ada ve popülerliğe göre sıralama; sayfa başına 9 ürün |
| Ürün detayı | Ürün bilgileri, onaylı yorumlar, ortalama puan ve benzer ürünler |
| Sepet | Adet değiştirme ve silme AJAX ile yapılır, toplam sayfa yenilenmeden güncellenir. 1.000 ₺ ve üzeri siparişte kargo ücretsiz, altında 49,90 ₺'dir |
| Sipariş verme | Alıcı ve adres bilgileri alınır, stok son kez kontrol edilir |
| Siparişlerim | Sipariş geçmişi ve durumu. Yalnızca "Beklemede" olan sipariş iptal edilebilir |
| Favorilerim | Beğenilen ürünlerin listesi |
| Hesap | Kayıt, giriş, profil ve parola değiştirme |
| İletişim | Gönderilen mesaj yönetim paneline düşer |

### Yönetim paneli

| Sayfa | Ne yapar? | Kim girebilir? |
|---|---|---|
| Dashboard | Ciro, sipariş ve üye sayıları, son 7 günün satış grafiği, sipariş durumları, azalan stoklar | Admin, Personel |
| Kategoriler, Ürünler | Ekleme, düzenleme, silme, aktif/pasif yapma, ürün görseli yükleme | Admin, Personel |
| Siparişler | Sipariş detayı ve durum değiştirme | Admin, Personel |
| Yorumlar | Yorum onaylama ve silme | Admin, Personel |
| Mesajlar | İletişim mesajlarını okuma ve silme | Admin, Personel |
| Kullanıcılar | Ekleme, rol atama, pasif yapma, kilit açma | Yalnızca Admin |
| Roller | Rol ekleme, düzenleme, silme. Admin, Personel ve Uye rolleri silinemez | Yalnızca Admin |

### Örnek akış: Bir sipariş verildiğinde ne olur?

1. Üye "Siparişi tamamla" dediğinde `CartController.Checkout` ürünlerin hâlâ satışta olduğunu ve stoğun yettiğini kontrol eder.
2. `OrderRepository.CreateFromCart` siparişi kaydeder, stoktan düşer ve sepeti boşaltır. Bu işlemler tek bir **transaction** içindedir; biri başarısız olursa hiçbiri kaydedilmez.
3. `NotificationService`, SignalR ile yönetim paneline "Yeni sipariş" bildirimi gönderir. Stok 5 veya altına düştüyse "Kritik stok" uyarısı da gider.
4. Açık olan Dashboard, sayaçlarını ve grafiklerini sayfa yenilenmeden günceller.
5. Yönetici sipariş durumunu değiştirdiğinde müşteriye anlık bildirim gider. Sipariş iptal edilirse ürünler stoğa geri eklenir.

### Güvenlik

- Parolalar düz metin olarak değil, Identity tarafından **hash**'lenerek saklanır.
- 5 hatalı giriş denemesinde hesap 5 dakika kilitlenir.
- Sayfalara erişim `[Authorize]` ve `[Authorize(Roles = ...)]` ile sınırlandırılır.
- Formlar ve AJAX istekleri `ValidateAntiForgeryToken` ile CSRF saldırılarına karşı korunur.
- Üye yalnızca kendi siparişlerini görebilir; başkasının sipariş numarasını denerse "bulunamadı" sayfası açılır.
- Yalnızca ürünü sipariş etmiş üyeler yorum yapabilir ve her ürüne bir kez yorum yazabilir.

---

## Ekran görüntüleri

Görüntüler proje çalıştırılarak, deneme hesapları ve örnek verilerle alınmıştır.

### Kullanıcı arayüzü görüntüleri

#### Ana sayfa

Sitenin giriş sayfası. Üst menüde arama kutusu, favoriler, sepet ve hesap menüsü bulunur. Sayfanın devamında kategoriler ve ürünler listelenir.

![Ana sayfa](docs/ekran-goruntuleri/01-ana-sayfa.jpg)

#### Ürünler

Sol tarafta kategori ve fiyat aralığı filtresi, sağ üstte sıralama seçeneği vardır. Stoğu azalan ürünlerde "Son 3 ürün" gibi bir uyarı görünür.

![Ürünler](docs/ekran-goruntuleri/02-urunler.jpg)

#### Ürün detayı ve sepete ekleme

"Sepete Ekle" düğmesine basılınca istek AJAX ile gönderilir. Sayfa yenilenmeden sağ altta bildirim çıkar ve üstteki sepet sayısı artar.

![Ürün detayı ve sepete ekleme](docs/ekran-goruntuleri/03-urun-detay-sepete-ekle.jpg)

#### Giriş

Giriş işlemi ASP.NET Identity ile yapılır. Yönetici ve personel girişten sonra yönetim paneline, üyeler ana sayfaya yönlendirilir.

![Giriş](docs/ekran-goruntuleri/04-giris.jpg)

#### Sepet

Adet değiştirilebilir ve ürün silinebilir. Bu örnekte toplam 1.000 ₺'yi geçtiği için kargo ücretsizdir.

![Sepet](docs/ekran-goruntuleri/05-sepet.jpg)

#### Siparişi tamamlama

Alıcı adı, telefon ve adres üyenin profilinden otomatik gelir, istenirse değiştirilebilir.

![Siparişi tamamlama](docs/ekran-goruntuleri/06-siparisi-tamamla.jpg)

#### Sipariş onayı

Sipariş kaydedildikten sonra üyeye sipariş numarası ve toplam tutar gösterilir.

![Sipariş onayı](docs/ekran-goruntuleri/07-siparis-alindi.jpg)

#### Siparişlerim

Üye geçmiş siparişlerini ve durumlarını görür. Az önce verilen sipariş listenin başında "Beklemede" olarak yer alır.

![Siparişlerim](docs/ekran-goruntuleri/08-siparislerim.jpg)

### Yönetim paneli görüntüleri

#### Dashboard

Ciro, sipariş, ürün ve üye sayıları ile satış ve sipariş durumu grafikleri. Yukarıda verilen 1.299,90 ₺'lik sipariş bugünün cirosuna yansımıştır. Sol alttaki "Canlı bağlantı aktif" yazısı SignalR bağlantısını gösterir.

![Dashboard](docs/ekran-goruntuleri/09-dashboard.jpg)

#### Siparişler

Tüm siparişler duruma göre filtrelenebilir. Durum, listeden seçilerek değiştirilir.

![Siparişler](docs/ekran-goruntuleri/10-admin-siparisler.jpg)

#### Ürünler

Ürünler buradan eklenir, düzenlenir ve silinir. "Öne çıkan" ve "Aktif" anahtarları AJAX ile çalışır. Azalan stoklar sarı renkle gösterilir.

![Ürünler](docs/ekran-goruntuleri/11-admin-urunler.jpg)

#### Yorumlar

Üyelerin yorumları yönetici onayladıktan sonra sitede yayınlanır. İlk sıradaki yorum onay beklemektedir.

![Yorumlar](docs/ekran-goruntuleri/12-admin-yorumlar.jpg)

#### Kullanıcılar

Yalnızca Admin görebilir. Kullanıcı eklenir, rol atanır veya hesap pasif yapılır. Bir kullanıcının birden fazla rolü olabilir.

![Kullanıcılar](docs/ekran-goruntuleri/13-admin-kullanicilar.jpg)

#### Roller

Yalnızca Admin görebilir. Yeni rol eklenebilir. Admin, Personel ve Uye sistem rolü olduğu için silinemez.

![Roller](docs/ekran-goruntuleri/14-admin-roller.jpg)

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
