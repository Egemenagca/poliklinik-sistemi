using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PoliklinikSistemi.API;
using PoliklinikSistemi.Application;
using PoliklinikSistemi.Domain.Entities;
using PoliklinikSistemi.Infrastructure;
using PoliklinikSistemi.Infrastructure.Identity;
using PoliklinikSistemi.Infrastructure.Jobs;
using PoliklinikSistemi.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// ─── CORS ─────────────────────────────────────────────────────────────────────
// AllowedOrigins appsettings.json'dan okunur; production'da sadece izin verilen origin'lere açılır
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>()
    ?? new[] { "http://localhost:5001", "https://localhost:7001" };

builder.Services.AddCors(opts =>
    opts.AddDefaultPolicy(p =>
        p.WithOrigins(allowedOrigins)
         .AllowAnyHeader()
         .AllowAnyMethod()));

// ─── Application + Infrastructure ────────────────────────────────────────────
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// ─── JWT Auth ─────────────────────────────────────────────────────────────────
var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(opts =>
{
    opts.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opts.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(opts =>
{
    opts.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.FromMinutes(1)
    };
});

builder.Services.AddAuthorization();

// ─── Rate Limiting ────────────────────────────────────────────────────────────
builder.Services.AddRateLimiter(options =>
{
    // Giriş endpoint'i için daha sıkı limit
    options.AddFixedWindowLimiter("login", cfg =>
    {
        cfg.PermitLimit = 10;
        cfg.Window = TimeSpan.FromMinutes(1);
        cfg.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        cfg.QueueLimit = 0;
    });

    // Genel API limiti
    options.AddFixedWindowLimiter("api", cfg =>
    {
        cfg.PermitLimit = 100;
        cfg.Window = TimeSpan.FromMinutes(1);
        cfg.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        cfg.QueueLimit = 5;
    });

    options.RejectionStatusCode = 429;
});

// ─── Diğer Servisler ──────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Poliklinik Randevu API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new()
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "JWT token'ınızı 'Bearer {token}' formatında girin."
    });
    c.AddSecurityRequirement(new()
    {
        {
            new() { Reference = new() { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ─── DB Migration ve Seed ─────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    context.Database.EnsureCreated();

    // Roller oluştur
    foreach (var rol in new[] { "Admin", "Doktor", "Hasta" })
    {
        if (!await roleManager.RoleExistsAsync(rol))
            await roleManager.CreateAsync(new IdentityRole(rol));
    }

    // Admin kullanıcı oluştur
    var adminUser = await userManager.FindByEmailAsync("admin@poliklinik.com");
    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = "admin@poliklinik.com",
            Email = "admin@poliklinik.com",
            Ad = "Sistem",
            Soyad = "Yöneticisi",
            Rol = "Admin",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(adminUser, "Admin@123");
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }

    // Admin'in Hasta tablosunda kaydı
    if (!context.Hastalar.Any(h => h.Id == adminUser.Id))
    {
        context.Hastalar.Add(new Hasta
        {
            Id = adminUser.Id,
            Ad = adminUser.Ad,
            Soyad = adminUser.Soyad,
            Email = adminUser.Email!
        });
        await context.SaveChangesAsync();
    }

    // Örnek Doktor kullanıcı oluştur
    var doktorUser = await userManager.FindByEmailAsync("ahmet.yilmaz@poliklinik.com");
    if (doktorUser == null)
    {
        doktorUser = new ApplicationUser
        {
            UserName = "ahmet.yilmaz@poliklinik.com",
            Email = "ahmet.yilmaz@poliklinik.com",
            Ad = "Ahmet",
            Soyad = "Yılmaz",
            Rol = "Doktor",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(doktorUser, "Doktor@123");
        await userManager.AddToRoleAsync(doktorUser, "Doktor");
    }
}

// ─── Middleware ───────────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Poliklinik API v1"));
}

app.UseRateLimiter();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAdminFilter() }  // Yalnızca Admin role erişimi
});
app.MapControllers();

// ─── Hangfire Periyodik Görevler ─────────────────────────────────────────────
RecurringJob.AddOrUpdate<HatirlatmaJobService>(
    "randevu-hatirlatimlari",
    s => s.RandevuHatirlatmalariniGonder(),
    Cron.Hourly);

RecurringJob.AddOrUpdate<HatirlatmaJobService>(
    "tamamlanan-randevular",
    s => s.TamamlananRandevulariGuncelle(),
    Cron.Hourly);

app.Run();
