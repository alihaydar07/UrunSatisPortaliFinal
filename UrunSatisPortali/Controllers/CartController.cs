using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortali.Helpers;
using UrunSatisPortali.Models.Entities;
using UrunSatisPortali.Models.ViewModels;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.Services;

namespace UrunSatisPortali.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly CartRepository _cartRepository;
        private readonly ProductRepository _productRepository;
        private readonly OrderRepository _orderRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly NotificationService _notificationService;

        public CartController(CartRepository cartRepository, ProductRepository productRepository,
                              OrderRepository orderRepository, UserManager<AppUser> userManager,
                              NotificationService notificationService)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _userManager = userManager;
            _notificationService = notificationService;
        }

        public IActionResult Index()
        {
            var model = new CartViewModel { Items = _cartRepository.GetByUser(User.GetUserId()) };
            return View(model);
        }

        // ---------- AJAX ----------

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Count()
        {
            var count = User.Identity?.IsAuthenticated == true ? _cartRepository.GetCount(User.GetUserId()) : 0;
            return Json(new { count });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int productId, int quantity = 1)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Json(new
                {
                    success = false,
                    requireLogin = true,
                    message = "Sepete ürün eklemek için giriş yapmalısınız.",
                    loginUrl = Url.Action("Login", "Account", new { returnUrl = Url.Action("Detail", "Product", new { id = productId }) })
                });
            }

            var product = _productRepository.GetActiveById(productId);
            if (product == null)
                return Json(new { success = false, message = "Ürün bulunamadı." });

            if (quantity < 1) quantity = 1;
            var userId = User.GetUserId();
            var item = _cartRepository.GetItem(userId, productId);
            var newQuantity = (item?.Quantity ?? 0) + quantity;

            if (newQuantity > product.Stock)
                return Json(new { success = false, message = $"Yetersiz stok! En fazla {product.Stock} adet ekleyebilirsiniz." });

            if (item == null)
            {
                _cartRepository.Add(new CartItem { AppUserId = userId, ProductId = productId, Quantity = quantity });
            }
            else
            {
                item.Quantity = newQuantity;
                _cartRepository.Update(item);
            }

            return Json(new
            {
                success = true,
                message = $"{product.Name} sepete eklendi.",
                count = _cartRepository.GetCount(userId)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var userId = User.GetUserId();
            var item = _cartRepository.GetByUser(userId).FirstOrDefault(c => c.Id == id);
            if (item == null || item.Product == null)
                return Json(new { success = false, message = "Sepet öğesi bulunamadı." });

            string? message = null;
            if (quantity < 1) quantity = 1;
            if (quantity > item.Product.Stock)
            {
                quantity = item.Product.Stock;
                message = $"Stokta yalnızca {item.Product.Stock} adet var.";
            }

            item.Quantity = quantity;
            _cartRepository.Update(item);

            return Json(CartSummary(userId, item.Id, message));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var userId = User.GetUserId();
            var item = _cartRepository.GetByUser(userId).FirstOrDefault(c => c.Id == id);
            if (item == null)
                return Json(new { success = false, message = "Sepet öğesi bulunamadı." });

            _cartRepository.Delete(item);
            return Json(CartSummary(userId, null, "Ürün sepetten çıkarıldı."));
        }

        private object CartSummary(int userId, int? itemId, string? message)
        {
            var cart = new CartViewModel { Items = _cartRepository.GetByUser(userId) };
            var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
            return new
            {
                success = true,
                message,
                quantity = item?.Quantity,
                lineTotal = item != null ? (item.Quantity * item.Product!.Price).ToTL() : null,
                subTotal = cart.SubTotal.ToTL(),
                shipping = cart.ShippingFee == 0 ? "Ücretsiz" : cart.ShippingFee.ToTL(),
                total = cart.Total.ToTL(),
                count = cart.Items.Sum(i => i.Quantity),
                isEmpty = cart.Items.Count == 0
            };
        }

        // ---------- Sipariş tamamlama ----------

        public async Task<IActionResult> Checkout()
        {
            var userId = User.GetUserId();
            var cart = new CartViewModel { Items = _cartRepository.GetByUser(userId) };
            if (cart.Items.Count == 0)
            {
                TempData["Error"] = "Sepetiniz boş.";
                return RedirectToAction("Index");
            }

            var user = await _userManager.GetUserAsync(User);
            var model = new CheckoutViewModel
            {
                ReceiverName = user?.FullName ?? "",
                Phone = user?.PhoneNumber ?? "",
                ShippingAddress = user?.Address ?? "",
                Cart = cart
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var userId = User.GetUserId();
            var cart = new CartViewModel { Items = _cartRepository.GetByUser(userId) };
            model.Cart = cart;

            if (cart.Items.Count == 0)
            {
                TempData["Error"] = "Sepetiniz boş.";
                return RedirectToAction("Index");
            }

            // Stok ve ürün durumu son kontrol
            foreach (var item in cart.Items)
            {
                if (item.Product == null || !item.Product.IsActive)
                    ModelState.AddModelError("", $"'{item.Product?.Name}' artık satışta değil, lütfen sepetten çıkarın.");
                else if (item.Quantity > item.Product.Stock)
                    ModelState.AddModelError("", $"'{item.Product.Name}' için yeterli stok yok (stok: {item.Product.Stock}).");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var order = _orderRepository.CreateFromCart(userId, cart.Items, cart.Total,
                model.ReceiverName, model.Phone, model.ShippingAddress, model.Note);

            // SignalR: yönetim paneline canlı "yeni sipariş" bildirimi
            await _notificationService.NotifyManagersAsync("order", "Yeni sipariş",
                $"{User.GetFullName()} - {order.OrderNumber} - {order.TotalAmount.ToTL()}",
                Url.Action("Detail", "Order", new { area = "Admin", id = order.Id }));

            // Siparişten sonra kritik stoğa düşen ürünler için uyarı
            foreach (var item in cart.Items.Where(i => i.Product != null && i.Product.Stock <= 5))
            {
                await _notificationService.NotifyManagersAsync("stock", "Kritik stok",
                    $"{item.Product!.Name} ürününden {item.Product.Stock} adet kaldı.",
                    Url.Action("Update", "Product", new { area = "Admin", id = item.ProductId }));
            }
            await _notificationService.RefreshDashboardAsync();

            return RedirectToAction("Success", "Order", new { id = order.Id });
        }
    }
}
