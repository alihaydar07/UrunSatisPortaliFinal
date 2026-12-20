using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortali.Helpers;
using UrunSatisPortali.Models;
using UrunSatisPortali.Models.Entities;
using UrunSatisPortali.Models.ViewModels;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.Services;

namespace UrunSatisPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProductRepository _productRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly FavoriteRepository _favoriteRepository;
        private readonly ContactMessageRepository _contactMessageRepository;
        private readonly NotificationService _notificationService;

        public HomeController(ProductRepository productRepository, CategoryRepository categoryRepository,
                              FavoriteRepository favoriteRepository, ContactMessageRepository contactMessageRepository,
                              NotificationService notificationService)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _favoriteRepository = favoriteRepository;
            _contactMessageRepository = contactMessageRepository;
            _notificationService = notificationService;
        }

        public IActionResult Index()
        {
            var model = new HomeViewModel
            {
                FeaturedProducts = _productRepository.GetFeatured(8),
                LatestProducts = _productRepository.GetLatest(8),
                BestSellers = _productRepository.GetBestSellers(4),
                Categories = _categoryRepository.GetActiveList()
            };
            SetFavoriteIds();
            return View(model);
        }

        public IActionResult About()
        {
            return View();
        }

        // ---------------- İletişim ----------------

        public IActionResult Contact()
        {
            var model = new ContactMessage();
            if (User.Identity?.IsAuthenticated == true)
            {
                model.FullName = User.GetFullName();
                model.Email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "";
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessage model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.IsRead = false;
            _contactMessageRepository.Add(model);

            // SignalR: yönetim paneline yeni mesaj bildirimi
            await _notificationService.NotifyManagersAsync("message", "Yeni mesaj", $"{model.FullName}: {model.Subject}",
                Url.Action("Detail", "Message", new { area = "Admin", id = model.Id }));
            await _notificationService.RefreshDashboardAsync();

            TempData["Success"] = "Mesajınız alındı. En kısa sürede size dönüş yapacağız.";
            return RedirectToAction("Contact");
        }

        // ---------------- Hata sayfaları ----------------

        public IActionResult Status(int code)
        {
            Response.StatusCode = code;
            ViewBag.Code = code;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private void SetFavoriteIds()
        {
            ViewData["FavoriteIds"] = User.Identity?.IsAuthenticated == true
                ? _favoriteRepository.GetProductIds(User.GetUserId())
                : new List<int>();
        }
    }
}
