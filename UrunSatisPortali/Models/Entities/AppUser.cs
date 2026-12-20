using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace UrunSatisPortali.Models.Entities
{
    // ASP.NET Identity kullanıcı tablosu (AspNetUsers) - Id tipi int
    // UserName, Email, PasswordHash, PhoneNumber gibi alanlar IdentityUser'dan gelir.
    public class AppUser : IdentityUser<int>
    {
        [Display(Name = "Ad Soyad")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Adres")]
        [StringLength(500)]
        public string? Address { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Kayıt Tarihi")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
