using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UrunSatisPortali.Models.Entities
{
    public class OrderItem : BaseEntity
    {
        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        // Ürün adı sipariş anındaki haliyle saklanır
        [Display(Name = "Ürün")]
        [StringLength(100)]
        public string ProductName { get; set; } = string.Empty;

        [Display(Name = "Adet")]
        public int Quantity { get; set; }

        [Display(Name = "Birim Fiyat")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [NotMapped]
        public decimal LineTotal => Quantity * UnitPrice;
    }
}
