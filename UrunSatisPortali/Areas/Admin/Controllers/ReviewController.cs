using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortali.Models.Entities;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.Services;

namespace UrunSatisPortali.Areas.Admin.Controllers
{
    // Ürün yorumlarının onaylanması / silinmesi
    [Area("Admin")]
    [Authorize(Roles = RoleNames.Yonetim)]
    public class ReviewController : Controller
    {
        private readonly ReviewRepository _reviewRepository;
        private readonly NotificationService _notificationService;

        public ReviewController(ReviewRepository reviewRepository, NotificationService notificationService)
        {
            _reviewRepository = reviewRepository;
            _notificationService = notificationService;
        }

        // approved: null = tümü, false = onay bekleyenler, true = onaylılar
        public IActionResult Index(bool? approved)
        {
            ViewBag.Approved = approved;
            return View(_reviewRepository.GetListWithDetails(approved));
        }

        // ---------- AJAX ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleApprove(int id)
        {
            var review = _reviewRepository.GetById(id);
            if (review == null)
                return Json(new { success = false, message = "Yorum bulunamadı." });

            review.IsApproved = !review.IsApproved;
            _reviewRepository.Update(review);

            if (review.IsApproved)
            {
                await _notificationService.NotifyUserAsync(review.AppUserId, "Yorumunuz yayında",
                    "Ürün değerlendirmeniz onaylandı, teşekkürler!",
                    Url.Action("Detail", "Product", new { area = "", id = review.ProductId }));
            }
            await _notificationService.RefreshDashboardAsync();

            return Json(new
            {
                success = true,
                isActive = review.IsApproved,
                message = review.IsApproved ? "Yorum onaylandı ve yayınlandı." : "Yorum yayından kaldırıldı."
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var review = _reviewRepository.GetById(id);
            if (review == null)
                return Json(new { success = false, message = "Yorum bulunamadı." });

            _reviewRepository.Delete(review);
            await _notificationService.RefreshDashboardAsync();
            return Json(new { success = true, message = "Yorum silindi." });
        }
    }
}
