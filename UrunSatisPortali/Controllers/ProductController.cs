using Microsoft.AspNetCore.Mvc;
using UrunSatisPortali.Helpers;
using UrunSatisPortali.Models.Entities;
using UrunSatisPortali.Models.ViewModels;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.Services;

namespace UrunSatisPortali.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductRepository _productRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly FavoriteRepository _favoriteRepository;
        private readonly ReviewRepository _reviewRepository;
        private readonly NotificationService _notificationService;

        public ProductController(ProductRepository productRepository, CategoryRepository categoryRepository,
                                 FavoriteRepository favoriteRepository, ReviewRepository reviewRepository,
                                 NotificationService notificationService)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _favoriteRepository = favoriteRepository;
            _reviewRepository = reviewRepository;
            _notificationService = notificationService;
        }

        // /Product?categoryId=1&search=kulaklık&minPrice=100&maxPrice=2000&sort=price_asc&page=2
        public IActionResult Index(int? categoryId, string? search, decimal? minPrice, decimal? maxPrice, string? sort, int page = 1)
        {
            if (page < 1) page = 1;
            var categories = _categoryRepository.GetActiveList();

            var model = new ShopViewModel
            {
                Categories = categories,
                CategoryId = categoryId,
                CategoryName = categories.FirstOrDefault(c => c.Id == categoryId)?.Name,
                Search = search,
                Sort = sort,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Page = page
            };
            model.Products = _productRepository.Search(categoryId, search, minPrice, maxPrice, sort,
                                                       page, model.PageSize, out int total);
            model.TotalCount = total;

            SetFavoriteIds();
            return View(model);
        }

        public IActionResult Detail(int id)
        {
            var product = _productRepository.GetDetail(id);
            if (product == null)
            {
                return NotFound();
            }

            var model = new ProductDetailViewModel
            {
                Product = product,
                RelatedProducts = _productRepository.GetRelated(product.CategoryId, product.Id, 4)
            };

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.GetUserId();
                model.IsFavorite = _favoriteRepository.Get(userId, id) != null;
                model.HasReviewed = _reviewRepository.HasUserReviewed(userId, id);
                model.CanReview = !model.HasReviewed && _reviewRepository.HasUserPurchased(userId, id);
            }

            SetFavoriteIds();
            return View(model);
        }

        // ---------- AJAX: Ürüne yorum yap ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int productId, int rating, string? comment)
        {
            if (User.Identity?.IsAuthenticated != true)
                return Json(new { success = false, message = "Yorum yapmak için giriş yapmalısınız." });

            var userId = User.GetUserId();
            var product = _productRepository.GetById(productId);
            if (product == null)
                return Json(new { success = false, message = "Ürün bulunamadı." });

            if (rating < 1 || rating > 5)
                return Json(new { success = false, message = "Lütfen 1 ile 5 arasında puan veriniz." });

            if (string.IsNullOrWhiteSpace(comment) || comment.Trim().Length < 10)
                return Json(new { success = false, message = "Yorumunuz en az 10 karakter olmalıdır." });

            if (_reviewRepository.HasUserReviewed(userId, productId))
                return Json(new { success = false, message = "Bu ürünü daha önce değerlendirdiniz." });

            if (!_reviewRepository.HasUserPurchased(userId, productId))
                return Json(new { success = false, message = "Sadece satın aldığınız ürünleri değerlendirebilirsiniz." });

            var comment1000 = comment.Trim();
            if (comment1000.Length > 1000) comment1000 = comment1000.Substring(0, 1000);

            var review = new Review
            {
                ProductId = productId,
                AppUserId = userId,
                Rating = rating,
                Comment = comment1000,
                IsApproved = false
            };
            _reviewRepository.Add(review);

            // SignalR: yöneticilere "onay bekleyen yorum" bildirimi
            await _notificationService.NotifyManagersAsync("review", "Yeni yorum",
                $"{User.GetFullName()}, '{product.Name}' ürününe {rating} yıldız verdi.",
                Url.Action("Index", "Review", new { area = "Admin", approved = false }));
            await _notificationService.RefreshDashboardAsync();

            return Json(new { success = true, message = "Teşekkürler! Yorumunuz onaylandıktan sonra yayınlanacaktır." });
        }

        private void SetFavoriteIds()
        {
            ViewData["FavoriteIds"] = User.Identity?.IsAuthenticated == true
                ? _favoriteRepository.GetProductIds(User.GetUserId())
                : new List<int>();
        }
    }
}
