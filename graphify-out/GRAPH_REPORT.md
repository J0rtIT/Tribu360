# Graph Report - tribu360  (2026-11-30)

## Corpus Check
- cluster-only mode — file stats not available

## Summary
- 1520 nodes · 3685 edges · 128 communities (71 shown, 57 thin omitted)
- Extraction: 89% EXTRACTED · 11% INFERRED · 0% AMBIGUOUS · INFERRED: 395 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `b294045a`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Espacios de nombres del proyecto
- Tipos de fecha y hora
- Pruebas automatizadas
- App de prueba y pruebas de seguridad
- Proveedores de base de datos y README
- Cita personal con entrenador
- Perfiles de ejecución (launchSettings)
- Disponibilidad del entrenador
- Admin: clases y citas
- Páginas de ingreso y registro
- Paquetes NuGet
- Pagos (Payment)
- Vista semanal de clases
- CI GitHub Actions
- Citas (Appointment)
- DbContext, disciplinas y tasas
- Horario de clases (ClassSchedule)
- Reloj del negocio y gastos
- Publicaciones y anuncios
- Especificación SDD
- Usuarios, roles y datos iniciales
- Categorías de gasto
- Verificación en dos pasos (MfaService)
- Panel de administración
- Resumen mensual consolidado
- Entrenadores públicos y horarios libres
- Reservas de clases
- Jornada del personal (TimeEntry)
- Perfil de entrenador
- Consultas asíncronas de servicios
- Gastos (Expense)
- Planes desde appsettings
- Membresías
- Reservas y edición del horario
- Identidad visual (DESIGN.md)
- Avisos en el portal
- Tasa de cambio Bs/USD
- Pruebas de correo
- Recuperación de contraseña
- Cambiar contraseña
- Comunidad y cumpleaños
- Métodos de pago
- Formulario de pago
- Restablecimiento por la administración
- Portada pública
- Usuarios de prueba (TestData)
- Contexto del cliente
- Edición del horario de clases
- Lector CSV de atletas
- Usuarios y MFA
- Admin: publicaciones y anuncios
- Formulario de registro
- Vista de pagos del atleta
- Formatos y etiquetas (Display)
- Página de seguridad (MFA)
- Vista de gastos
- Paso de verificación al ingresar
- Configuración de correo
- Vista de citas (admin)
- Vista de publicaciones
- ClasesModel
- ClassWeekModel
- ComunidadModel
- EntrenadoresModel
- ErrorModel
- EventosModel
- IndexModel
- PageHeadModel
- Atletas.cshtml
- Admin/Clases.cshtml
- Admin/Entrenadores.cshtml
- Admin/Index.cshtml
- Admin/Pagos.cshtml
- Personal.cshtml
- Agendar.cshtml
- Atleta/Citas.cshtml
- Atleta/Clases.cshtml
- Atleta/Index.cshtml
- Ingresar.cshtml
- Registro.cshtml
- Salir.cshtml
- Entrenador/Clases.cshtml
- Disponibilidad.cshtml
- Entrenador/Index.cshtml
- Jornada.cshtml
- _Flash.cshtml
- Encabezado y pestañas
- Admin: agregar atletas
- Conciliación de pagos
- Consultas por rol
- Admin: planes
- Avisos (Notification)
- Admin: atletas y enlaces de acceso
- Modos de correo
- Formulario de publicación
- Formulario de personal
- Monedas y equivalente en Bs
- Admin: personal
- Clases y cuenta del atleta
- Restablecer contraseña
- Plantillas de correo
- Formulario de clase
- Redirección según rol
- Página de error
- Seguridad.cshtml
- int
- AtletasAlta.cshtml
- Planes.cshtml
- Tasa.cshtml
- Olvide.cshtml
- Restablecer.cshtml
- Notificaciones.cshtml
- Verificar.cshtml
- Roles, políticas y límites
- Reglas de reserva (BookingOptions)
- CambiarClave.cshtml

