using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using UrunSatisPortali.Models.Entities;

namespace UrunSatisPortali.Helpers
{
    // Oturum açıldığında cookie'ye kullanıcının Ad Soyad bilgisini de ekler.
    // Böylece her sayfada veritabanına gitmeden ismi gösterebiliriz.
    public class AppClaimsPrincipalFactory : UserClaimsPrincipalFactory<AppUser, AppRole>
    {
        public AppClaimsPrincipalFactory(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager,
                                         IOptions<IdentityOptions> options)
            : base(userManager, roleManager, options)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            identity.AddClaim(new Claim("FullName", user.FullName ?? user.UserName ?? ""));
            return identity;
        }
    }
}
