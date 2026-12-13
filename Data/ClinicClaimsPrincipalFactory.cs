using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Gestion_De_Clinique.Data;

public sealed class ClinicClaimsPrincipalFactory(
    UserManager<ClinicUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IOptions<IdentityOptions> optionsAccessor)
    : UserClaimsPrincipalFactory<ClinicUser, IdentityRole>(userManager, roleManager, optionsAccessor)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ClinicUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim("MustChangePassword", user.MustChangePassword ? "true" : "false"));
        identity.AddClaim(new Claim("DisplayName", user.DisplayName));
        return identity;
    }
}