## God Nodes (most connected - your core abstractions)
1. `AppDbContext` - 72 edges
2. `Tribu360.Web.Services` - 57 edges
3. `TestHost` - 53 edges
4. `Tribu360.Web.Data` - 50 edges
5. `Tribu360.Web.Domain` - 48 edges
6. `Tribu360.Web.Infrastructure` - 44 edges
7. `ApplicationUser` - 38 edges
8. `Payment` - 36 edges
9. `IBusinessClock` - 36 edges
10. `Result` - 34 edges

## Surprising Connections (you probably didn't know these)
- `Configuración` --references--> `ExchangeRate`  [INFERRED]
  README.md → src/Tribu360.Web/Domain/Entities.cs
- `Base de datos por entorno` --references--> `SqliteAppDbContext`  [INFERRED]
  README.md → src/Tribu360.Web/Data/ProviderContexts.cs
- `Base de datos por entorno` --references--> `SqlServerAppDbContext`  [INFERRED]
  README.md → src/Tribu360.Web/Data/ProviderContexts.cs
- `TestHost` --references--> `AppDbContext`  [EXTRACTED]
  tests/Tribu360.Tests/TestHost.cs → src/Tribu360.Web/Data/AppDbContext.cs
- `FixedClock` --implements--> `IBusinessClock`  [EXTRACTED]
  tests/Tribu360.Tests/TestHost.cs → src/Tribu360.Web/Services/BusinessClock.cs

## Import Cycles
- None detected.

## Communities (128 total, 57 thin omitted)

### Community 1 - "Espacios de nombres del proyecto"
Cohesion: 0.05
Nodes (21): Tribu360.Web.Pages.Personal, Tribu360.Web.Pages.Cuenta, Tribu360.Web.Pages.Admin, Tribu360.Web.Pages.Entrenador, Tribu360.Web.Data, Tribu360.Web.ViewComponents, Tribu360.Web.Pages, Tribu360.Web.Domain (+13 more)

### Community 2 - "Tipos de fecha y hora"
Cohesion: 0.09
Nodes (15): Tribu360.Web.Data.Migrations.Sqlite, Tribu360.Web.Data.Migrations.SqlServer, InitialCreate, Correcciones, ClaveTemporal, SqliteAppDbContextModelSnapshot, InitialCreate, Correcciones (+7 more)

### Community 3 - "Pruebas automatizadas"
Cohesion: 0.11
Nodes (13): PaymentInput, ClassBookingTests, CorrectionsTests, CapturingEmail, IsConfigured, Sent, FinanceAndTimeTests, SchedulingTests (+5 more)

### Community 4 - "App de prueba y pruebas de seguridad"
Cohesion: 0.12
Nodes (8): Program, AppFactory, SecurityTests, TestApp, AdminPassword, AthletePassword, DbFile, TrainerPassword

### Community 5 - "Proveedores de base de datos y README"
Cohesion: 0.05
Nodes (30): Base de datos por entorno, Cambios en el modelo, Configuración, Créditos, Ejecutar en local, Estructura, Grafo del código (graphify), Producción (+22 more)

### Community 6 - "Cita personal con entrenador"
Cohesion: 0.13
Nodes (14): AgendarModel, Date, Days, Notes, Slots, Start, TrainerId, TrainerName (+6 more)

### Community 7 - "Perfiles de ejecución (launchSettings)"
Cohesion: 0.09
Nodes (23): ASPNETCORE_ENVIRONMENT, ConnectionStrings__Default, Database__Provider, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser (+15 more)

### Community 8 - "Disponibilidad del entrenador"
Cohesion: 0.15
Nodes (10): DisponibilidadModel, HasProfile, Settings, SettingsInput, AcceptsBookings, Bio, SessionMinutes, Specialty (+2 more)

### Community 9 - "Admin: clases y citas"
Cohesion: 0.09
Nodes (19): AppPageModel, FlashMessage, FlashOk, UserId, CitasModel, Counts, From, Items (+11 more)

