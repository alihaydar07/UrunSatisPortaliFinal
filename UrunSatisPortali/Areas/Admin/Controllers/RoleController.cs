using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models.Entities;
using UrunSatisPortali.Models.ViewModels;

namespace UrunSatisPortali.Areas.Admin.Controllers
{
    // Rol (yetki) yönetimi: RoleManager ile AspNetRoles tablosu üzerinde CRUD
    [Area("Admin")]
    [Authorize(Roles = RoleNames.Admin)]
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;

        public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.OrderBy(r => r.Id).ToListAsync();
            var model = new List<RoleListItemViewModel>();
            foreach (var role in roles)
            {
                model.Add(new RoleListItemViewModel
                {
                    Id = role.Id,
                    Name = role.Name!,
                    Description = role.Description,
                    CreatedDate = role.CreatedDate,
                    IsSystemRole = RoleNames.SystemRoles.Contains(role.Name),
                    UserCount = (await _userManager.GetUsersInRoleAsync(role.Name!)).Count
                });
            }
            return View(model);
        }

        public IActionResult Add()
        {
            return View(new RoleViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(RoleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _roleManager.CreateAsync(new AppRole(model.Name.Trim()) { Description = model.Description });
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }

            TempData["Success"] = $"'{model.Name}' rolü eklendi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role == null) return NotFound();

            return View(new RoleViewModel
            {
                Id = role.Id,
                Name = role.Name!,
                Description = role.Description,
                IsSystemRole = RoleNames.SystemRoles.Contains(role.Name)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(RoleViewModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id.ToString());
            if (role == null) return NotFound();

            var isSystem = RoleNames.SystemRoles.Contains(role.Name);
            model.IsSystemRole = isSystem;

            // Sistem rollerinin adı değiştirilemez (kod içinde bu isimler kullanılıyor)
            if (isSystem && model.Name != role.Name)
                ModelState.AddModelError(nameof(model.Name), "Sistem rollerinin adı değiştirilemez, sadece açıklaması düzenlenebilir.");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            role.Name = model.Name.Trim();
            role.Description = model.Description;
            var result = await _roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }

            TempData["Success"] = "Rol güncellendi.";
            return RedirectToAction("Index");
        }

        // ---------- AJAX ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role == null)
                return Json(new { success = false, message = "Rol bulunamadı." });

            if (RoleNames.SystemRoles.Contains(role.Name))
                return Json(new { success = false, message = "Sistem rolleri (Admin, Personel, Uye) silinemez." });

            var userCount = (await _userManager.GetUsersInRoleAsync(role.Name!)).Count;
            if (userCount > 0)
                return Json(new { success = false, message = $"Bu rolde {userCount} kullanıcı var. Önce kullanıcıların rolünü değiştirin." });

            var result = await _roleManager.DeleteAsync(role);
            if (!result.Succeeded)
                return Json(new { success = false, message = string.Join(", ", result.Errors.Select(e => e.Description)) });

            return Json(new { success = true, message = $"'{role.Name}' rolü silindi." });
        }
    }
}
