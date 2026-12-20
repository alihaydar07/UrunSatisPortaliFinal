using System.ComponentModel.DataAnnotations;
using UrunSatisPortali.Models.Entities;

namespace UrunSatisPortali.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Product> FeaturedProducts { get; set; } = new();
        public List<Product> LatestProducts { get; set; } = new();
        public List<Product> BestSellers { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
    }

    public class ShopViewModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? Search { get; set; }
        public string? Sort { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        // Sayfalama
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 9;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }

    public class ProductDetailViewModel
    {
        public Product Product { get; set; } = null!;
        public List<Product> RelatedProducts { get; set; } = new();
        public bool IsFavorite { get; set; }

        // Değerlendirme
        public double AverageRating => Product.Reviews.Any() ? Product.Reviews.Average(r => r.Rating) : 0;
        public bool CanReview { get; set; }          // Satın almış ve daha önce yorum yapmamış
        public bool HasReviewed { get; set; }
    }

    public class CartViewModel
    {
        public List<CartItem> Items { get; set; } = new();
        public decimal SubTotal => Items.Sum(x => x.Quantity * (x.Product?.Price ?? 0));
        public decimal ShippingFee => SubTotal >= FreeShippingLimit || SubTotal == 0 ? 0 : 49.90m;
        public decimal Total => SubTotal + ShippingFee;
        public const decimal FreeShippingLimit = 1000m;
    }

    public class CheckoutViewModel
    {
        [Display(Name = "Alıcı Adı Soyadı")]
        [Required(ErrorMessage = "Alıcı Adı Giriniz!")]
        [StringLength(100)]
        public string ReceiverName { get; set; } = string.Empty;

        [Display(Name = "Telefon")]
        [Required(ErrorMessage = "Telefon Giriniz!")]
        [Phone(ErrorMessage = "Geçerli bir telefon giriniz!")]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Teslimat Adresi")]
        [Required(ErrorMessage = "Adres Giriniz!")]
        [StringLength(500)]
        public string ShippingAddress { get; set; } = string.Empty;

        [Display(Name = "Sipariş Notu")]
        [StringLength(500)]
        public string? Note { get; set; }

        public CartViewModel Cart { get; set; } = new();
    }

    public class DashboardViewModel
    {
        public decimal TodayRevenue { get; set; }
        public int PendingReviewCount { get; set; }
        public int UnreadMessageCount { get; set; }
        public List<(DateTime Day, decimal Total, int Count)> DailySales { get; set; } = new();
        public Dictionary<OrderStatus, int> StatusCounts { get; set; } = new();
        public List<Product> BestSellers { get; set; } = new();
        public int ProductCount { get; set; }
        public int CategoryCount { get; set; }
        public int UserCount { get; set; }
        public int OrderCount { get; set; }
        public int PendingOrderCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<Order> LatestOrders { get; set; } = new();
        public List<Product> LowStockProducts { get; set; } = new();
    }
}
