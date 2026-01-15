using Ecommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Ecommerce.API.Services; // Servislerin olduğu namespace

var builder = WebApplication.CreateBuilder(args);

// 1. MVC ve Session Desteğini Ekle
builder.Services.AddControllersWithViews();
builder.Services.AddSession(); // <--- YENİ: Token'ı tutmak için şart!
builder.Services.AddHttpContextAccessor(); // Session'a her yerden erişmek için

// 2. Servisleri Tanıt (Dependency Injection)
// ---------------------------------------------------------
// A. Node.js Auth Servisi (HttpClient ile)
builder.Services.AddHttpClient<IAuthService, AuthService>();

// B. AI Servisi (HttpClient ile)
builder.Services.AddHttpClient<IAIService, AIService>();

// C. MongoDB Sepet Servisi
builder.Services.AddScoped<IBasketService, BasketService>();

// D. MongoDB Log Servisi (YENİ)
builder.Services.AddScoped<ILogService, LogService>();

// 3. PostgreSQL Veritabanı Bağlantısı
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("Ecommerce.Infrastructure")
    ));

var app = builder.Build();

// 4. Hata Yönetimi ve Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 5. Oturum ve Yetkilendirme Sırası (ÇOK ÖNEMLİ)
app.UseSession(); // <--- YENİ: Routing'den sonra, Auth'dan önce gelmeli
app.UseAuthorization(); // Bu proje için şu an pasif ama dursun

// 6. Rota Ayarı
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();