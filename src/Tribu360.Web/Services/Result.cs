namespace Tribu360.Web.Services;

/// <summary>Resultado de una operación de negocio con mensaje de error legible para el usuario.</summary>
public record Result(bool Succeeded, string? Error = null)
{
    public static Result Ok() => new(true);
    public static Result Fail(string error) => new(false, error);
}

public record Result<T>(bool Succeeded, T? Value, string? Error = null)
{
    public static Result<T> Ok(T value) => new(true, value);
    public static Result<T> Fail(string error) => new(false, default, error);
}
