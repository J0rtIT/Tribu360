# Tribu Máquinas 360 · Portal web informativo y de gestión

Portal para el grupo de disciplinas funcionales **Tribu Máquinas 360**. Los atletas apartan cupos en clases (TRX, Funcional, HIIT…), piden citas personales con entrenadores, ven su solvencia y reportan pagos. La administración lleva el horario, las finanzas y el tiempo del personal.

Proyecto del Trabajo Especial de Grado (CUAM, TSU en Informática). Fase 1 según `docs/SPEC.md`.

## Tecnología
- **.NET 10**: ASP.NET Core con Razor Pages, ASP.NET Core Identity con roles, EF Core 10 y SQLite.
- CSS propio sin frameworks (`wwwroot/css/site.css`), basado en el sistema de la plantilla de 8B y en la identidad de marca (`docs/DESIGN.md`).
- Pruebas con xUnit sobre SQLite en memoria (`tests/Tribu360.Tests`).

## Ejecutar en local

```bash
dotnet tool restore
dotnet run --project src/Tribu360.Web
```

Al arrancar en **Development**, la aplicación aplica las migraciones y crea datos de demostración. Ninguna contraseña está en el repositorio. Para fijar la de las cuentas demo:

```bash
dotnet user-secrets --project src/Tribu360.Web set "Seed:DemoPassword" "<tu-contraseña-de-10-o-más>"
```

Si no la configuras, la aplicación genera una aleatoria en el primer arranque y la muestra una sola vez en la consola. Las cuentas son:

| Rol | Correo |
|---|---|
| Administrador | `admin@tribu360.demo` |
| Entrenador | `entrenador1@tribu360.demo`, `entrenador2@tribu360.demo` |
| Atleta | `atleta@tribu360.demo` |

## Producción
- No se crean datos de demostración.
- El primer administrador se toma de `Seed:AdminEmail` y `Seed:AdminPassword`, definidos con variables de entorno o *user-secrets*, nunca en el repositorio.
- Cadena de conexión: `ConnectionStrings:Default`.
- Zona horaria del negocio: `Business:TimeZone` (por defecto `America/Caracas`).
- Reglas de reserva: secciones `Booking` y `Scheduling` de `appsettings.json`.

## Pruebas

```bash
dotnet test
```

Hay 17 pruebas que cubren cupos, solvencia, choques de horario, cambio atómico de reserva, ventanas de cancelación, conciliación de pagos, resumen mensual, marcaje de jornada y nómina estimada.

## Estructura

```
src/Tribu360.Web
  Domain/          Entidades y roles
  Data/            DbContext, migraciones y datos iniciales
  Services/        Reglas de negocio: clases, citas, finanzas, jornada
  Infrastructure/  Cabeceras de seguridad, formatos en español, base de páginas
  Pages/           Público · Cuenta · Atleta · Entrenador · Personal · Admin
docs/              DESIGN.md, SPEC.md, contexto del cliente y logos
tests/             Pruebas xUnit
```

## Créditos
- Sistema visual adaptado de [smart-home-website-template](https://github.com/8bsite/smart-home-website-template) de 8B, con licencia MIT.
- Fuentes Stack Sans de Google Fonts, con licencia OFL.
