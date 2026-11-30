using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Tribu360.Web.Services;

namespace Tribu360.Tests;

/// <summary>
/// La app real sobre una base SQLite temporal, con los 20 usuarios de prueba (Seed:TestData) y contraseñas
/// generadas para cada corrida: ninguna contraseña queda escrita en el repositorio.
/// </summary>
public sealed class TestApp : WebApplicationFactory<Program>
{
    public string DbFile { get; } = Path.Combine(Path.GetTempPath(), $"tribu360-app-{Guid.NewGuid():N}.db");
    public string AdminPassword { get; } = PasswordGenerator.Generate();
    public string TrainerPassword { get; } = PasswordGenerator.Generate();
    public string AthletePassword { get; } = PasswordGenerator.Generate();
    private readonly Dictionary<string, string?> _extra;

    public const string Admin = "admin.prueba@tribu360.test";
    public const string Trainer = "entrenador.prueba@tribu360.test";
    public const string Athlete = "atleta.prueba@tribu360.test";

    public TestApp(Dictionary<string, string?>? extra = null) => _extra = extra ?? [];

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Database:Provider", "Sqlite");
        builder.UseSetting("ConnectionStrings:Default", $"Data Source={DbFile}");
        builder.UseSetting("Seed:TestData:Enabled", "true");
        // Una credencial generada por rol para esta corrida (Seed:TestData:Passwords:<rol>).
        foreach (var (role, generated) in new[] { ("Administrador", AdminPassword), ("Entrenador", TrainerPassword), ("Atleta", AthletePassword) })
            builder.UseSetting($"{Tribu360.Web.Data.TestDataOptions.Section}:Passwords:{role}", generated);
        foreach (var (k, v) in _extra) builder.UseSetting(k, v);
    }

    public HttpClient Browser() => CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://localhost") });

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        if (File.Exists(DbFile)) File.Delete(DbFile);
    }

    // ---------- Ayudantes de navegación ----------

    public static async Task<string> TokenAsync(HttpClient client, string path)
    {
        var html = await client.GetStringAsync(path);
        return Regex.Match(html, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value;
    }

    public static async Task<HttpResponseMessage> PostAsync(HttpClient client, string path, string token, Dictionary<string, string> form)
    {
        form["__RequestVerificationToken"] = token;
        return await client.PostAsync(path, new FormUrlEncodedContent(form));
    }

    /// <summary>Ingresa con correo y contraseña; devuelve la respuesta del formulario (302 a la página siguiente).</summary>
    public static async Task<HttpResponseMessage> LoginAsync(HttpClient client, string email, string password)
    {
        var token = await TokenAsync(client, "/Cuenta/Ingresar");
        return await PostAsync(client, "/Cuenta/Ingresar", token, new() { ["Input.Email"] = email, ["Input.Password"] = password });
    }

    public static string? Location(HttpResponseMessage r) => r.Headers.Location?.OriginalString;

    // ---------- TOTP (RFC 6238) para probar el MFA como lo haría la app del teléfono ----------

    public static string Totp(string base32Key, DateTimeOffset? at = null)
    {
        var key = Base32(base32Key.Replace(" ", "").ToUpperInvariant());
        var counter = (at ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds() / 30;
        var msg = BitConverter.GetBytes(counter);
        if (BitConverter.IsLittleEndian) Array.Reverse(msg);
        var hash = HMACSHA1.HashData(key, msg);
        var offset = hash[^1] & 0x0F;
        var bin = ((hash[offset] & 0x7F) << 24) | (hash[offset + 1] << 16) | (hash[offset + 2] << 8) | hash[offset + 3];
        return (bin % 1_000_000).ToString("D6");
    }

    private static byte[] Base32(string s)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        var bits = 0; var value = 0; var output = new List<byte>();
        foreach (var c in s.TrimEnd('='))
        {
            value = (value << 5) | alphabet.IndexOf(c);
            bits += 5;
            if (bits >= 8) { output.Add((byte)(value >> (bits - 8))); bits -= 8; }
        }
        return output.ToArray();
    }
}
