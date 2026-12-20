using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortali.Helpers;
using UrunSatisPortali.Models.Entities;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.Services;

namespace UrunSatisPortali.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly OrderRepository _orderRepository;
        private readonly NotificationService _notificationService;

        public OrderController(OrderRepository orderRepository, NotificationService notificationService)
        {
            _orderRepository = orderRepository;
            _notificationService = notificationService;
        }

        // Siparişlerim
        public IActionResult Index()
        {
            var orders = _orderRepository.GetByUser(User.GetUserId());
            return View(orders);
        }

        public IActionResult Detail(int id)
        {
            var order = _orderRepository.GetDetail(id);
            // Kullanıcı yalnızca kendi siparişini görebilir
            if (order == null || order.AppUserId != User.GetUserId())
            {
                return NotFound();
            }
            return View(order);
        }

        // Kullanıcı, henüz hazırlanmaya başlanmamış siparişini iptal edebilir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var order = _orderRepository.GetById(id);
            if (order == null || order.AppUserId != User.GetUserId())
            {
                return NotFound();
            }
            if (order.Status != OrderStatus.Beklemede)
            {
                TempData["Error"] = "Sadece 'Beklemede' durumundaki siparişler iptal edilebilir.";
                return RedirectToAction("Detail", new { id });
            }

            _orderRepository.ChangeStatus(order, OrderStatus.IptalEdildi);

            await _notificationService.NotifyManagersAsync("order", "Sipariş iptali",
                $"{User.GetFullName()} {order.OrderNumber} numaralı siparişini iptal etti.",
                Url.Action("Detail", "Order", new { area = "Admin", id = order.Id }));
            await _notificationService.RefreshDashboardAsync();

            TempData["Success"] = "Siparişiniz iptal edildi.";
            return RedirectToAction("Detail", new { id });
        }

        public IActionResult Success(int id)
        {
            var order = _orderRepository.GetById(id);
            if (order == null || order.AppUserId != User.GetUserId())
            {
                return RedirectToAction("Index");
            }
            return View(order);
        }
    }
}
