using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortali.Helpers;
using UrunSatisPortali.Models.Entities;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.Services;

namespace UrunSatisPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleNames.Yonetim)]
    public class OrderController : Controller
    {
        private readonly OrderRepository _orderRepository;
        private readonly NotificationService _notificationService;

        public OrderController(OrderRepository orderRepository, NotificationService notificationService)
        {
            _orderRepository = orderRepository;
            _notificationService = notificationService;
        }

        public IActionResult Index(OrderStatus? status)
        {
            ViewBag.Status = status;
            var orders = _orderRepository.GetListWithUser(status);
            return View(orders);
        }

        public IActionResult Detail(int id)
        {
            var order = _orderRepository.GetDetail(id);
            if (order == null) return NotFound();
            return View(order);
        }

        // ---------- AJAX ----------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, OrderStatus status)
        {
            var order = _orderRepository.GetById(id);
            if (order == null)
                return Json(new { success = false, message = "Sipariş bulunamadı." });

            if (!Enum.IsDefined(typeof(OrderStatus), status))
                return Json(new { success = false, message = "Geçersiz durum." });

            if (order.Status == status)
                return Json(new { success = false, message = "Sipariş zaten bu durumda." });

            _orderRepository.ChangeStatus(order, status);

            // SignalR: müşteriye kişisel canlı bildirim + panelleri yenile
            await _notificationService.NotifyUserAsync(order.AppUserId, "Sipariş durumu güncellendi",
                $"{order.OrderNumber} numaralı siparişiniz: {status.GetDisplayName()}",
                Url.Action("Detail", "Order", new { area = "", id = order.Id }));
            await _notificationService.RefreshDashboardAsync();
            return Json(new
            {
                success = true,
                message = $"{order.OrderNumber} numaralı sipariş '{status.GetDisplayName()}' olarak güncellendi.",
                statusText = status.GetDisplayName(),
                badgeClass = status.GetBadgeClass()
            });
        }
    }
}
