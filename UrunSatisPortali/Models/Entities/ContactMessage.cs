using System.ComponentModel.DataAnnotations;

namespace UrunSatisPortali.Models.Entities
{
    // İletişim formundan gelen mesajlar
    public class ContactMessage : BaseEntity
    {
        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad Soyad Giriniz!")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Konu")]
        [Required(ErrorMessage = "Konu Giriniz!")]
        [StringLength(150)]
        public string Subject { get; set; } = string.Empty;

        [Display(Name = "Mesaj")]
        [Required(ErrorMessage = "Mesaj Giriniz!")]
        [StringLength(2000)]
        public string Message { get; set; } = string.Empty;

        [Display(Name = "Okundu")]
        public bool IsRead { get; set; }
    }
}
