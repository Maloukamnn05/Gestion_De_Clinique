using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.ViewComponents;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ClinicDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ClinicDatabase")));

builder.Services
    .AddIdentity<ClinicUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 10;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.User.RequireUniqueEmail = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<ClinicDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddScoped<IUserClaimsPrincipalFactory<ClinicUser>, ClinicClaimsPrincipalFactory>();
builder.Services.AddScoped<NotificationsViewComponent>();
builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.Zero);

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
});

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated == true)
    {
        var manager = context.RequestServices.GetRequiredService<UserManager<ClinicUser>>();
        var user = await manager.GetUserAsync(context.User);
        if (user is null || !ClinicRoles.HasSingleRole(await manager.GetRolesAsync(user)) || await manager.IsLockedOutAsync(user))
        {
            await context.RequestServices.GetRequiredService<SignInManager<ClinicUser>>().SignOutAsync();
            context.User = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity());
        }
    }
    var mustChangePassword = context.User.HasClaim("MustChangePassword", "true");
    var isAllowedPasswordRoute = context.Request.Path.StartsWithSegments("/Account/ChangePassword")
        || context.Request.Path.StartsWithSegments("/Account/Logout");
    if (context.User.Identity?.IsAuthenticated == true && mustChangePassword && !isAllowedPasswordRoute)
    {
        context.Response.Redirect("/Account/ChangePassword");
        return;
    }
    await next();
});
app.UseAuthorization();

await IdentityInitializer.InitializeAsync(app.Services, app.Configuration);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
