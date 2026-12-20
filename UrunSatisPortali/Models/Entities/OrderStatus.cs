using System.ComponentModel.DataAnnotations;

namespace UrunSatisPortali.Models.Entities
{
    public enum OrderStatus
    {
        [Display(Name = "Beklemede")]
        Beklemede = 0,

        [Display(Name = "Hazırlanıyor")]
        Hazirlaniyor = 1,

        [Display(Name = "Kargoya Verildi")]
        Kargoda = 2,

        [Display(Name = "Teslim Edildi")]
        TeslimEdildi = 3,

        [Display(Name = "İptal Edildi")]
        IptalEdildi = 4
    }
}
