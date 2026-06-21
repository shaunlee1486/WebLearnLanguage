using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Serilog;
using YK.Application;
using YK.Infrastructure;
using YK.Infrastructure.Persistence;
using YK.Presentation.Components;
using YK.Presentation.Components.Account;

namespace YK.Presentation;

public class Program
{
    public static void Main(string[] args)
    {
        // ── Serilog bootstrap logger ────────────────────────────────────────────
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateBootstrapLogger();

        try
        {
            Log.Information("Starting YK.LanguageLearn Blazor Server...");
            var builder = WebApplication.CreateBuilder(args);

            // ── Serilog (full config from appsettings) ──────────────────────────
            builder.Host.UseSerilog((ctx, services, cfg) =>
                cfg.ReadFrom.Configuration(ctx.Configuration)
                   .ReadFrom.Services(services)
                   .Enrich.FromLogContext()
                   .WriteTo.Console());

            // ── Application & Infrastructure (Clean Architecture DI) ────────────
            builder.Services.AddApplication();
            builder.Services.AddInfrastructure(builder.Configuration);

            // ── Blazor Server + Auth ────────────────────────────────────────────
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddCascadingAuthenticationState();
            builder.Services.AddScoped<IdentityRedirectManager>();
            builder.Services.AddScoped<AuthenticationStateProvider,
                IdentityRevalidatingAuthenticationStateProvider>();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = IdentityConstants.ApplicationScheme;
                options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
            })
            .AddIdentityCookies();

            // Add sign-in manager (not already registered by AddInfrastructure's IdentityCore)
            builder.Services
                .AddIdentityCore<ApplicationUser>(opts =>
                {
                    opts.SignIn.RequireConfirmedAccount = false; // simplify for dev
                })
                .AddRoles<IdentityRole<Guid>>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();

            builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

            var app = builder.Build();

            // ── HTTP Pipeline ───────────────────────────────────────────────────
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseAntiforgery();
            app.MapStaticAssets();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.MapAdditionalIdentityEndpoints();

            app.Run();
        }
        catch (Exception ex) when (ex is not HostAbortedException)
        {
            Log.Fatal(ex, "Application terminated unexpectedly");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}
