using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;
using QuanLy.Services;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Đăng ký Identity
builder.Services.AddIdentity<NguoiDung, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Đăng ký cấu hình OpenAIOptions từ appsettings.json
builder.Services.Configure<OpenAIOptions>(builder.Configuration.GetSection("OpenAI"));

// Đăng ký HttpClient với cấu hình cho OpenAI
builder.Services.AddHttpClient("OpenAI", client =>
{
    client.BaseAddress = new Uri("https://api.openai.com");
    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", builder.Configuration["OpenAI:ApiKey"]);
    client.Timeout = TimeSpan.FromSeconds(60);
});

// Đăng ký các service với Interface (Scoped là phù hợp)
builder.Services.AddScoped<IOpenAIService, OpenAIService>();
builder.Services.AddScoped<IDocumentReaderService, DocumentReaderService>();

// Thêm MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Seed dữ liệu mặc định (Role, Admin, etc.)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbInitializer.SeedRolesAndAdminAsync(services);
}

// Cấu hình HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
