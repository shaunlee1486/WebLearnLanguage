using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using YK.Application.Common.Interfaces;
using YK.Domain.Entities;
using YK.Infrastructure.Common;
using YK.Infrastructure.ExternalServices;
using YK.Infrastructure.Identity;
using YK.Infrastructure.Persistence;
using YK.Infrastructure.Persistence.Repositories;
using YK.SharedKernel;

namespace YK.Infrastructure;

/// <summary>
/// Registers all Infrastructure services: EF Core, Identity, Repositories, UoW, External Services.
/// NOTE: Database.Migrate() and EnsureCreated() are NEVER called here.
/// Schema is entirely managed by the Roundhouse migration project.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ── Database ────────────────────────────────────────────────────────────
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(
                configuration.GetConnectionString("Default"),
                npgsql => npgsql.EnableRetryOnFailure(3));
            // EnsureCreated / Migrate are NEVER called — schema is Roundhouse-managed
        });

        // ── ASP.NET Core Identity ───────────────────────────────────────────────
        services
            .AddIdentityCore<ApplicationUser>(opts =>
            {
                opts.Password.RequireDigit = true;
                opts.Password.RequireLowercase = true;
                opts.Password.RequiredLength = 8;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // ── Repositories & Unit Of Work ─────────────────────────────────────────
        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IWordRepository, WordRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // ── Common ──────────────────────────────────────────────────────────────
        services.AddSingleton<IIdGenerator, UuidV7Generator>();
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

        // ── Identity / Auth ──────────────────────────────────────────────────────
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        // ── External Services ────────────────────────────────────────────────────
        var dictApiBase = configuration["DICTIONARY_API_BASE_URL"]
                          ?? "https://api.dictionaryapi.dev/api/v2/entries";

        services.AddHttpClient<IDictionaryApiService, DictionaryApiService>(client =>
        {
            client.BaseAddress = new Uri(dictApiBase + "/");
            client.Timeout = TimeSpan.FromSeconds(10);
        })
        .AddTransientHttpErrorPolicy(policy =>
            policy.WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt))))
        .AddTransientHttpErrorPolicy(policy =>
            policy.CircuitBreakerAsync(5, TimeSpan.FromSeconds(30)));

        services.AddScoped<IFileStorageService, FileStorageService>();

        return services;
    }
}
