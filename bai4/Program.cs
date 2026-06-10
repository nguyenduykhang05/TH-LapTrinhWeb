using bai4.Models;
using bai4.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddDefaultTokenProviders()
    .AddDefaultUI()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddRazorPages();

builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

app.UseSession();

// Configure the HTTP request pipeline.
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

app.MapRazorPages();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    if (!await roleManager.RoleExistsAsync(SD.Role_Admin))
    {
        await roleManager.CreateAsync(new IdentityRole(SD.Role_Admin));
    }
    if (!await roleManager.RoleExistsAsync(SD.Role_Customer))
    {
        await roleManager.CreateAsync(new IdentityRole(SD.Role_Customer));
    }

    var admin = await userManager.FindByEmailAsync("admin@example.com");
    if (admin == null)
    {
        admin = new ApplicationUser { UserName = "admin@example.com", Email = "admin@example.com", FullName = "Admin Account" };
        var result = await userManager.CreateAsync(admin, "Admin@123");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, SD.Role_Admin);
        }
    }
    
    var user = await userManager.FindByEmailAsync("user@example.com");
    if (user == null)
    {
        user = new ApplicationUser { UserName = "user@example.com", Email = "user@example.com", FullName = "Customer Account" };
        var result = await userManager.CreateAsync(user, "User@123");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, SD.Role_Customer);
        }
    }

    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (!context.Categories.Any())
    {
        var laptopCategory = new Category { Name = "Laptop" };
        var phoneCategory = new Category { Name = "Điện thoại" };
        context.Categories.AddRange(laptopCategory, phoneCategory);
        context.SaveChanges();

        var p1 = new Product { Name = "MacBook Pro 14", Price = 45000000, Description = "Chip M3 Pro mạnh mẽ", CategoryId = laptopCategory.Id, ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?auto=format&fit=crop&w=800&q=80" };
        var p2 = new Product { Name = "iPhone 15 Pro Max", Price = 30000000, Description = "Titanium cao cấp", CategoryId = phoneCategory.Id, ImageUrl = "https://images.unsplash.com/photo-1510557880182-3d4d3cba35a5?auto=format&fit=crop&w=800&q=80" };
        var p3 = new Product { Name = "Samsung Galaxy S24 Ultra", Price = 28000000, Description = "AI đỉnh cao", CategoryId = phoneCategory.Id, ImageUrl = "https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?auto=format&fit=crop&w=800&q=80" };
        context.Products.AddRange(p1, p2, p3);
        context.SaveChanges();

        if (user != null)
        {
            var dummyOrder = new Order {
                UserId = user.Id,
                OrderDate = DateTime.Now,
                ShippingAddress = "123 Đường ABC, Quận 1, TP.HCM",
                Notes = "Giao hàng giờ hành chính",
                TotalPrice = p1.Price + p2.Price,
                OrderDetails = new List<OrderDetail> {
                    new OrderDetail { ProductId = p1.Id, Quantity = 1, Price = p1.Price },
                    new OrderDetail { ProductId = p2.Id, Quantity = 1, Price = p2.Price }
                }
            };
            context.Orders.Add(dummyOrder);
            context.SaveChanges();
        }
    }
}

app.Run();
