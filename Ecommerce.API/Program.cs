using Ecommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. MVC ve View Desteğini Ekle (Eskiden sadece AddControllers vardı)
builder.Services.AddControllersWithViews();
// AI Servisini ve HTTP istemcisini sisteme tanıtıyoruz
builder.Services.AddHttpClient<Ecommerce.API.Services.IAIService, Ecommerce.API.Services.AIService>();

// 2. Veritabanı Bağlantısı
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("Ecommerce.Infrastructure")
    ));
builder.Services.AddScoped<Ecommerce.API.Services.IBasketService, Ecommerce.API.Services.BasketService>();
var app = builder.Build();

// 3. Hata Yönetimi
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // CSS ve Resimlerin çalışması için şart

app.UseRouting();

app.UseAuthorization();

// 4. Rota Ayarı (Ana sayfa Home/Index olsun)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();