### Community 10 - "Páginas de ingreso y registro"
Cohesion: 0.11
Nodes (11): IngresarModel, Input, InputModel, Email, Password, Remember, ReturnUrl, RegistroModel (+3 more)

### Community 11 - "Paquetes NuGet"
Cohesion: 0.11
Nodes (16): coverlet.collector (6.0.4), MailKit (4.18.2), Microsoft.AspNetCore.Identity.EntityFrameworkCore (10.0.15), Microsoft.AspNetCore.Mvc.Testing (10.0.15), Microsoft.EntityFrameworkCore.Design (10.0.15), Microsoft.EntityFrameworkCore.SqlServer (10.0.15), Microsoft.NET.Test.Sdk (17.14.1), QRCoder (1.9.0) (+8 more)

### Community 12 - "Pagos (Payment)"
Cohesion: 0.11
Nodes (18): Payments, Payment, Amount, AmountUsd, Athlete, AthleteId, Concept, CreatedAt (+10 more)

### Community 13 - "Vista semanal de clases"
Cohesion: 0.13
Nodes (12): ClassWeekMode, Athlete, Move, Public, ClassWeekModel, ClasesModel, From, Items (+4 more)

### Community 14 - "CI GitHub Actions"
Cohesion: 0.14
Nodes (13): runs-on, steps, jobs, build, name, on, pull_request, push (+5 more)

### Community 15 - "Citas (Appointment)"
Cohesion: 0.14
Nodes (14): Appointments, Appointment, Athlete, AthleteId, BlocksSlot, CancelReason, CreatedAt, End (+6 more)

### Community 16 - "DbContext, disciplinas y tasas"
Cohesion: 0.11
Nodes (16): AppDbContext, AvailabilitySlots, Disciplines, AvailabilitySlot, Capacity, DayOfWeek, EndTime, Id (+8 more)

### Community 17 - "Horario de clases (ClassSchedule)"
Cohesion: 0.10
Nodes (19): ClassSchedules, ClassSchedule, Capacity, DayOfWeek, Discipline, DisciplineId, DurationMinutes, EndTime (+11 more)

### Community 18 - "Reloj del negocio y gastos"
Cohesion: 0.13
Nodes (11): JornadaModel, Now, Open, Recent, TimeZone, WeekHours, BusinessClock, Now (+3 more)

### Community 19 - "Publicaciones y anuncios"
Cohesion: 0.12
Nodes (17): Posts, Post, Body, EventDate, Id, IsPinned, IsPublished, Kind (+9 more)

### Community 20 - "Especificación SDD"
Cohesion: 0.17
Nodes (11): Especificación funcional (SDD) · Fase 1, Fuera de alcance de la Fase 1, M1. Portal público y comunidad, M2. Clases por disciplina, M3. Citas personales con entrenador, M4. Finanzas, M5. Tiempo del personal, M6. Avisos y cuentas (+3 more)

### Community 22 - "Categorías de gasto"
Cohesion: 0.13
Nodes (14): ExpenseCategory, Alquiler, Equipos, Eventos, Marketing, Nomina, Otros, Servicios (+6 more)

### Community 23 - "Verificación en dos pasos (MfaService)"
Cohesion: 0.14
Nodes (6): MfaService, Options, MfaSetup, SecurityOptions, MfaIssuer, RequireMfaForAdmins

### Community 24 - "Panel de administración"
Cohesion: 0.14
Nodes (12): IndexModel, ActiveAthletes, MonthName, OpenShifts, Pending, Rate, SolventAthletes, Staff (+4 more)

### Community 25 - "Resumen mensual consolidado"
Cohesion: 0.31
Nodes (5): ConsolidatedUsd, Net, CurrencyTotals, Net, MonthlySummary

### Community 26 - "Entrenadores públicos y horarios libres"
Cohesion: 0.23
Nodes (5): EntrenadoresModel, Today, TrainerCard, Trainers, SlotOption

