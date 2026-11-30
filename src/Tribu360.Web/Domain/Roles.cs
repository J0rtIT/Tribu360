namespace Tribu360.Web.Domain;

/// <summary>Roles del sistema (RBAC). Los nombres se muestran en la interfaz.</summary>
public static class Roles
{
    public const string Admin = "Administrador";
    public const string Trainer = "Entrenador";
    public const string Athlete = "Atleta";

    public static readonly string[] All = [Admin, Trainer, Athlete];
}

public static class Policies
{
    public const string AdminOnly = nameof(AdminOnly);
    public const string TrainerOnly = nameof(TrainerOnly);
    public const string AthleteOnly = nameof(AthleteOnly);
    public const string Staff = nameof(Staff);
}

public static class RateLimits
{
    /// <summary>Recuperación y restablecimiento de contraseña: 5 intentos por IP cada 15 minutos.</summary>
    public const string Account = "cuenta";
    public const int AccountPermits = 5;
    public static readonly TimeSpan AccountWindow = TimeSpan.FromMinutes(15);
}
