using Microsoft.EntityFrameworkCore;
using Travel_Agency_backend.Data;
using Travel_Agency_backend.Repositories;
using Travel_Agency_backend.Repositories.IRepositories;
using Travel_Agency_backend.Services;
using Travel_Agency_backend.Services.IServices;

var builder = WebApplication.CreateBuilder(args);

// 1. Adaugă serviciile de bază (Controllers & Views)
builder.Services.AddControllersWithViews();

// 2. Configurare Bază de Date
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. CONFIGURARE SESIUNE (Rezolvă eroarea de la builder.Build())
builder.Services.AddHttpContextAccessor(); // Permite accesul la HttpContext în Views/Services
builder.Services.AddDistributedMemoryCache(); // Necesar pentru Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Sesiunea expiră după 30 min de inactivitate
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 4. Repositories (Înregistrare DI)
builder.Services.AddScoped<IDestinationRepository, DestinationRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// 5. Services (Înregistrare DI)
builder.Services.AddScoped<IDestinationService, DestinationService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

// 6. Configurare Pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// IMPORTANT: Ordinea acestora este critică!
app.UseStaticFiles(); // Servește site.css, imagini etc.

// ACTIVEAZĂ SESIUNEA ÎNAINTE DE ROUTING
app.UseSession();

app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();