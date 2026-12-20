using System.ComponentModel.DataAnnotations;

namespace UrunSatisPortali.Models.ViewModels
{
    // Admin panelinde ürün ekleme / düzenleme formu için
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Ürün Adı")]
        [Required(ErrorMessage = "Ürün Adı Giriniz!")]
        [StringLength(100, ErrorMessage = "Ürün Adı en fazla 100 karakter olmalıdır!")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Açıklama Giriniz!")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Fiyat (₺)")]
        [Required(ErrorMessage = "Fiyat Giriniz!")]
        public decimal? Price { get; set; }

        [Display(Name = "Stok")]
        [Required(ErrorMessage = "Stok Giriniz!")]
        [Range(0, 100000, ErrorMessage = "Stok 0 ile 100000 arasında olmalıdır!")]
        public int? Stock { get; set; }

        [Display(Name = "Kategori")]
        [Required(ErrorMessage = "Kategori Seçiniz!")]
        public int? CategoryId { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Öne Çıkan")]
        public bool IsFeatured { get; set; }

        [Display(Name = "Ürün Görseli")]
        public IFormFile? Image { get; set; }

        public string? ExistingImagePath { get; set; }
    }
}
