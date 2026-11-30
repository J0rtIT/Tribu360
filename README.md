# Tribu Máquinas 360 · Portal web informativo y de gestión

Portal para el grupo de disciplinas funcionales **Tribu Máquinas 360**. Los atletas apartan cupos en clases (TRX, Funcional, HIIT…), piden citas personales con entrenadores, ven su solvencia y reportan pagos. La administración lleva el horario, las finanzas y el tiempo del personal.

Proyecto del Trabajo Especial de Grado (CUAM, TSU en Informática). Fase 1 según `docs/SPEC.md`.

## Tecnología
- **.NET 10**: ASP.NET Core con Razor Pages, ASP.NET Core Identity con roles y EF Core 10.
- **Base de datos:** SQLite en desarrollo (Visual Studio) y SQL Server en producción, cada una con sus propias migraciones.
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

## Base de datos por entorno

| Entorno | Proveedor | Dónde se configura |
|---|---|---|
| Development (Visual Studio, `dotnet run`) | SQLite (`tribu360.db`) | `appsettings.Development.json` |
| Producción | SQL Server | `appsettings.json` + variable `ConnectionStrings__Default` |

- El proveedor se elige con `Database:Provider` (`Sqlite` o `SqlServer`). Si no está definido, Development usa SQLite y cualquier otro entorno usa SQL Server.
- Cada proveedor tiene su contexto y sus migraciones: `SqliteAppDbContext` en `Data/Migrations/Sqlite` y `SqlServerAppDbContext` en `Data/Migrations/SqlServer`.
- En Visual Studio hay un perfil **"https (SQL Server LocalDB)"** para probar contra SQL Server en tu máquina antes de publicar.
- Las migraciones se aplican solas al arrancar. En producción también puedes generar un script y revisarlo antes:

```bash
dotnet ef migrations script -p src/Tribu360.Web --context SqlServerAppDbContext -i -o deploy.sql
```

### Cambios en el modelo
Cuando cambies una entidad, crea la migración **en los dos proveedores**:

```bash
dotnet ef migrations add NombreDelCambio -p src/Tribu360.Web --context SqliteAppDbContext -o Data/Migrations/Sqlite
dotnet ef migrations add NombreDelCambio -p src/Tribu360.Web --context SqlServerAppDbContext -o Data/Migrations/SqlServer
```

Una prueba falla si a alguno de los dos le falta una migración.

## Producción

### SmarterASP.NET (site4now)
- El proyecto publica con `AspNetCoreHostingModel` = `OutOfProcess`, que es lo que exige el hosting. Se nota en el `web.config` publicado (`hostingModel="OutOfProcess"`).
- Copia `appsettings.Production.example.json` como `appsettings.Production.json` junto al proyecto y escribe ahí la contraseña de la base (y la del SMTP si activas el correo). Ese archivo está en `.gitignore`: nunca se sube al repositorio, pero sí se incluye al publicar desde tu equipo.
- Si la contraseña sigue con el marcador, la aplicación no arranca y lo indica en el log.
- Al arrancar aplica las migraciones pendientes en SQL Server.

### Configuración
- Define `ConnectionStrings__Default` con la cadena de SQL Server, por ejemplo `Server=tcp:servidor;Database=Tribu360;User Id=...;Password=...;Encrypt=True`. Va en variables de entorno o en la configuración del hosting, nunca en el repositorio. Si falta, la aplicación no arranca y lo indica en el log.
- SQL Server usa reintentos ante fallos transitorios. Las reservas corren en transacciones serializables para no vender más cupos de los que hay.
- No se crean datos de demostración. El primer administrador se toma de `Seed:AdminEmail` y `Seed:AdminPassword`, definidos como variables de entorno (`Seed__AdminEmail`, `Seed__AdminPassword`).
- Zona horaria del negocio: `Business:TimeZone` (por defecto `America/Caracas`).
- Reglas de reserva: secciones `Booking` y `Scheduling` de `appsettings.json`.
- **Planes:** sección `Plans` de `appsettings.json` (exactamente tres; `Key` no debe cambiar). Los cambios se aplican sin reiniciar.
- **Tasa de cambio:** sección `ExchangeRate` (`MaxAgeDays`, `TolerancePercent`, `DefaultSource`). La tasa del día se registra en Administración → Tasa.
- **Correo:** sección `Email`. `Mode` es `None` (sin correo: la administración comparte los enlaces a mano), `Smtp` (envío real; pide `Host`, `Port`, `Security`, `User`, `Password` y `FromAddress`) o `Pickup` (guarda archivos .eml en `App_Data/mail`; es el modo de desarrollo).

## Pruebas

```bash
dotnet test
```

Hay 45 pruebas. Cubren la selección de proveedor y las migraciones de ambos, cupos, solvencia, choques de horario, cambio atómico de reserva, ventanas de cancelación, conciliación de pagos en dólares y bolívares, tasa de cambio, resumen consolidado, planes desde configuración, avisos, alta e importación de atletas, enlaces de contraseña, restablecimiento por la administración, límite de intentos, conciliación concurrente, matriz de autorización de todas las páginas, acceso entre roles, usuarios de prueba, MFA de punta a punta, script del estado inicial, correo en carpeta de recogida, edición del horario, marcaje de jornada y nómina estimada.

## Usuarios de prueba
Con `Seed:TestData:Enabled = true` la app crea 20 personas al arrancar: 2 de administración, 4 entrenadores y 14 atletas con planes y solvencias variadas. Usan correos `@tribu360.test`, un dominio reservado al que no se puede enviar correo. Solo tienen contraseña `admin.prueba`, `entrenador.prueba` y `atleta.prueba`; sus contraseñas van en `Seed:TestData:Passwords` (Administrador, Entrenador, Atleta) en `appsettings.Production.json` o user-secrets, nunca en el repositorio. El resto entra con la invitación que la administración reenvía desde Atletas. Correr de nuevo no duplica ni cambia contraseñas.

## Volver al estado inicial
`docs/scripts/estado-inicial.sql` (SQL Server) borra toda la información y conserva la estructura, los roles y el historial de migraciones. Por seguridad no hace nada hasta cambiar `@Confirmar` a `N'BORRAR TODO'`. Al reiniciar la app, se crean los planes y un único administrador desde `Seed:AdminEmail` y `Seed:AdminPassword`, al que se le exige cambiar la contraseña al primer ingreso. Las instrucciones están en el encabezado del script.

## Seguridad
- Cada página tiene su regla de acceso. Una prueba recorre todas las páginas y falla si alguna nueva no está clasificada.
- Verificación en dos pasos en Tu cuenta → Seguridad. Con `Security:RequireMfaForAdmins = true`, la administración debe activarla para entrar.

## Grafo del código (graphify)
`graphify-out/` contiene el grafo del repositorio (`graph.html` para verlo). Para que se regenere solo en cada commit, corre una vez en tu clon `graphify hook install` (los hooks de Git no viajan con el repositorio). Para regenerarlo a mano: `graphify update .`.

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
