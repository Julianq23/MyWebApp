using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyWebApp.Data;

var builder = WebApplication.CreateBuilder(args);

// --------------------
// 1️⃣ Registrar servicios
// --------------------

// Razor Pages
builder.Services.AddRazorPages();

// DbContext con SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// --------------------
// 2️⃣ Construir la app
// --------------------
var app = builder.Build();

// --------------------
// 3️⃣ Middleware
// --------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Identity
app.UseAuthentication();
app.UseAuthorization();

// Mapear Razor Pages
app.MapRazorPages();

app.Run();
