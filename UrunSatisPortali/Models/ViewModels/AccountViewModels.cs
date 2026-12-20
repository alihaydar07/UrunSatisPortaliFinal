using System.ComponentModel.DataAnnotations;

namespace UrunSatisPortali.Models.ViewModels
{
    public class LoginViewModel
    {
        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola Giriniz!")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Beni Hatırla")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public class RegisterViewModel
    {
        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad Soyad Giriniz!")]
        [StringLength(100, ErrorMessage = "Ad Soyad en fazla 100 karakter olmalıdır!")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Telefon")]
        [Phone(ErrorMessage = "Geçerli bir telefon giriniz!")]
        public string? Phone { get; set; }

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola Giriniz!")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Parola Tekrar")]
        [Required(ErrorMessage = "Parolayı Tekrar Giriniz!")]
        [Compare("Password", ErrorMessage = "Parolalar uyuşmuyor!")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class ProfileViewModel
    {
        [Display(Name = "E-posta")]
        public string? Email { get; set; }

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad Soyad Giriniz!")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Telefon")]
        [Phone(ErrorMessage = "Geçerli bir telefon giriniz!")]
        public string? Phone { get; set; }

        [Display(Name = "Adres")]
        [StringLength(500)]
        public string? Address { get; set; }
    }

    public class ChangePasswordViewModel
    {
        [Display(Name = "Mevcut Parola")]
        [Required(ErrorMessage = "Mevcut parolanızı giriniz!")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Display(Name = "Yeni Parola")]
        [Required(ErrorMessage = "Yeni parola giriniz!")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Display(Name = "Yeni Parola Tekrar")]
        [Required(ErrorMessage = "Yeni parolayı tekrar giriniz!")]
        [Compare("NewPassword", ErrorMessage = "Parolalar uyuşmuyor!")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    // Admin: kullanıcı listesinde bir satır
    public class UserListItemViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public bool IsActive { get; set; }
        public bool IsLockedOut { get; set; }
        public DateTime CreatedDate { get; set; }
        public int OrderCount { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
    }

    // Admin: rol seçimi için checkbox
    public class RoleCheckboxViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool Selected { get; set; }
    }

    // Admin: kullanıcı ekleme / düzenleme formu
    public class UserFormViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad Soyad Giriniz!")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Telefon")]
        public string? Phone { get; set; }

        [Display(Name = "Adres")]
        public string? Address { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        // Eklerken zorunlu, düzenlerken boş bırakılırsa değişmez (controller'da kontrol edilir)
        [Display(Name = "Parola")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Display(Name = "Roller")]
        public List<RoleCheckboxViewModel> Roles { get; set; } = new();
    }

    // Admin: rol ekleme / düzenleme formu
    public class RoleViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Rol Adı")]
        [Required(ErrorMessage = "Rol Adı Giriniz!")]
        [StringLength(50, ErrorMessage = "Rol adı en fazla 50 karakter olmalıdır!")]
        [RegularExpression(@"^[a-zA-ZçÇğĞıİöÖşŞüÜ0-9_]+$", ErrorMessage = "Rol adında boşluk ve özel karakter kullanmayınız!")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        [StringLength(250)]
        public string? Description { get; set; }

        public bool IsSystemRole { get; set; }
    }

    // Admin: rol listesinde bir satır
    public class RoleListItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int UserCount { get; set; }
        public bool IsSystemRole { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
