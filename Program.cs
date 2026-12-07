using GBC_Travel.Data;
using GBC_Travel.Middleware;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();   // the default Identity UI (Login, Register, Logout) uses Razor Pages

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ASP.NET Core Identity with roles (Admin, Traveller)
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;   // email confirmation is not required in Assignment 2
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

// Apply pending EF Core migrations (creates the database + seed data), then seed roles and the Admin account.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
    await IdentitySeeder.SeedAsync(scope.ServiceProvider);
}

// Friendly error pages that use the shared layout
app.UseExceptionHandler("/Home/Error");                                   // unhandled exceptions -> 500 page
app.UseStatusCodePagesWithReExecute("/Home/HttpStatus", "?code={0}");     // 404 etc. -> custom pages
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseMiddleware<RequestLoggingMiddleware>();   // custom middleware: logs every request

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// {id:int?} is the route constraint: /Hotels/Details/abc does not match any route -> 404 page
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id:int?}");

app.MapRazorPages();

app.Run();