### Community 27 - "Reservas de clases"
Cohesion: 0.11
Nodes (17): ClassBookings, ClassBooking, Athlete, AthleteId, ClassSchedule, ClassScheduleId, CreatedAt, Date (+9 more)

### Community 28 - "Jornada del personal (TimeEntry)"
Cohesion: 0.12
Nodes (15): TimeEntries, TimeEntry, Approved, ClockIn, ClockOut, Hours, Id, Notes (+7 more)

### Community 29 - "Perfil de entrenador"
Cohesion: 0.12
Nodes (16): Trainers, TrainerProfile, AcceptsBookings, Availability, Bio, Id, SessionMinutes, Specialty (+8 more)

### Community 31 - "Gastos (Expense)"
Cohesion: 0.15
Nodes (12): Expenses, Expense, Amount, Category, Currency, Date, Description, Id (+4 more)

### Community 32 - "Planes desde appsettings"
Cohesion: 0.06
Nodes (27): MembershipPlans, MembershipPlan, Currency, Description, Id, IsActive, Key, MonthlyFee (+19 more)

### Community 33 - "Membresías"
Cohesion: 0.18
Nodes (10): Memberships, Membership, Athlete, AthleteId, Id, MembershipPlanId, PaidThrough, Plan (+2 more)

### Community 35 - "Identidad visual (DESIGN.md)"
Cohesion: 0.25
Nodes (7): Accesibilidad, Componentes, DESIGN.md · Identidad visual de Tribu Máquinas 360, Logos, Movimiento, Paleta, Tipografía

### Community 38 - "Tasa de cambio Bs/USD"
Cohesion: 0.14
Nodes (13): TasaModel, Current, History, Input, InputModel, Date, Source, VesPerUsd (+5 more)

### Community 39 - "Pruebas de correo"
Cohesion: 0.24
Nodes (7): EmailSender, IsConfigured, TestEnv, ApplicationName, ContentRootFileProvider, ContentRootPath, EnvironmentName

### Community 40 - "Recuperación de contraseña"
Cohesion: 0.25
Nodes (6): OlvideModel, EmailEnabled, Input, InputModel, Email, Sent

### Community 41 - "Cambiar contraseña"
Cohesion: 0.20
Nodes (8): CambiarClaveModel, Done, Input, InputModel, Confirm, Current, Password, Required

### Community 42 - "Comunidad y cumpleaños"
Cohesion: 0.24
Nodes (6): ComunidadModel, Announcements, Birthday, Birthdays, Events, Today

### Community 43 - "Métodos de pago"
Cohesion: 0.29
Nodes (6): PaymentMethod, Efectivo, PagoMovil, PuntoDeVenta, Transferencia, Zelle

### Community 44 - "Formulario de pago"
Cohesion: 0.15
Nodes (12): PaymentConcept, Evento, Mensualidad, Otro, SesionPersonal, InputModel, Amount, Concept (+4 more)

### Community 45 - "Restablecimiento por la administración"
Cohesion: 0.20
Nodes (8): AthleteOnboardingService, LinkValidDays, IEmailSender, IsConfigured, ReviewFixesTests, CapturingEmail, IsConfigured, Sent

### Community 46 - "Portada pública"
Cohesion: 0.13
Nodes (14): PagosModel, Account, History, Input, Rate, IndexModel, ClassCount, Plans (+6 more)

### Community 47 - "Usuarios de prueba (TestData)"
Cohesion: 0.22
Nodes (8): TestDataOptions, EmailDomain, Enabled, Passwords, TestPasswords, Administrador, Atleta, Entrenador

### Community 48 - "Contexto del cliente"
Cohesion: 0.33
Nodes (5): Contexto del cliente (nota de voz, 30/11/2026), Fase 1 (alcance de la tesis), Fase 2 (después), Pedido adicional del desarrollador, Situación actual

### Community 49 - "Edición del horario de clases"
Cohesion: 0.32
Nodes (3): ClassBookingService, Options, ScheduleChange

