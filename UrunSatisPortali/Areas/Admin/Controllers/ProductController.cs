using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UrunSatisPortali.Models.Entities;
using UrunSatisPortali.Models.ViewModels;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.Services;

namespace UrunSatisPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleNames.Yonetim)]
    public class ProductController : Controller
    {
        private readonly ProductRepository _productRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _env;
        private readonly NotificationService _notificationService;

        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

        public ProductController(ProductRepository productRepository, CategoryRepository categoryRepository,
                                 IWebHostEnvironment env, NotificationService notificationService)
        {
            _notificationService = notificationService;
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _env = env;
        }

        public IActionResult Index()
        {
            var products = _productRepository.GetListWithCategory();
            return View(products);
        }

        public IActionResult Add()
        {
            LoadCategories();
            return View(new ProductViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ProductViewModel model)
        {
            ValidateForm(model);
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(model);
            }

            var product = new Product
            {
                Name = model.Name.Trim(),
                Description = model.Description,
                Price = model.Price!.Value,
                Stock = model.Stock!.Value,
                CategoryId = model.CategoryId!.Value,
                IsActive = model.IsActive,
                IsFeatured = model.IsFeatured,
                ImagePath = model.Image != null ? SaveImage(model.Image) : null
            };
            _productRepository.Add(product);
            await _notificationService.RefreshDashboardAsync();

            TempData["Success"] = "Ürün eklendi.";
            return RedirectToAction("Index");
        }

        public IActionResult Update(int id)
        {
            var product = _productRepository.GetById(id);
            if (product == null) return NotFound();

            var model = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                CategoryId = product.CategoryId,
                IsActive = product.IsActive,
                IsFeatured = product.IsFeatured,
                ExistingImagePath = product.ImagePath
            };
            LoadCategories();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ProductViewModel model)
        {
            var product = _productRepository.GetById(model.Id);
            if (product == null) return NotFound();

            ValidateForm(model);
            if (!ModelState.IsValid)
            {
                model.ExistingImagePath = product.ImagePath;
                LoadCategories();
                return View(model);
            }

            product.Name = model.Name.Trim();
            product.Description = model.Description;
            product.Price = model.Price!.Value;
            product.Stock = model.Stock!.Value;
            product.CategoryId = model.CategoryId!.Value;
            product.IsActive = model.IsActive;
            product.IsFeatured = model.IsFeatured;

            if (model.Image != null)
            {
                DeleteImage(product.ImagePath);
                product.ImagePath = SaveImage(model.Image);
            }

            _productRepository.Update(product);
            await _notificationService.RefreshDashboardAsync();
            TempData["Success"] = "Ürün güncellendi.";
            return RedirectToAction("Index");
        }

        // ---------- AJAX ----------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = _productRepository.GetById(id);
            if (product == null)
                return Json(new { success = false, message = "Ürün bulunamadı." });

            if (_productRepository.HasOrders(id))
                return Json(new { success = false, message = "Bu ürün siparişlerde yer aldığı için silinemez. Pasif hale getirebilirsiniz." });

            DeleteImage(product.ImagePath);
            _productRepository.Delete(product);
            await _notificationService.RefreshDashboardAsync();
            return Json(new { success = true, message = $"'{product.Name}' silindi." });
        }

        // field: "active" veya "featured"
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus(int id, string field = "active")
        {
            var product = _productRepository.GetById(id);
            if (product == null)
                return Json(new { success = false, message = "Ürün bulunamadı." });

            if (field == "featured")
                product.IsFeatured = !product.IsFeatured;
            else
                product.IsActive = !product.IsActive;

            _productRepository.Update(product);
            return Json(new
            {
                success = true,
                value = field == "featured" ? product.IsFeatured : product.IsActive,
                message = "Ürün durumu güncellendi."
            });
        }

        // ---------- Yardımcı metotlar ----------

        private void LoadCategories()
        {
            ViewBag.Categories = new SelectList(_categoryRepository.GetList().OrderBy(c => c.Name), "Id", "Name");
        }

        private void ValidateForm(ProductViewModel model)
        {
            if (model.Price.HasValue && model.Price <= 0)
                ModelState.AddModelError(nameof(model.Price), "Fiyat 0'dan büyük olmalıdır!");

            if (model.Image != null)
            {
                var ext = Path.GetExtension(model.Image.FileName).ToLowerInvariant();
                if (!AllowedExtensions.Contains(ext))
                    ModelState.AddModelError(nameof(model.Image), "Sadece jpg, jpeg, png, webp veya gif yükleyebilirsiniz!");
                else if (model.Image.Length > 2 * 1024 * 1024)
                    ModelState.AddModelError(nameof(model.Image), "Görsel boyutu en fazla 2 MB olmalıdır!");
            }
        }

        private string SaveImage(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "img", "products");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName).ToLowerInvariant();
            using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
            {
                file.CopyTo(stream);
            }
            return "/img/products/" + fileName;
        }

        private void DeleteImage(string? imagePath)
        {
            // Başlangıç (seed) görselleri silinmez
            if (string.IsNullOrEmpty(imagePath) || imagePath.Contains("/seed-")) return;
            var fullPath = Path.Combine(_env.WebRootPath, imagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
    }
}
