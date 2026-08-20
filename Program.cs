using FootballFieldBooking_New.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FootballFieldBooking_New.Services;
using System.Text;

// ✅ Set UTF-8 encoding globally
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = WebApplication.CreateBuilder(args);

// ✅ Configure Kestrel to use UTF-8
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.AddServerHeader = false;
});

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// ===== FIX 1: Thêm AddRoles và đổi RequireConfirmedAccount = false =====
builder.Services.AddDefaultIdentity<IdentityUser>(options => {
    options.SignIn.RequireConfirmedAccount = false; // ← ĐỔI true thành false

    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>() // ← THÊM dòng này để support Roles
.AddEntityFrameworkStores<ApplicationDbContext>();

// ✅ Configure Controllers with Views
builder.Services.AddControllersWithViews();

builder.Services.AddRazorPages();

// Email Service Configuration
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings")
);
builder.Services.AddScoped<IEmailService, EmailService>();

var app = builder.Build();

// ===== ✅ SEED DATA WITH PROPER INITIALIZATION =====
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    
    try
    {
        logger.LogInformation("🌱 Starting to seed database...");
        
        // ✅ Call SeedData.InitializeAsync (matching the method name in SeedData.cs)
        await SeedData.InitializeAsync(services);
        
        logger.LogInformation("✅ Database seeded successfully!");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "❌ An error occurred while seeding the database: {Message}", ex.Message);
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// ✅ Configure static files with UTF-8
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        if (ctx.File.Name.EndsWith(".css") || ctx.File.Name.EndsWith(".js"))
        {
            ctx.Context.Response.Headers.Append("Content-Type", 
                ctx.File.Name.EndsWith(".css") ? "text/css; charset=utf-8" : "text/javascript; charset=utf-8");
        }
    }
});

app.UseRouting();

app.UseAuthorization();

// Route cho Areas
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();