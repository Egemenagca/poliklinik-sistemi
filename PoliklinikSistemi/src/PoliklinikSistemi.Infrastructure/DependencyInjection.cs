using Hangfire;
using Hangfire.InMemory;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PoliklinikSistemi.Application.Common.Interfaces;
using PoliklinikSistemi.Infrastructure.Identity;
using PoliklinikSistemi.Infrastructure.Jobs;
using PoliklinikSistemi.Infrastructure.ML;
using PoliklinikSistemi.Infrastructure.Persistence;
using PoliklinikSistemi.Infrastructure.Repositories;
using PoliklinikSistemi.Infrastructure.Services;

namespace PoliklinikSistemi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // InMemory (veritabanı olmadan çalışmak için)
        services.AddDbContext<AppDbContext>(opts =>
            opts.UseInMemoryDatabase("PoliklinikDB"));

        // Identity
        services.AddIdentity<ApplicationUser, IdentityRole>(opts =>
        {
            opts.Password.RequireDigit = true;
            opts.Password.RequiredLength = 6;
            opts.Password.RequireNonAlphanumeric = false;
            opts.Password.RequireUppercase = false;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        // Repositories
        services.AddScoped<IRandevuRepository, RandevuRepository>();
        services.AddScoped<IDoktorRepository, DoktorRepository>();
        services.AddScoped<IUzmanlikRepository, UzmanlikRepository>();
        services.AddScoped<IHastaRepository, HastaRepository>();

        // Services
        services.AddScoped<ISlotUreticiService, SlotUreticiService>();
        services.AddScoped<IMailService, MailService>();
        services.AddScoped<HatirlatmaJobService>();

        // ML.NET Chatbot
        var modelPath = Path.Combine(AppContext.BaseDirectory, "ML", "uzmanlik_model.zip");
        services.AddSingleton<IChatbotService>(sp => new ChatbotService(
            modelPath,
            sp.GetRequiredService<ILogger<ChatbotService>>()));

        // Hangfire (InMemory storage)
        services.AddHangfire(cfg => cfg
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseInMemoryStorage());
        services.AddHangfireServer();

        return services;
    }
}
