using DoAnNhom_8.Data;
using DoAnNhom_8.Models;
using DoAnNhom_8.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.IsEssential = true;
});
builder.Services.AddAuthentication().AddGoogle(googleOptions =>
{
    googleOptions.ClientId = configuration["Authentication:Google:ClientId"];
    googleOptions.ClientSecret = configuration["Authentication:Google:ClientSecret"];
});
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddScoped<IDiscountCodeRepository, DiscountCodeRepository>();
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
        .AddDefaultTokenProviders()
        .AddDefaultUI()
        .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddOptions();
var mailsettings = builder.Configuration.GetSection("MailSettings");
builder.Services.Configure<MailSettings>(mailsettings);
builder.Services.AddSingleton<IEmailSender, SendMailService>();
builder.Services.Configure<IdentityOptions>(options =>
{
    // Đơn giản hóa: bỏ lockout
    options.Lockout.AllowedForNewUsers = false;
    
    // Bỏ yêu cầu xác nhận email
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;
    
    // Đơn giản hóa password requirements
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 0;
});

//builder.Services.AddSingleton<INavigationService,NavigationService>();
builder.Services.AddControllersWithViews();

var app = builder.Build();
app.UseSession();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Seed Admin User
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        
        // Tạo roles nếu chưa có
        if (!await roleManager.RoleExistsAsync(SD.Role_Admin))
        {
            await roleManager.CreateAsync(new IdentityRole(SD.Role_Admin));
        }
        if (!await roleManager.RoleExistsAsync(SD.Role_Customer))
        {
            await roleManager.CreateAsync(new IdentityRole(SD.Role_Customer));
        }
        if (!await roleManager.RoleExistsAsync(SD.Role_Staff))
        {
            await roleManager.CreateAsync(new IdentityRole(SD.Role_Staff));
        }
        
        // Tạo admin user nếu chưa có
        var adminUser = await userManager.FindByNameAsync("admin1");
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = "admin1",
                Email = "admin1@gmail.com",
                EmailConfirmed = true,
                Fullname = "Administrator"
            };
            
            var result = await userManager.CreateAsync(adminUser, "admin123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, SD.Role_Admin);
                Console.WriteLine("Admin user created successfully!");
            }
            else
            {
                Console.WriteLine("Failed to create admin user:");
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"- {error.Description}");
                }
            }
        }

        // Tạo staff user nếu chưa có
        var staffUser = await userManager.FindByNameAsync("staff1");
        if (staffUser == null)
        {
            staffUser = new ApplicationUser
            {
                UserName = "staff1",
                Email = "staff1@gmail.com",
                EmailConfirmed = true,
                Fullname = "Staff Member"
            };
            
            var result = await userManager.CreateAsync(staffUser, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(staffUser, SD.Role_Staff);
                Console.WriteLine("Staff user created successfully!");
            }
            else
            {
                Console.WriteLine("Failed to create staff user:");
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"- {error.Description}");
                }
            }
        }

        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        SeedData.SeedingData(dbContext);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

app.MapRazorPages();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Product}/{action=Index}/{id?}"
);
app.MapControllerRoute(
    name: "category",
    pattern: "danh-muc/{Slug?}",
    defaults: new { controller = "Category", action = "Index" });
app.MapControllerRoute(
    name: "brand",
    pattern: "thuong-hieu/{Slug?}",
    defaults: new { controller = "Brand", action = "Index" });
app.MapControllerRoute(
    name: "product-details",
    pattern: "san-pham/{slug}",
    defaults: new { controller = "Product", action = "Details" });
app.MapControllerRoute(
    name: "product",
    pattern: "san-pham",
    defaults: new { controller = "Product", action = "Index" });
app.MapControllerRoute(
    name: "product-index-alt",
    pattern: "Product/Index",
    defaults: new { controller = "Product", action = "Index" });
app.MapControllerRoute(
    name: "blog",
    pattern: "blog",
    defaults: new { controller = "Pages", action = "Blog" });
app.MapControllerRoute(
    name: "holiday",
    pattern: "khuyen-mai-mua-he",
    defaults: new { controller = "Pages", action = "Holiday" });
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();
