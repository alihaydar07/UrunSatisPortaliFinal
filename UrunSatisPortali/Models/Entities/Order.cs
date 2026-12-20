using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UrunSatisPortali.Models.Entities
{
    public class Order : BaseEntity
    {
        [Display(Name = "Sipariş No")]
        [StringLength(20)]
        public string OrderNumber { get; set; } = string.Empty;

        public int AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        [Display(Name = "Toplam Tutar")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Durum")]
        public OrderStatus Status { get; set; } = OrderStatus.Beklemede;

        [Display(Name = "Alıcı Adı")]
        [StringLength(100)]
        public string ReceiverName { get; set; } = string.Empty;

        [Display(Name = "Telefon")]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Teslimat Adresi")]
        [StringLength(500)]
        public string ShippingAddress { get; set; } = string.Empty;

        [Display(Name = "Sipariş Notu")]
        [StringLength(500)]
        public string? Note { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