### Community 50 - "Lector CSV de atletas"
Cohesion: 0.12
Nodes (10): PageLinks, AthleteCsv, AthleteDraft, CsvParseResult, CsvRow, ImportReport, Created, Failed (+2 more)

### Community 52 - "Admin: publicaciones y anuncios"
Cohesion: 0.33
Nodes (3): PublicacionesModel, Input, Items

### Community 53 - "Formulario de registro"
Cohesion: 0.22
Nodes (9): InputModel, AcceptsPrivacy, BirthDate, Confirm, Email, FullName, Password, Phone (+1 more)

### Community 54 - "Vista de pagos del atleta"
Cohesion: 0.40
Nodes (4): Currency, PaymentConcept, PaymentMethod, Tribu360.Web.Pages.Atleta.PagosModel

### Community 55 - "Formatos y etiquetas (Display)"
Cohesion: 0.11
Nodes (12): AppointmentStatus, Cancelada, Completada, Confirmada, NoAsistio, Solicitada, BookingStatus, Asistio (+4 more)

### Community 56 - "Página de seguridad (MFA)"
Cohesion: 0.22
Nodes (8): SeguridadModel, CodesLeft, Enabled, MachineRemembered, RecoveryCodes, Required, RequiredForMe, Setup

### Community 57 - "Vista de gastos"
Cohesion: 0.50
Nodes (3): Currency, ExpenseCategory, Tribu360.Web.Pages.Admin.GastosModel

### Community 58 - "Paso de verificación al ingresar"
Cohesion: 0.22
Nodes (8): VerificarModel, Input, InputModel, Code, RememberMachine, Recovery, Remember, ReturnUrl

### Community 59 - "Configuración de correo"
Cohesion: 0.14
Nodes (11): EmailOptions, FromAddress, FromName, Host, Mode, Password, PickupDirectory, Port (+3 more)

### Community 95 - "Encabezado y pestañas"
Cohesion: 0.17
Nodes (6): PageHeadModel, Tabs, CitasModel, Items, EventosModel, Posts

### Community 96 - "Admin: agregar atletas"
Cohesion: 0.11
Nodes (17): AtletasAltaModel, Access, CreatedName, EmailEnabled, Input, InputModel, BirthDate, Email (+9 more)

### Community 97 - "Conciliación de pagos"
Cohesion: 0.15
Nodes (9): PaymentStatus, Conciliado, Pendiente, Rechazado, PagosModel, Items, Rates, Status (+1 more)

### Community 98 - "Consultas por rol"
Cohesion: 0.15
Nodes (10): QueryExtensions, ApplicationUser, BirthDate, FullName, HourlyRate, IsActive, JoinedOn, MustChangePassword (+2 more)

### Community 99 - "Admin: planes"
Cohesion: 0.28
Nodes (4): PlanesModel, Items, Rate, Row

### Community 100 - "Avisos (Notification)"
Cohesion: 0.17
Nodes (11): Notifications, Notification, Body, CreatedAt, Id, Link, ReadAt, Title (+3 more)

### Community 101 - "Admin: atletas y enlaces de acceso"
Cohesion: 0.13
Nodes (8): AtletasModel, Delivered, EmailEnabled, Items, Plans, Q, Row, Today

### Community 102 - "Modos de correo"
Cohesion: 0.25
Nodes (4): EmailMode, None, Pickup, Smtp

### Community 103 - "Formulario de publicación"
Cohesion: 0.25
Nodes (8): InputModel, Body, EventDate, IsPinned, Kind, Location, Summary, Title

### Community 104 - "Formulario de personal"
Cohesion: 0.29
Nodes (7): InputModel, Email, FullName, HourlyRate, Password, Role, Specialty

### Community 105 - "Monedas y equivalente en Bs"
Cohesion: 0.24
Nodes (4): Currency, USD, VES, RateTable

### Community 106 - "Admin: personal"
Cohesion: 0.22
Nodes (4): EntrenadoresModel, Input, Staff, StaffRow

