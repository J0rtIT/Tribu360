namespace Tribu360.Web.Infrastructure;

public record PageHeadModel(string Eyebrow, string Title, string? Lead = null)
{
    public List<(string Label, string Page)> Tabs { get; init; } = [];

    public static readonly List<(string, string)> AdminTabs =
    [
        ("Panel", "/Admin/Index"), ("Clases", "/Admin/Clases"), ("Pagos", "/Admin/Pagos"), ("Gastos", "/Admin/Gastos"), ("Tasa", "/Admin/Tasa"), ("Planes", "/Admin/Planes"),
        ("Personal", "/Admin/Personal"), ("Citas", "/Admin/Citas"), ("Atletas", "/Admin/Atletas"),
        ("Entrenadores", "/Admin/Entrenadores"), ("Publicaciones", "/Admin/Publicaciones")
    ];

    public static readonly List<(string, string)> TrainerTabs =
    [
        ("Agenda", "/Entrenador/Index"), ("Mis clases", "/Entrenador/Clases"), ("Disponibilidad", "/Entrenador/Disponibilidad"), ("Jornada", "/Personal/Jornada")
    ];

    public static readonly List<(string, string)> AccountTabs =
    [
        ("Avisos", "/Notificaciones"), ("Seguridad", "/Cuenta/Seguridad"), ("Cambiar contraseña", "/Cuenta/CambiarClave")
    ];

    public static readonly List<(string, string)> AthleteTabs =
    [
        ("Mi panel", "/Atleta/Index"), ("Clases", "/Atleta/Clases"), ("Cita personal", "/Atleta/Agendar"), ("Mis citas", "/Atleta/Citas"), ("Pagos", "/Atleta/Pagos")
    ];
}
