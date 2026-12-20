using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortali.Helpers;
using UrunSatisPortali.Models.Entities;
using UrunSatisPortali.Models.ViewModels;
using UrunSatisPortali.Services;

namespace UrunSatisPortali.Controllers
{
    // Üyelik işlemleri ASP.NET Identity ile yapılır:
    //  UserManager   -> kullanıcı oluşturma, parola, rol işlemleri
    //  SignInManager -> giriş / çıkış (Identity'nin cookie'sini yazar)
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly NotificationService _notificationService;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
                                 NotificationService notificationService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _notificationService = notificationService;
        }

        // ---------------- Giriş ----------------

        public IActionResult Login(string? returnUrl)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (user == null)
            {
                ModelState.AddModelError("", "E-posta veya parola hatalı!");
                return View(model);
            }
            if (!user.IsActive)
            {
                ModelState.AddModelError("", "Hesabınız pasif durumdadır. Lütfen yönetici ile iletişime geçiniz.");
                return View(model);
            }

            // lockoutOnFailure: true -> 5 hatalı denemede hesap 5 dk kilitlenir
            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Çok fazla hatalı deneme yaptınız. Hesabınız 5 dakika kilitlendi.");
                return View(model);
            }
            if (!result.Succeeded)
            {
                var left = 5 - await _userManager.GetAccessFailedCountAsync(user);
                ModelState.AddModelError("", $"E-posta veya parola hatalı! (Kalan deneme hakkı: {left})");
                return View(model);
            }

            TempData["Success"] = $"Hoş geldiniz, {user.FullName}!";

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            if (await _userManager.IsInRoleAsync(user, RoleNames.Admin) || await _userManager.IsInRoleAsync(user, RoleNames.Personel))
                return RedirectToAction("Index", "Home", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        // ---------------- Kayıt ----------------

        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new AppUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                FullName = model.FullName.Trim(),
                PhoneNumber = model.Phone,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }

            // Yeni üyeye varsayılan olarak "Uye" rolü verilir
            await _userManager.AddToRoleAsync(user, RoleNames.Uye);
            await _signInManager.SignInAsync(user, isPersistent: false);

            // SignalR: yönetim paneline canlı bildirim
            await _notificationService.NotifyManagersAsync("user", "Yeni üye", $"{user.FullName} siteye üye oldu.",
                Url.Action("Index", "User", new { area = "Admin" }));
            await _notificationService.RefreshDashboardAsync();

            TempData["Success"] = "Kaydınız başarıyla oluşturuldu. Hoş geldiniz!";
            return RedirectToAction("Index", "Home");
        }

        // ---------------- Çıkış ----------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["Success"] = "Oturumunuz kapatıldı.";
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        // ---------------- Profil ----------------

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var model = new ProfileViewModel
            {
                Email = user.Email,
                FullName = user.FullName,
                Phone = user.PhoneNumber,
                Address = user.Address
            };
            ViewBag.Roles = await _userManager.GetRolesAsync(user);
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            if (!ModelState.IsValid)
            {
                model.Email = user.Email;
                ViewBag.Roles = await _userManager.GetRolesAsync(user);
                return View(model);
            }

            user.FullName = model.FullName.Trim();
            user.PhoneNumber = model.Phone;
            user.Address = model.Address;
            await _userManager.UpdateAsync(user);

            // Cookie'deki Ad Soyad bilgisini yenile
            await _signInManager.RefreshSignInAsync(user);
            TempData["Success"] = "Profil bilgileriniz güncellendi.";
            return RedirectToAction("Profile");
        }

        // ---------------- Parola değiştir ----------------

        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }

            await _signInManager.RefreshSignInAsync(user);
            TempData["Success"] = "Parolanız değiştirildi.";
            return RedirectToAction("Profile");
        }
    }
}
