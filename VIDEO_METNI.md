# Tanıtım Videosu Akışı (en fazla 5 dakika)

**Hazırlık:**
- Videodan önce projeyi bir kez çalıştırın, veriler oluşsun.
- İki tarayıcı penceresini yan yana açın:
  - **Sol:** normal pencere, Admin olarak giriş yapılmış, Dashboard açık
  - **Sağ:** gizli pencere, site tarafı. Burada `uye@urunsatis.com` ile giriş yapacaksınız
- Kayıt için Windows'ta **Win + G** (Xbox Game Bar) veya OBS kullanabilirsiniz.

---

### 0:00 – 0:20 | Giriş
> "Merhaba, ben [Ad Soyad], numaram [....]. İnternet Programcılığı I dersi kapsamında ASP.NET Core MVC ve .NET 10 ile hazırladığım **Ürün Satış Portalı**'nı, yani TrendSepet'i tanıtacağım."

### 0:20 – 1:10 | Kod yapısı (Visual Studio)
Solution Explorer'da klasörleri sırayla gösterin:
- **Models/Entities:** "Ürün, kategori, sipariş, sepet, favori, yorum ve mesaj tablolarım var. Kullanıcı ve rol tabloları Identity'den türetiliyor: `AppUser : IdentityUser`, `AppRole : IdentityRole`."
- **Data/AppDbContext.cs:** "`IdentityDbContext`'ten türettim. İlişkileri Fluent API ile kurdum, başlangıç verilerini `HasData` ile ekliyorum. Code-First ve migration kullandım." → **Migrations** klasörünü gösterin.
- **Repositories:** "Ortak CRUD işlemleri `GenericRepository` içinde, her tablonun kendi repository'si buradan türüyor."
- **Program.cs:** `AddIdentity`, `ConfigureApplicationCookie`, `AddSignalR`, `MapHub` satırlarını gösterin. "Oturum açma, Identity'nin cookie altyapısıyla yapılıyor."
- **Hubs/NotificationHub.cs:** "SignalR hub'ım bu. Yöneticiler 'Yonetim' grubuna ekleniyor."

### 1:10 – 2:30 | Kullanıcı arayüzü (sağ pencere)
- Ana sayfa: öne çıkanlar, çok satanlar, kategoriler.
- **Ürünler:** kategori seçin, fiyat filtresi uygulayın, sıralamayı değiştirin, alt kısımdaki sayfalamayı gösterin.
- Bir ürünü açın. Yıldızları ve **Değerlendirmeler** sekmesini gösterin.
- Giriş yapmadan kalbe tıklayın: "Giriş yapmadan favori eklenemiyor." Sonra `uye@urunsatis.com` ile giriş yapın.
- Bir ürünü **favorilere ekleyin** ve **sepete ekleyin**. "Bunlar AJAX ile, sayfa yenilenmiyor. Sepet sayacı da anlık güncelleniyor."
- Sepette adedi değiştirin: toplamlar AJAX ile güncellenir.
- **Siparişi tamamla**. Bu anda **sol pencereye bakın:** zil çalar, bildirim düşer, sayaçlar ve grafik kendiliğinden değişir.
  > "Siparişi verdiğim anda yönetim paneline SignalR ile canlı bildirim geldi, dashboard sayfa yenilenmeden güncellendi."

### 2:30 – 3:40 | Yönetim paneli (sol pencere)
- Dashboard: ciro, sipariş sayısı, çevrimiçi ziyaretçi sayısı, satış ve durum grafikleri.
- **Siparişler:** yeni siparişin durumunu "Kargoya Verildi" yapın. **Sağ pencerede** müşteriye anında bildirim çıkar.
  > "Sipariş durumu değişince müşteriye de SignalR ile kişisel bildirim gidiyor."
- **Ürünler:** aktif/pasif anahtarı (AJAX), yeni ürün ekleme formu ve görsel yükleme.
- **Yorumlar:** onay bekleyen yorumu onaylayın.
- **Mesajlar:** iletişim formundan gelen mesajı açın.

### 3:40 – 4:40 | Identity ve rol yönetimi
- **Roller:** "Admin, Personel ve Uye sistem rollerim var. Panelden yeni rol ekleyebiliyorum." Örneğin `Muhasebe` rolü ekleyin.
- **Kullanıcılar → Düzenle:** kullanıcıya rol atayın (checkbox), pasif yapın.
- Yetki ayrımını gösterin: çıkış yapıp `personel@urunsatis.com` ile girin. Menüde **Kullanıcılar** ve **Roller** yok. Adres çubuğuna `/Admin/User` yazın: **Yetkisiz Erişim** sayfası açılır.
- (İsteğe bağlı) 5 kez yanlış parola girin: hesap kilitlenir. Bu Identity'nin lockout özelliği.

### 4:40 – 5:00 | Kapanış
> "Proje kodları GitHub'da, linki açıklamada. İzlediğiniz için teşekkürler."

---

**YouTube ayarları:**
- **Başlık:** `TrendSepet - Ürün Satış Portalı | ASP.NET Core MVC Final Projesi`
- **Açıklama:** GitHub linki ve kullanılan teknolojiler (ASP.NET Core MVC, EF Core, SQL Server, Identity, SignalR, AJAX, Bootstrap 5)
- **Görünürlük:** "Liste dışı" (unlisted) yeterlidir, link ile açılır. Yönergede aksi yazmıyor.
