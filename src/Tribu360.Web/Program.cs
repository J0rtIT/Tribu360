using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=tribu360.db"));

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
    .AddDefaultTokenProviders();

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
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IBusinessClock, BusinessClock>();
builder.Services.Configure<SchedulingOptions>(builder.Configuration.GetSection("Scheduling"));
builder.Services.AddScoped<SchedulingService>();
builder.Services.AddScoped<FinanceService>();
builder.Services.AddScoped<TimeTrackingService>();
builder.Services.Configure<BookingOptions>(builder.Configuration.GetSection("Booking"));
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
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

await DbSeeder.SeedAsync(app.Services, includeDemoData: app.Environment.IsDevelopment());

app.Run();

public partial class Program;
