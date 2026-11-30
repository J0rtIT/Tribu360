using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTribuDatabase(builder.Configuration, builder.Environment);

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(o =>
    {
        o.User.RequireUniqueEmail = true;
        o.Password.RequiredLength = 10;
        o.Password.RequireNonAlphanumeric = false;
        o.Lockout.MaxFailedAccessAttempts = 5;
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        o.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders()
    .AddClaimsPrincipalFactory<AppClaimsPrincipalFactory>();

// Una contraseña restablecida o un MFA quitado cierran las demás sesiones en un máximo de 5 minutos.
builder.Services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.FromMinutes(5));

// Los enlaces de invitación y de restablecimiento vencen a los 3 días.
builder.Services.Configure<DataProtectionTokenProviderOptions>(o => o.TokenLifespan = TimeSpan.FromDays(3));

builder.Services.AddOptions<EmailOptions>().Bind(builder.Configuration.GetSection(EmailOptions.Section)).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<EmailOptions>, EmailOptionsValidator>();
builder.Services.AddSingleton<IEmailSender, EmailSender>();

// Límite por IP para los formularios que envían correo o validan enlaces. Solo cuentan los envíos (POST):
// abrir o recargar la página no consume intentos.
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy(RateLimits.Account, http => HttpMethods.IsPost(http.Request.Method)
        ? RateLimitPartition.GetFixedWindowLimiter(
            http.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = RateLimits.AccountPermits, Window = RateLimits.AccountWindow, QueueLimit = 0 })
        : RateLimitPartition.GetNoLimiter("lectura"));
});

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Cuenta/Ingresar";
    o.LogoutPath = "/Cuenta/Salir";
    o.AccessDeniedPath = "/Cuenta/AccesoDenegado";
    o.Cookie.Name = "tribu360.auth";
    o.Cookie.HttpOnly = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.SlidingExpiration = true;
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
});

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.AdminOnly, p => p.RequireRole(Roles.Admin))
    .AddPolicy(Policies.TrainerOnly, p => p.RequireRole(Roles.Trainer))
    .AddPolicy(Policies.AthleteOnly, p => p.RequireRole(Roles.Athlete))
    .AddPolicy(Policies.Staff, p => p.RequireRole(Roles.Admin, Roles.Trainer));

builder.Services.AddRazorPages(o =>
{
    o.Conventions.AuthorizeFolder("/Admin", Policies.AdminOnly);
    o.Conventions.AuthorizeFolder("/Entrenador", Policies.TrainerOnly);
    o.Conventions.AuthorizeFolder("/Atleta", Policies.AthleteOnly);
    o.Conventions.AuthorizePage("/Personal/Jornada", Policies.Staff);
    o.Conventions.AuthorizePage("/Comunidad");
    o.Conventions.AuthorizePage("/Notificaciones");
    o.Conventions.AuthorizePage("/Cuenta/CambiarClave");
    o.Conventions.AuthorizePage("/Cuenta/Seguridad");
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IBusinessClock, BusinessClock>();
builder.Services.Configure<SchedulingOptions>(builder.Configuration.GetSection("Scheduling"));
builder.Services.AddScoped<SchedulingService>();
builder.Services.AddScoped<FinanceService>();
builder.Services.AddOptions<ExchangeRateOptions>().Bind(builder.Configuration.GetSection(ExchangeRateOptions.Section)).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddScoped<ExchangeRateService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<TimeTrackingService>();
builder.Services.Configure<BookingOptions>(builder.Configuration.GetSection("Booking"));
builder.Services.AddOptions<PlansOptions>().Bind(builder.Configuration.GetSection(PlansOptions.Section)).ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<PlansOptions>, PlansOptionsValidator>();
builder.Services.AddScoped<AthleteOnboardingService>();
builder.Services.Configure<SecurityOptions>(builder.Configuration.GetSection(SecurityOptions.Section));
builder.Services.AddScoped<MfaService>();
builder.Services.AddScoped<PlanCatalog>();
builder.Services.AddHostedService<PlanCatalogWatcher>();
builder.Services.AddScoped<ClassBookingService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Error", "?code={0}");
app.UseSecurityHeaders();
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UsePasswordChangeEnforcement();
app.UseAuthorization();
app.UseRateLimiter();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

await DbSeeder.SeedAsync(app.Services, includeDemoData: app.Environment.IsDevelopment());

app.Run();

public partial class Program;
