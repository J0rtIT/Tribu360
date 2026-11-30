using System.Security.Cryptography;

namespace Tribu360.Web.Services;

/// <summary>Contraseñas aleatorias que cumplen la política de Identity (mayúscula, minúscula, número y 10+ caracteres).</summary>
public static class PasswordGenerator
{
    // Sin caracteres que se confunden al leerlos (I, l, O, 0, 1).
    private const string Upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string Lower = "abcdefghijkmnopqrstuvwxyz";
    private const string Digits = "23456789";

    public static string Generate(int length = 14)
    {
        if (length < 10) throw new ArgumentOutOfRangeException(nameof(length), "Mínimo 10 caracteres.");
        var chars = new List<char>
        {
            RandomNumberGenerator.GetItems<char>(Upper, 1)[0],
            RandomNumberGenerator.GetItems<char>(Lower, 1)[0],
            RandomNumberGenerator.GetItems<char>(Digits, 1)[0]
        };
        chars.AddRange(RandomNumberGenerator.GetItems<char>(Upper + Lower + Digits, length - chars.Count));
        var array = chars.ToArray();
        RandomNumberGenerator.Shuffle<char>(array);
        return "T360-" + new string(array);
    }
}
