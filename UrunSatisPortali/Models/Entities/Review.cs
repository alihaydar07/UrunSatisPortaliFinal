using System.ComponentModel.DataAnnotations;

namespace UrunSatisPortali.Models.Entities
{
    // Ürün değerlendirmesi (yıldız + yorum). Yönetici onayından sonra yayınlanır.
    public class Review : BaseEntity
    {
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        [Display(Name = "Puan")]
        [Range(1, 5)]
        public int Rating { get; set; }

        [Display(Name = "Yorum")]
        [StringLength(1000)]
        public string Comment { get; set; } = string.Empty;

        [Display(Name = "Onaylı")]
        public bool IsApproved { get; set; }
    }
}
