using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortali.Models.Entities;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.Services;

namespace UrunSatisPortali.Areas.Admin.Controllers
{
    // İletişim formundan gelen mesajlar
    [Area("Admin")]
    [Authorize(Roles = RoleNames.Yonetim)]
    public class MessageController : Controller
    {
        private readonly ContactMessageRepository _messageRepository;
        private readonly NotificationService _notificationService;

        public MessageController(ContactMessageRepository messageRepository, NotificationService notificationService)
        {
            _messageRepository = messageRepository;
            _notificationService = notificationService;
        }

        public IActionResult Index()
        {
            return View(_messageRepository.GetListOrdered());
        }

        // Mesajı açınca okundu olarak işaretlenir
        public async Task<IActionResult> Detail(int id)
        {
            var message = _messageRepository.GetById(id);
            if (message == null) return NotFound();

            if (!message.IsRead)
            {
                message.IsRead = true;
                _messageRepository.Update(message);
                await _notificationService.RefreshDashboardAsync();
            }
            return View(message);
        }

        // ---------- AJAX ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var message = _messageRepository.GetById(id);
            if (message == null)
                return Json(new { success = false, message = "Mesaj bulunamadı." });

            _messageRepository.Delete(message);
            await _notificationService.RefreshDashboardAsync();
            return Json(new { success = true, message = "Mesaj silindi." });
        }
    }
}
