using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortali.Models.Entities;
using UrunSatisPortali.Repositories;

namespace UrunSatisPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleNames.Yonetim)]
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;

        public CategoryController(CategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public IActionResult Index()
        {
            var categories = _categoryRepository.GetListWithProducts();
            return View(categories);
        }

        public IActionResult Add()
        {
            return View(new Category());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Category model)
        {
            if (_categoryRepository.NameExists(model.Name?.Trim() ?? ""))
            {
                ModelState.AddModelError(nameof(model.Name), "Bu isimde bir kategori zaten var!");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.Name = model.Name.Trim();
            _categoryRepository.Add(model);
            TempData["Success"] = "Kategori eklendi.";
            return RedirectToAction("Index");
        }

        public IActionResult Update(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(Category model)
        {
            if (_categoryRepository.NameExists(model.Name?.Trim() ?? "", model.Id))
            {
                ModelState.AddModelError(nameof(model.Name), "Bu isimde bir kategori zaten var!");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var category = _categoryRepository.GetById(model.Id);
            if (category == null) return NotFound();

            category.Name = model.Name.Trim();
            category.Description = model.Description;
            category.Icon = model.Icon;
            category.IsActive = model.IsActive;
            _categoryRepository.Update(category);

            TempData["Success"] = "Kategori güncellendi.";
            return RedirectToAction("Index");
        }

        // ---------- AJAX ----------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
                return Json(new { success = false, message = "Kategori bulunamadı." });

            if (_categoryRepository.HasProducts(id))
                return Json(new { success = false, message = "Bu kategoriye ait ürünler var. Önce ürünleri silin veya başka kategoriye taşıyın." });

            _categoryRepository.Delete(category);
            return Json(new { success = true, message = $"'{category.Name}' kategorisi silindi." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
                return Json(new { success = false, message = "Kategori bulunamadı." });

            category.IsActive = !category.IsActive;
            _categoryRepository.Update(category);
            return Json(new
            {
                success = true,
                isActive = category.IsActive,
                message = category.IsActive ? "Kategori aktif edildi." : "Kategori pasif edildi."
            });
        }
    }
}
