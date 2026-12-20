using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace UrunSatisPortali.Models.Entities
{
    // ASP.NET Identity rol tablosu (AspNetRoles)
    public class AppRole : IdentityRole<int>
    {
        public AppRole() { }

        public AppRole(string roleName) : base(roleName) { }

        [Display(Name = "Açıklama")]
        [StringLength(250)]
        public string? Description { get; set; }

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
