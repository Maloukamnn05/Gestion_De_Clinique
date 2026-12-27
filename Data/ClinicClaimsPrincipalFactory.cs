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
        foreach (var claim in identity.FindAll(identity.RoleClaimType).ToList()) identity.RemoveClaim(claim);
        var roles = await userManager.GetRolesAsync(user);
        if (ClinicRoles.HasSingleRole(roles)) identity.AddClaim(new Claim(identity.RoleClaimType, roles.Single()));
        identity.AddClaim(new Claim("MustChangePassword", user.MustChangePassword ? "true" : "false"));
        identity.AddClaim(new Claim("DisplayName", user.DisplayName));
        return identity;
    }
}
