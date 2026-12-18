using Microsoft.EntityFrameworkCore;
using ShoppingWeb.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Chỉ chạy khi có biến InitDb=true (dùng trong Docker Compose)
if (app.Configuration.GetValue<bool>("InitDb"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ShoppingDbContext>();
    for (var i = 0; i < 30; i++)          // chờ SQL Server khởi động
    {
        try
        {
            db.Database.EnsureCreated();
            if (!db.DanhMucs.Any())
            {
                db.DanhMucs.AddRange(
                    new ShoppingWeb.Models.DanhMuc { Ma = "DM01", Ten = "Điện thoại" },
                    new ShoppingWeb.Models.DanhMuc { Ma = "DM02", Ten = "Laptop" },
                    new ShoppingWeb.Models.DanhMuc { Ma = "DM03", Ten = "Phụ kiện" });
                db.SaveChanges();
                db.SanPhams.AddRange(
                    new ShoppingWeb.Models.SanPham { Ma = "SP01", Ten = "iPhone 15 Pro Max", Gia = 34990000, DanhMucMa = "DM01" },
                    new ShoppingWeb.Models.SanPham { Ma = "SP02", Ten = "MacBook Pro M3", Gia = 49990000, DanhMucMa = "DM02" },
                    new ShoppingWeb.Models.SanPham { Ma = "SP03", Ten = "Chuột Logitech MX3", Gia = 2490000, DanhMucMa = "DM03" });
                db.SaveChanges();
            }
            break;
        }
        catch { Thread.Sleep(2000); }
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
