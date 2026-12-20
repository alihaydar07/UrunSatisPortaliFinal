using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Security.Claims;
using UrunSatisPortali.Models.Entities;

namespace UrunSatisPortali.Helpers
{
    public static class Extensions
    {
        private static readonly CultureInfo Tr = new("tr-TR");

        // 1299.9 -> "1.299,90 ₺"
        public static string ToTL(this decimal value)
        {
            return value.ToString("N2", Tr) + " ₺";
        }

        // Enum üzerindeki [Display(Name="...")] değerini döndürür
        public static string GetDisplayName(this Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
            var attr = member?.GetCustomAttribute<DisplayAttribute>();
            return attr?.GetName() ?? value.ToString();
        }

        public static string GetBadgeClass(this OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Beklemede => "bg-warning text-dark",
                OrderStatus.Hazirlaniyor => "bg-info text-dark",
                OrderStatus.Kargoda => "bg-primary",
                OrderStatus.TeslimEdildi => "bg-success",
                OrderStatus.IptalEdildi => "bg-danger",
                _ => "bg-secondary"
            };
        }

        // Oturum açmış kullanıcının Id değeri
        public static int GetUserId(this ClaimsPrincipal user)
        {
            var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(id, out var result) ? result : 0;
        }

        // Cookie'deki Ad Soyad bilgisi (AppClaimsPrincipalFactory ekler)
        public static string GetFullName(this ClaimsPrincipal user)
        {
            return user.FindFirstValue("FullName") ?? user.Identity?.Name ?? "";
        }

        public static bool IsManager(this ClaimsPrincipal user)
        {
            return user.IsInRole(RoleNames.Admin) || user.IsInRole(RoleNames.Personel);
        }

        // 4 -> ★★★★☆ şeklinde yıldız HTML'i
        public static string Stars(this double rating)
        {
            var html = "";
            for (int i = 1; i <= 5; i++)
            {
                if (rating >= i) html += "<i class=\"bi bi-star-fill\"></i>";
                else if (rating >= i - 0.5) html += "<i class=\"bi bi-star-half\"></i>";
                else html += "<i class=\"bi bi-star\"></i>";
            }
            return html;
        }

        public static string TimeAgo(this DateTime date)
        {
            var span = DateTime.Now - date;
            if (span.TotalMinutes < 1) return "az önce";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} dk önce";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours} saat önce";
            if (span.TotalDays < 30) return $"{(int)span.TotalDays} gün önce";
            return date.ToString("dd.MM.yyyy");
        }

        public static string ImageOrDefault(this Product product)
        {
            return string.IsNullOrEmpty(product.ImagePath) ? "/img/no-image.svg" : product.ImagePath;
        }
    }
}
