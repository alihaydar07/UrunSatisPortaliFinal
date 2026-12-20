using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortali.Helpers;
using UrunSatisPortali.Hubs;
using UrunSatisPortali.Models.Entities;
using UrunSatisPortali.Models.ViewModels;
using UrunSatisPortali.Repositories;

namespace UrunSatisPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleNames.Yonetim)]
    public class HomeController : Controller
    {
        private readonly ProductRepository _productRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly OrderRepository _orderRepository;
        private readonly ReviewRepository _reviewRepository;
        private readonly ContactMessageRepository _messageRepository;
        private readonly UserManager<AppUser> _userManager;

        public HomeController(ProductRepository productRepository, CategoryRepository categoryRepository,
                              OrderRepository orderRepository, ReviewRepository reviewRepository,
                              ContactMessageRepository messageRepository, UserManager<AppUser> userManager)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _orderRepository = orderRepository;
            _reviewRepository = reviewRepository;
            _messageRepository = messageRepository;
            _userManager = userManager;
        }

        // Yönetim paneli ana sayfası (Dashboard)
        public async Task<IActionResult> Index()
        {
            var members = await _userManager.GetUsersInRoleAsync(RoleNames.Uye);
            var model = new DashboardViewModel
            {
                ProductCount = _productRepository.Count(),
                CategoryCount = _categoryRepository.Count(),
                UserCount = members.Count,
                OrderCount = _orderRepository.Count(),
                PendingOrderCount = _orderRepository.Count(o => o.Status == OrderStatus.Beklemede),
                TotalRevenue = _orderRepository.GetTotalRevenue(),
                TodayRevenue = _orderRepository.GetTodayRevenue(),
                PendingReviewCount = _reviewRepository.Count(r => !r.IsApproved),
                UnreadMessageCount = _messageRepository.Count(m => !m.IsRead),
                LatestOrders = _orderRepository.GetLatest(6),
                LowStockProducts = _productRepository.GetLowStock(5, 6),
                DailySales = _orderRepository.GetDailySales(7),
                StatusCounts = _orderRepository.GetStatusCounts(),
                BestSellers = _productRepository.GetBestSellers(5)
            };
            return View(model);
        }

        // ---------- AJAX (SignalR "DashboardChanged" geldiğinde çağrılır) ----------
        // Sayaçları, menü rozetlerini ve grafikleri güncellemek için JSON döner.
        [HttpGet]
        public async Task<IActionResult> Stats()
        {
            var members = await _userManager.GetUsersInRoleAsync(RoleNames.Uye);
            var daily = _orderRepository.GetDailySales(7);
            var statusCounts = _orderRepository.GetStatusCounts();
            var latest = _orderRepository.GetLatest(6);

            return Json(new
            {
                totalRevenue = _orderRepository.GetTotalRevenue().ToTL(),
                todayRevenue = _orderRepository.GetTodayRevenue().ToTL(),
                orderCount = _orderRepository.Count(),
                pendingOrders = _orderRepository.Count(o => o.Status == OrderStatus.Beklemede),
                productCount = _productRepository.Count(),
                categoryCount = _categoryRepository.Count(),
                userCount = members.Count,
                pendingReviews = _reviewRepository.Count(r => !r.IsApproved),
                unreadMessages = _messageRepository.Count(m => !m.IsRead),
                onlineVisitors = NotificationHub.OnlineVisitorCount,
                onlineMembers = NotificationHub.OnlineMemberCount,
                sales = new
                {
                    labels = daily.Select(d => d.Day.ToString("dd.MM")),
                    totals = daily.Select(d => d.Total),
                    counts = daily.Select(d => d.Count)
                },
                statuses = new
                {
                    labels = statusCounts.Keys.Select(k => k.GetDisplayName()),
                    values = statusCounts.Values
                },
                latestOrders = latest.Select(o => new
                {
                    id = o.Id,
                    number = o.OrderNumber,
                    customer = o.AppUser?.FullName,
                    date = o.CreatedDate.ToString("dd.MM.yyyy HH:mm"),
                    total = o.TotalAmount.ToTL(),
                    status = o.Status.GetDisplayName(),
                    badge = o.Status.GetBadgeClass()
                })
            });
        }
    }
}
