using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortali.Helpers;
using UrunSatisPortali.Models.Entities;
using UrunSatisPortali.Repositories;

namespace UrunSatisPortali.Controllers
{
    [Authorize]
    public class FavoriteController : Controller
    {
        private readonly FavoriteRepository _favoriteRepository;
        private readonly ProductRepository _productRepository;

        public FavoriteController(FavoriteRepository favoriteRepository, ProductRepository productRepository)
        {
            _favoriteRepository = favoriteRepository;
            _productRepository = productRepository;
        }

        // Favorilerim sayfası
        public IActionResult Index()
        {
            var userId = User.GetUserId();
            var favorites = _favoriteRepository.GetByUser(userId);
            ViewData["FavoriteIds"] = favorites.Select(f => f.ProductId).ToList();
            return View(favorites.Select(f => f.Product!).ToList());
        }

        // ---------- AJAX: Favoriye ekle / çıkar ----------
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Toggle(int productId)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Json(new
                {
                    success = false,
                    requireLogin = true,
                    message = "Favorilere eklemek için giriş yapmalısınız.",
                    loginUrl = Url.Action("Login", "Account", new { returnUrl = Url.Action("Detail", "Product", new { id = productId }) })
                });
            }

            var product = _productRepository.GetById(productId);
            if (product == null)
                return Json(new { success = false, message = "Ürün bulunamadı." });

            var userId = User.GetUserId();
            var favorite = _favoriteRepository.Get(userId, productId);
            bool isFavorite;

            if (favorite == null)
            {
                _favoriteRepository.Add(new Favorite { AppUserId = userId, ProductId = productId });
                isFavorite = true;
            }
            else
            {
                _favoriteRepository.Delete(favorite);
                isFavorite = false;
            }

            return Json(new
            {
                success = true,
                isFavorite,
                message = isFavorite ? $"{product.Name} favorilere eklendi." : $"{product.Name} favorilerden çıkarıldı."
            });
        }
    }
}
