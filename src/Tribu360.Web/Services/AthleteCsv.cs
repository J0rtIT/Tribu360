using System.Globalization;
using System.Text;

namespace Tribu360.Web.Services;

/// <summary>Atleta a registrar desde la administración (alta individual o una fila del CSV).</summary>
public record AthleteDraft(string FullName, string Email, string? Phone, string? PlanKey, DateOnly? PaidThrough, DateOnly? BirthDate = null);

/// <summary>Fila leída del CSV: el atleta, o el motivo por el que la fila no se puede usar.</summary>
public record CsvRow(int Line, AthleteDraft? Draft, string? Error);

public record CsvParseResult(IReadOnlyList<CsvRow> Rows, string? Error)
{
    public static CsvParseResult Fail(string error) => new([], error);
}

/// <summary>
/// Lector del CSV de atletas. Acepta separador punto y coma (Excel en español) o coma, campos entre comillas
/// con comillas dobladas por dentro y fechas dd/MM/yyyy o yyyy-MM-dd. Las columnas se reconocen por su
/// encabezado, sin importar el orden, las mayúsculas ni los acentos.
/// </summary>
public static class AthleteCsv
{
    public const long MaxBytes = 1_048_576;
    public const int MaxRows = 500;

    public static readonly string[] Columns = ["nombre", "correo", "telefono", "plan", "solvente_hasta"];

    /// <summary>Plantilla con encabezado y una fila de ejemplo, en UTF-8 con BOM para que Excel respete los acentos.</summary>
    public static byte[] Template(string examplePlanKey) =>
        Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(
            $"nombre;correo;telefono;plan;solvente_hasta\r\nMaría Pérez;maria@example.com;+58 412 0000000;{examplePlanKey};31/12/2026\r\n")).ToArray();

    private static readonly string[] DateFormats = ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd"];

    public static CsvParseResult Parse(string content)
    {
        content = content.TrimStart('﻿');
        var records = ReadRecords(content, DetectSeparator(content), out var error);
        if (error is not null) return CsvParseResult.Fail(error);

        var nonEmpty = records.Where(r => r.Fields.Any(f => f.Length > 0)).ToList();
        if (nonEmpty.Count == 0) return CsvParseResult.Fail("El archivo está vacío.");

        var header = nonEmpty[0].Fields.Select(Normalize).ToList();
        var index = Columns.ToDictionary(c => c, c => header.IndexOf(c));
        var missing = new[] { "nombre", "correo" }.Where(c => index[c] < 0).ToList();
        if (missing.Count > 0)
            return CsvParseResult.Fail($"Faltan columnas obligatorias en el encabezado: {string.Join(", ", missing)}. Usa la plantilla.");

        var data = nonEmpty.Skip(1).ToList();
        if (data.Count == 0) return CsvParseResult.Fail("El archivo solo tiene el encabezado.");
        if (data.Count > MaxRows) return CsvParseResult.Fail($"El archivo tiene {data.Count} filas; el máximo por importación es {MaxRows}.");

        var rows = new List<CsvRow>(data.Count);
        foreach (var (line, fields) in data)
        {
            string Get(string col) => index[col] is >= 0 and var i && i < fields.Count ? fields[i].Trim() : "";

            var name = Get("nombre");
            var email = Get("correo");
            var phone = Get("telefono");
            var plan = Get("plan").ToLowerInvariant();
            var dateText = Get("solvente_hasta");

            DateOnly? paidThrough = null;
            if (dateText.Length > 0)
            {
                if (!DateOnly.TryParseExact(dateText, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                {
                    rows.Add(new CsvRow(line, null, $"Fecha «{dateText}» no válida; usa dd/mm/aaaa."));
                    continue;
                }
                paidThrough = d;
            }
            if (paidThrough is not null && plan.Length == 0)
            {
                rows.Add(new CsvRow(line, null, "Indica el plan para registrar la fecha de solvencia."));
                continue;
            }

            rows.Add(new CsvRow(line, new AthleteDraft(name, email, phone.Length == 0 ? null : phone, plan.Length == 0 ? null : plan, paidThrough), null));
        }
        return new CsvParseResult(rows, null);
    }

    private static char DetectSeparator(string content)
    {
        var firstLine = content.Split('\n', 2)[0];
        return firstLine.Count(c => c == ';') >= firstLine.Count(c => c == ',') ? ';' : ',';
    }

    /// <summary>Lee registros respetando comillas (que pueden contener separadores y saltos de línea).</summary>
    private static List<(int Line, List<string> Fields)> ReadRecords(string s, char sep, out string? error)
    {
        error = null;
        var records = new List<(int, List<string>)>();
        var fields = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;
        var line = 1;
        var recordLine = 1;

        for (var i = 0; i < s.Length; i++)
        {
            var c = s[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < s.Length && s[i + 1] == '"') { field.Append('"'); i++; }
                    else inQuotes = false;
                }
                else
                {
                    if (c == '\n') line++;
                    field.Append(c);
                }
                continue;
            }

            if (c == '"' && field.Length == 0) inQuotes = true;
            else if (c == sep) { fields.Add(field.ToString()); field.Clear(); }
            else if (c == '\r') { }
            else if (c == '\n')
            {
                fields.Add(field.ToString()); field.Clear();
                records.Add((recordLine, fields));
                fields = [];
                line++;
                recordLine = line;
            }
            else field.Append(c);
        }

        if (inQuotes)
        {
            error = $"Hay comillas sin cerrar a partir de la línea {recordLine}.";
            return [];
        }
        if (field.Length > 0 || fields.Count > 0)
        {
            fields.Add(field.ToString());
            records.Add((recordLine, fields));
        }
        return records;
    }

    private static string Normalize(string header)
    {
        var decomposed = header.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var ch in decomposed)
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch == ' ' ? '_' : ch);
        return sb.ToString() switch
        {
            "email" or "e-mail" => "correo",
            "telefono_movil" or "celular" => "telefono",
            "nombre_completo" or "nombre_y_apellido" => "nombre",
            "solvente" or "pagado_hasta" => "solvente_hasta",
            var other => other
        };
    }
}
