using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Helpers;
using UrunSatisPortali.Models.Entities;
using UrunSatisPortali.Models.ViewModels;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.Services;

namespace UrunSatisPortali.Areas.Admin.Controllers
{
    // Kullanıcı yönetimi sadece Admin rolüne açıktır (Personel göremez)
    [Area("Admin")]
    [Authorize(Roles = RoleNames.Admin)]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly OrderRepository _orderRepository;
        private readonly NotificationService _notificationService;

        public UserController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager,
                              OrderRepository orderRepository, NotificationService notificationService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _orderRepository = orderRepository;
            _notificationService = notificationService;
        }

        // role: belirli bir roldeki kullanıcıları filtreler
        public async Task<IActionResult> Index(string? role)
        {
            var users = string.IsNullOrEmpty(role)
                ? await _userManager.Users.OrderByDescending(u => u.Id).ToListAsync()
                : (await _userManager.GetUsersInRoleAsync(role)).OrderByDescending(u => u.Id).ToList();

            var model = new List<UserListItemViewModel>();
            foreach (var user in users)
            {
                model.Add(new UserListItemViewModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? "",
                    Phone = user.PhoneNumber,
                    IsActive = user.IsActive,
                    IsLockedOut = await _userManager.IsLockedOutAsync(user),
                    CreatedDate = user.CreatedDate,
                    OrderCount = _orderRepository.Count(o => o.AppUserId == user.Id),
                    Roles = await _userManager.GetRolesAsync(user)
                });
            }

            ViewBag.Role = role;
            ViewBag.AllRoles = await _roleManager.Roles.OrderBy(r => r.Name).Select(r => r.Name!).ToListAsync();
            return View(model);
        }

        // ---------------- Ekle ----------------

        public async Task<IActionResult> Add()
        {
            var model = new UserFormViewModel { Roles = await GetRoleCheckboxes(new List<string> { RoleNames.Uye }) };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(UserFormViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Password))
                ModelState.AddModelError(nameof(model.Password), "Yeni kullanıcı için parola zorunludur!");

            if (!model.Roles.Any(r => r.Selected))
                ModelState.AddModelError("", "En az bir rol seçmelisiniz!");

            if (!ModelState.IsValid)
            {
                model.Roles = await GetRoleCheckboxes(model.Roles.Where(r => r.Selected).Select(r => r.Name).ToList());
                return View(model);
            }

            var user = new AppUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                EmailConfirmed = true,
                FullName = model.FullName.Trim(),
                PhoneNumber = model.Phone,
                Address = model.Address,
                IsActive = model.IsActive,
                CreatedDate = DateTime.Now
            };

            var result = await _userManager.CreateAsync(user, model.Password!);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                model.Roles = await GetRoleCheckboxes(model.Roles.Where(r => r.Selected).Select(r => r.Name).ToList());
                return View(model);
            }

            await _userManager.AddToRolesAsync(user, model.Roles.Where(r => r.Selected).Select(r => r.Name));
            await _notificationService.RefreshDashboardAsync();

            TempData["Success"] = $"{user.FullName} kullanıcısı oluşturuldu.";
            return RedirectToAction("Index");
        }

        // ---------------- Düzenle (rol atama dahil) ----------------

        public async Task<IActionResult> Update(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound();

            var model = new UserFormViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? "",
                Phone = user.PhoneNumber,
                Address = user.Address,
                IsActive = user.IsActive,
                Roles = await GetRoleCheckboxes(await _userManager.GetRolesAsync(user))
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UserFormViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null) return NotFound();

            var selectedRoles = model.Roles.Where(r => r.Selected).Select(r => r.Name).ToList();
            var isSelf = user.Id == User.GetUserId();

            if (!selectedRoles.Any())
                ModelState.AddModelError("", "En az bir rol seçmelisiniz!");

            // Yönetici kendi Admin yetkisini kaldıramaz / kendini pasif yapamaz
            if (isSelf && (!selectedRoles.Contains(RoleNames.Admin) || !model.IsActive))
                ModelState.AddModelError("", "Kendi yönetici yetkinizi kaldıramaz veya hesabınızı pasif yapamazsınız.");

            if (!ModelState.IsValid)
            {
                model.Roles = await GetRoleCheckboxes(selectedRoles);
                return View(model);
            }

            user.FullName = model.FullName.Trim();
            user.Email = model.Email.Trim();
            user.UserName = model.Email.Trim();
            user.PhoneNumber = model.Phone;
            user.Address = model.Address;
            user.IsActive = model.IsActive;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded && !string.IsNullOrWhiteSpace(model.Password))
            {
                // Yönetici parolayı sıfırlıyor (mevcut parolayı bilmeden)
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                result = await _userManager.ResetPasswordAsync(user, token, model.Password);
            }
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                model.Roles = await GetRoleCheckboxes(selectedRoles);
                return View(model);
            }

            // ---- Rol ataması: eklenen ve çıkarılan rolleri bul ----
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles.Except(selectedRoles));
            await _userManager.AddToRolesAsync(user, selectedRoles.Except(currentRoles));

            // Kullanıcının açık oturumu en geç 1 dakika içinde sonlanır, tekrar girişte yeni rolleriyle girer
            // (kendi hesabımızda yaparsak kendimizi oturumdan atardık)
            if (!isSelf)
            {
                await _userManager.UpdateSecurityStampAsync(user);
            }

            TempData["Success"] = "Kullanıcı güncellendi.";
            return RedirectToAction("Index");
        }

        // ---------------- AJAX ----------------

        // Aktif / Pasif
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            if (id == User.GetUserId())
                return Json(new { success = false, message = "Kendi hesabınızı pasif yapamazsınız." });

            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                return Json(new { success = false, message = "Kullanıcı bulunamadı." });

            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);
            // Pasif yapılan kullanıcının açık oturumu en geç 1 dakikada sonlanır
            await _userManager.UpdateSecurityStampAsync(user);

            return Json(new
            {
                success = true,
                isActive = user.IsActive,
                message = user.IsActive ? $"{user.FullName} aktif edildi." : $"{user.FullName} pasif edildi."
            });
        }

        // Kilitli hesabın kilidini aç
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unlock(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                return Json(new { success = false, message = "Kullanıcı bulunamadı." });

            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);
            return Json(new { success = true, message = $"{user.FullName} hesabının kilidi açıldı." });
        }

        // Sil (siparişi olan kullanıcı silinemez)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == User.GetUserId())
                return Json(new { success = false, message = "Kendi hesabınızı silemezsiniz." });

            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                return Json(new { success = false, message = "Kullanıcı bulunamadı." });

            if (_orderRepository.Any(o => o.AppUserId == id))
                return Json(new { success = false, message = "Bu kullanıcının siparişleri olduğu için silinemez. Pasif yapabilirsiniz." });

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                return Json(new { success = false, message = string.Join(", ", result.Errors.Select(e => e.Description)) });

            await _notificationService.RefreshDashboardAsync();
            return Json(new { success = true, message = $"{user.FullName} silindi." });
        }

        // Tüm rolleri checkbox listesi olarak hazırlar
        private async Task<List<RoleCheckboxViewModel>> GetRoleCheckboxes(IEnumerable<string> selected)
        {
            var roles = await _roleManager.Roles.OrderBy(r => r.Id).ToListAsync();
            return roles.Select(r => new RoleCheckboxViewModel
            {
                Name = r.Name!,
                Description = r.Description,
                Selected = selected.Contains(r.Name!)
            }).ToList();
        }
    }
}
