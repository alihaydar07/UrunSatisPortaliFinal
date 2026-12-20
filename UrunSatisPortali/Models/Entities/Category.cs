using System.ComponentModel.DataAnnotations;

namespace UrunSatisPortali.Models.Entities
{
    public class Category : BaseEntity
    {
        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori Adı Giriniz!")]
        [StringLength(50, ErrorMessage = "Kategori Adı en fazla 50 karakter olmalıdır!")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        [StringLength(250, ErrorMessage = "Açıklama en fazla 250 karakter olmalıdır!")]
        public string? Description { get; set; }

        [Display(Name = "İkon")]
        [StringLength(50)]
        public string? Icon { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