### Community 107 - "Clases y cuenta del atleta"
Cohesion: 0.29
Nodes (6): ClasesModel, Account, From, Items, Moving, Today

### Community 108 - "Restablecer contraseña"
Cohesion: 0.17
Nodes (9): RestablecerModel, Done, Input, InputModel, Code, Confirm, Email, Password (+1 more)

### Community 110 - "Formulario de clase"
Cohesion: 0.22
Nodes (8): ScheduleInput, Capacity, DayOfWeek, DisciplineId, DurationMinutes, Location, StartTime, TrainerProfileId

### Community 112 - "Página de error"
Cohesion: 0.50
Nodes (3): ErrorModel, Code, RequestId

### Community 125 - "Roles, políticas y límites"
Cohesion: 0.40
Nodes (3): Policies, RateLimits, Roles

### Community 126 - "Reglas de reserva (BookingOptions)"
Cohesion: 0.40
Nodes (5): BookingOptions, ChangeWindowHours, CloseMinutesBefore, MaxDaysAhead, RequireSolvency

## Knowledge Gaps
- **511 isolated node(s):** `Tribu360.Web`, `Input`, `Email`, `Password`, `Remember` (+506 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 756 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **57 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `AppDbContext` connect `DbContext, disciplinas y tasas` to `Espacios de nombres del proyecto`, `Pruebas automatizadas`, `Proveedores de base de datos y README`, `Cita personal con entrenador`, `Disponibilidad del entrenador`, `Admin: clases y citas`, `Pagos (Payment)`, `Citas (Appointment)`, `Horario de clases (ClassSchedule)`, `Reloj del negocio y gastos`, `Publicaciones y anuncios`, `Panel de administración`, `Entrenadores públicos y horarios libres`, `Reservas de clases`, `Jornada del personal (TimeEntry)`, `Perfil de entrenador`, `Gastos (Expense)`, `Planes desde appsettings`, `Membresías`, `Reservas y edición del horario`, `Avisos en el portal`, `Comunidad y cumpleaños`, `Restablecimiento por la administración`, `Portada pública`, `Edición del horario de clases`, `Admin: publicaciones y anuncios`, `Encabezado y pestañas`, `Admin: agregar atletas`, `Conciliación de pagos`, `Consultas por rol`, `Admin: planes`, `Avisos (Notification)`?**
  _High betweenness centrality (0.088) - this node is a cross-community bridge._
- **What connects `Tribu360.Web`, `Input`, `Email` to the rest of the system?**
  _511 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Acciones de páginas (handlers)` be split into smaller, more focused modules?**
  _Cohesion score 0.10588235294117647 - nodes in this community are weakly interconnected._
- **Why does `Payment` connect `Pagos (Payment)` to `Conciliación de pagos`, `Tipos de fecha y hora`, `Consultas por rol`, `Pruebas automatizadas`, `Monedas y equivalente en Bs`, `Métodos de pago`, `Formulario de pago`, `Portada pública`, `DbContext, disciplinas y tasas`, `Publicaciones y anuncios`, `Usuarios, roles y datos iniciales`, `Panel de administración`, `Reservas de clases`?**
  _High betweenness centrality (0.047) - this node is a cross-community bridge._
- **Should `Espacios de nombres del proyecto` be split into smaller, more focused modules?**
  _Cohesion score 0.05474315710536183 - nodes in this community are weakly interconnected._
- **Why does `AgendarModel` connect `Cita personal con entrenador` to `Espacios de nombres del proyecto`, `Tipos de fecha y hora`, `Admin: clases y citas`, `DbContext, disciplinas y tasas`, `Reloj del negocio y gastos`, `Usuarios y MFA`, `Entrenadores públicos y horarios libres`, `Consultas asíncronas de servicios`, `Encabezado y pestañas`?**
  _High betweenness centrality (0.037) - this node is a cross-community bridge._
- **Should `Tipos de fecha y hora` be split into smaller, more focused modules?**
  _Cohesion score 0.0893707033315706 - nodes in this community are weakly interconnected._