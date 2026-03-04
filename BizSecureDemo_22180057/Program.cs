using BizSecureDemo_22180057.Data;

using BizSecureDemo_22180057.Models;

using Microsoft.AspNetCore.Authentication.Cookies;

using Microsoft.AspNetCore.Identity;

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;


var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllersWithViews();



builder.Services.AddDbContext<AppDbContext>(opt =>

    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));



builder.Services.AddSingleton<PasswordHasher<AppUser>>();



builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)

    .AddCookie(o =>

    {

        o.LoginPath = "/Account/Login";

        o.LogoutPath = "/Account/Logout";

        o.Cookie.HttpOnly = true;

        o.Cookie.SameSite = SameSiteMode.Lax;

        o.ExpireTimeSpan = TimeSpan.FromMinutes(30);

    });



builder.Services.AddAuthorization();

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("login", o =>
    {
        o.PermitLimit = 5; // Позволяваме 5 опита
        o.Window = TimeSpan.FromMinutes(1); // За 1 минута
        o.QueueLimit = 0;
    });
});
var app = builder.Build();

// създаваме DB автоматично (без миграции) 

using (var scope = app.Services.CreateScope())

{

    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.EnsureCreated();

}



app.UseStaticFiles();

app.UseRouting();
app.UseRateLimiter();



app.UseAuthentication();

app.UseAuthorization();



app.MapControllerRoute(

    name: "default",

    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();