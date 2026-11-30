# Graph Report - tribu360  (2026-11-30)

## Corpus Check
- cluster-only mode — file stats not available

## Summary
- 1387 nodes · 3350 edges · 122 communities (70 shown, 52 thin omitted)
- Extraction: 89% EXTRACTED · 11% INFERRED · 0% AMBIGUOUS · INFERRED: 368 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `e964faf8`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Espacios de nombres del proyecto
- Tipos de fecha y hora
- Pruebas automatizadas
- Ingreso y barra de navegación
- Proveedores de base de datos y README
- Cita personal con entrenador
- Perfiles de ejecución (launchSettings)
- Disponibilidad del entrenador
- Admin: clases, horario y lista
- Páginas de cuenta (registro, salir, cambiar clave)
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
- Agenda del entrenador
- Panel de administración
- Resumen mensual consolidado
- Citas (SchedulingService)
- Reservas de clases
- Jornada del personal (TimeEntry)
- Perfil de entrenador
- Días de la semana
- Gastos (Expense)
- Planes desde appsettings
- Membresías
- Reservas y edición del horario
- Identidad visual (DESIGN.md)
- Bloques de disponibilidad
- Avisos en el portal
- Tasa de cambio Bs/USD
- Admin: horas del personal
- Recuperación de contraseña
- Panel del atleta
- Comunidad y cumpleaños
- Métodos de pago
- Formulario de pago
- Restablecimiento por la administración
- Portada pública
- Estados de cita
- Contexto del cliente
- Edición del horario de clases
- Lector CSV de atletas
- Resultado de operaciones (Result)
- Importación CSV
- Gastos
- Vista de pagos del atleta
- Formatos y etiquetas (Display)
- Lista del día (RosterClass)
- Vista de gastos
- Conceptos de pago
- Correo (SMTP y carpeta de recogida)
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
- Formulario de alta de atleta
- Monedas y equivalente en Bs
- Admin: entrenadores
- Clases y cuenta del atleta
- Restablecer contraseña
- Formulario de clase
- int
- AtletasAlta.cshtml
- Planes.cshtml
- Tasa.cshtml
- Olvide.cshtml
- Restablecer.cshtml
- Notificaciones.cshtml
- Tipos de publicación
- Base de páginas y avisos
- Roles, políticas y límites
- Reglas de reserva (BookingOptions)
- CambiarClave.cshtml

## God Nodes (most connected - your core abstractions)
1. `AppDbContext` - 75 edges
2. `Tribu360.Web.Domain` - 54 edges
3. `TestHost` - 53 edges
4. `Tribu360.Web.Services` - 51 edges
5. `ApplicationUser` - 48 edges
6. `Tribu360.Web.Data` - 48 edges
7. `Tribu360.Web.Infrastructure` - 41 edges
8. `IBusinessClock` - 39 edges
9. `Payment` - 36 edges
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

## Communities (122 total, 52 thin omitted)

### Community 1 - "Espacios de nombres del proyecto"
Cohesion: 0.06
Nodes (19): Tribu360.Web.Pages.Personal, Tribu360.Web.Pages.Cuenta, Tribu360.Web.Pages.Admin, Tribu360.Web.Pages.Entrenador, Tribu360.Web.Data, Tribu360.Web.ViewComponents, Tribu360.Web.Pages, Tribu360.Web.Domain (+11 more)

### Community 2 - "Tipos de fecha y hora"
Cohesion: 0.06
Nodes (32): Tribu360.Web.Data.Migrations.Sqlite, Tribu360.Web.Data.Migrations.SqlServer, InitialCreate, Correcciones, ClaveTemporal, SqliteAppDbContextModelSnapshot, InitialCreate, Correcciones (+24 more)

### Community 3 - "Pruebas automatizadas"
Cohesion: 0.15
Nodes (10): PaymentInput, ClassBookingTests, CorrectionsTests, CapturingEmail, IsConfigured, Sent, FinanceAndTimeTests, TestHost (+2 more)

### Community 4 - "Ingreso y barra de navegación"
Cohesion: 0.22
Nodes (7): IngresarModel, Input, InputModel, Email, Password, Remember, ReturnUrl

### Community 5 - "Proveedores de base de datos y README"
Cohesion: 0.06
Nodes (25): Base de datos por entorno, Cambios en el modelo, Configuración, Créditos, Ejecutar en local, Estructura, Grafo del código (graphify), Producción (+17 more)

### Community 6 - "Cita personal con entrenador"
Cohesion: 0.06
Nodes (24): CitasModel, Counts, From, Items, TrainerId, Trainers, AgendarModel, Date (+16 more)

### Community 7 - "Perfiles de ejecución (launchSettings)"
Cohesion: 0.09
Nodes (23): ASPNETCORE_ENVIRONMENT, ConnectionStrings__Default, Database__Provider, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser (+15 more)

### Community 8 - "Disponibilidad del entrenador"
Cohesion: 0.11
Nodes (15): DisponibilidadModel, HasProfile, Settings, SettingsInput, AcceptsBookings, Bio, SessionMinutes, Specialty (+7 more)

### Community 9 - "Admin: clases, horario y lista"
Cohesion: 0.18
Nodes (9): ClasesModel, Date, Disciplines, Edit, Input, Now, Roster, Schedules (+1 more)

### Community 10 - "Páginas de cuenta (registro, salir, cambiar clave)"
Cohesion: 0.08
Nodes (16): PageLinks, CambiarClaveModel, Done, Input, InputModel, Confirm, Current, Password (+8 more)

### Community 11 - "Paquetes NuGet"
Cohesion: 0.12
Nodes (15): coverlet.collector (6.0.4), MailKit (4.18.2), Microsoft.AspNetCore.Identity.EntityFrameworkCore (10.0.15), Microsoft.AspNetCore.Mvc.Testing (10.0.15), Microsoft.EntityFrameworkCore.Design (10.0.15), Microsoft.EntityFrameworkCore.SqlServer (10.0.15), Microsoft.NET.Test.Sdk (17.14.1), xunit (2.9.3) (+7 more)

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
Cohesion: 0.12
Nodes (15): AppDbContext, Disciplines, ExchangeRates, Discipline, Description, Id, IsActive, Name (+7 more)

### Community 17 - "Horario de clases (ClassSchedule)"
Cohesion: 0.14
Nodes (14): ClassSchedules, ClassSchedule, Capacity, DayOfWeek, Discipline, DisciplineId, DurationMinutes, EndTime (+6 more)

### Community 18 - "Reloj del negocio y gastos"
Cohesion: 0.25
Nodes (5): BusinessClock, Now, IBusinessClock, Now, Today

### Community 19 - "Publicaciones y anuncios"
Cohesion: 0.12
Nodes (14): Posts, Post, Body, EventDate, Id, IsPinned, IsPublished, Kind (+6 more)

### Community 20 - "Especificación SDD"
Cohesion: 0.17
Nodes (11): Especificación funcional (SDD) · Fase 1, Fuera de alcance de la Fase 1, M1. Portal público y comunidad, M2. Clases por disciplina, M3. Citas personales con entrenador, M4. Finanzas, M5. Tiempo del personal, M6. Avisos y cuentas (+3 more)

### Community 21 - "Usuarios, roles y datos iniciales"
Cohesion: 0.10
Nodes (11): DbSeeder, ApplicationUser, BirthDate, FullName, HourlyRate, IsActive, JoinedOn, MustChangePassword (+3 more)

### Community 22 - "Categorías de gasto"
Cohesion: 0.25
Nodes (8): ExpenseCategory, Alquiler, Equipos, Eventos, Marketing, Nomina, Otros, Servicios

### Community 23 - "Agenda del entrenador"
Cohesion: 0.29
Nodes (6): IndexModel, Items, Now, PendingCount, Profile, TodayCount

### Community 24 - "Panel de administración"
Cohesion: 0.17
Nodes (11): IndexModel, ActiveAthletes, MonthName, OpenShifts, Pending, Rate, SolventAthletes, Staff (+3 more)

### Community 25 - "Resumen mensual consolidado"
Cohesion: 0.31
Nodes (5): ConsolidatedUsd, Net, CurrencyTotals, Net, MonthlySummary

### Community 27 - "Reservas de clases"
Cohesion: 0.20
Nodes (10): ClassBookings, ClassBooking, Athlete, AthleteId, ClassSchedule, ClassScheduleId, CreatedAt, Date (+2 more)

### Community 28 - "Jornada del personal (TimeEntry)"
Cohesion: 0.20
Nodes (10): TimeEntries, TimeEntry, Approved, ClockIn, ClockOut, Hours, Id, Notes (+2 more)

### Community 29 - "Perfil de entrenador"
Cohesion: 0.20
Nodes (10): Trainers, TrainerProfile, AcceptsBookings, Availability, Bio, Id, SessionMinutes, Specialty (+2 more)

### Community 31 - "Gastos (Expense)"
Cohesion: 0.22
Nodes (9): Expenses, Expense, Amount, Category, Currency, Date, Description, Id (+1 more)

### Community 32 - "Planes desde appsettings"
Cohesion: 0.06
Nodes (27): MembershipPlans, MembershipPlan, Currency, Description, Id, IsActive, Key, MonthlyFee (+19 more)

### Community 33 - "Membresías"
Cohesion: 0.22
Nodes (9): Memberships, Membership, Athlete, AthleteId, Id, MembershipPlanId, PaidThrough, Plan (+1 more)

### Community 35 - "Identidad visual (DESIGN.md)"
Cohesion: 0.25
Nodes (7): Accesibilidad, Componentes, DESIGN.md · Identidad visual de Tribu Máquinas 360, Logos, Movimiento, Paleta, Tipografía

### Community 36 - "Bloques de disponibilidad"
Cohesion: 0.22
Nodes (9): AvailabilitySlots, AvailabilitySlot, Capacity, DayOfWeek, EndTime, Id, StartTime, TrainerProfile (+1 more)

### Community 37 - "Avisos en el portal"
Cohesion: 0.16
Nodes (4): PublicacionesModel, Input, Items, NotificationService

### Community 38 - "Tasa de cambio Bs/USD"
Cohesion: 0.14
Nodes (13): TasaModel, Current, History, Input, Options, ExchangeRateOptions, DefaultSource, MaxAgeDays (+5 more)

### Community 39 - "Admin: horas del personal"
Cohesion: 0.25
Nodes (6): PersonalModel, Entries, From, Summary, To, StaffHours

### Community 40 - "Recuperación de contraseña"
Cohesion: 0.20
Nodes (8): OlvideModel, EmailEnabled, Input, InputModel, Email, Sent, IEmailSender, IsConfigured

### Community 41 - "Panel del atleta"
Cohesion: 0.20
Nodes (8): IndexModel, Account, Classes, Name, Pinned, RecentPayments, Upcoming, AthleteAccount

### Community 42 - "Comunidad y cumpleaños"
Cohesion: 0.24
Nodes (6): ComunidadModel, Announcements, Birthday, Birthdays, Events, Today

### Community 43 - "Métodos de pago"
Cohesion: 0.25
Nodes (6): PaymentMethod, Efectivo, PagoMovil, PuntoDeVenta, Transferencia, Zelle

### Community 44 - "Formulario de pago"
Cohesion: 0.29
Nodes (7): InputModel, Amount, Concept, Currency, Method, PaidOn, Reference

### Community 45 - "Restablecimiento por la administración"
Cohesion: 0.15
Nodes (7): Program, PasswordGenerator, ReviewFixesTests, AppFactory, CapturingEmail, IsConfigured, Sent

### Community 46 - "Portada pública"
Cohesion: 0.20
Nodes (7): IndexModel, ClassCount, Plans, Posts, Rate, TrainerCount, RateQuote

### Community 47 - "Estados de cita"
Cohesion: 0.25
Nodes (6): AppointmentStatus, Cancelada, Completada, Confirmada, NoAsistio, Solicitada

### Community 48 - "Contexto del cliente"
Cohesion: 0.33
Nodes (5): Contexto del cliente (nota de voz, 30/11/2026), Fase 1 (alcance de la tesis), Fase 2 (después), Pedido adicional del desarrollador, Situación actual

### Community 49 - "Edición del horario de clases"
Cohesion: 0.30
Nodes (3): ClassBookingService, Options, ScheduleChange

### Community 50 - "Lector CSV de atletas"
Cohesion: 0.21
Nodes (4): AthleteCsv, AthleteDraft, CsvParseResult, CsvRow

### Community 52 - "Importación CSV"
Cohesion: 0.43
Nodes (4): ImportReport, Created, Failed, ImportRowResult

### Community 53 - "Gastos"
Cohesion: 0.20
Nodes (9): GastosModel, Input, InputModel, Amount, Category, Currency, Date, Description (+1 more)

### Community 54 - "Vista de pagos del atleta"
Cohesion: 0.40
Nodes (4): Currency, PaymentConcept, PaymentMethod, Tribu360.Web.Pages.Atleta.PagosModel

### Community 55 - "Formatos y etiquetas (Display)"
Cohesion: 0.18
Nodes (6): BookingStatus, Asistio, Cancelada, NoAsistio, Reservada, Display

### Community 56 - "Lista del día (RosterClass)"
Cohesion: 0.27
Nodes (5): RosterClass, ClasesModel, Date, Now, Roster

### Community 57 - "Vista de gastos"
Cohesion: 0.50
Nodes (3): Currency, ExpenseCategory, Tribu360.Web.Pages.Admin.GastosModel

### Community 58 - "Conceptos de pago"
Cohesion: 0.33
Nodes (5): PaymentConcept, Evento, Mensualidad, Otro, SesionPersonal

### Community 59 - "Correo (SMTP y carpeta de recogida)"
Cohesion: 0.07
Nodes (23): AccountEmails, EmailMode, None, Pickup, Smtp, EmailOptions, FromAddress, FromName (+15 more)

### Community 96 - "Admin: agregar atletas"
Cohesion: 0.19
Nodes (8): AtletasAltaModel, Access, CreatedName, EmailEnabled, Input, LinkDays, Plans, Report

### Community 97 - "Conciliación de pagos"
Cohesion: 0.16
Nodes (9): PaymentStatus, Conciliado, Pendiente, Rechazado, PagosModel, Items, Rates, Status (+1 more)

### Community 99 - "Admin: planes"
Cohesion: 0.28
Nodes (4): PlanesModel, Items, Rate, Row

### Community 100 - "Avisos (Notification)"
Cohesion: 0.22
Nodes (9): Notifications, Notification, Body, CreatedAt, Id, Link, ReadAt, Title (+1 more)

### Community 101 - "Admin: atletas y enlaces de acceso"
Cohesion: 0.12
Nodes (12): AtletasModel, Delivered, EmailEnabled, Items, Plans, Q, Row, Today (+4 more)

### Community 103 - "Formulario de alta de atleta"
Cohesion: 0.25
Nodes (8): InputModel, BirthDate, Email, FullName, PaidThrough, Phone, PlanKey, SendInvite

### Community 105 - "Monedas y equivalente en Bs"
Cohesion: 0.40
Nodes (3): Currency, USD, VES

### Community 106 - "Admin: entrenadores"
Cohesion: 0.15
Nodes (11): EntrenadoresModel, Input, InputModel, Email, FullName, HourlyRate, Password, Role (+3 more)

### Community 107 - "Clases y cuenta del atleta"
Cohesion: 0.29
Nodes (6): ClasesModel, Account, From, Items, Moving, Today

### Community 108 - "Restablecer contraseña"
Cohesion: 0.12
Nodes (9): RestablecerModel, Done, Input, InputModel, Code, Confirm, Email, Password (+1 more)

### Community 110 - "Formulario de clase"
Cohesion: 0.25
Nodes (8): ScheduleInput, Capacity, DayOfWeek, DisciplineId, DurationMinutes, Location, StartTime, TrainerProfileId

### Community 123 - "Tipos de publicación"
Cohesion: 0.33
Nodes (5): PostKind, Anuncio, Evento, Logro, Noticia

### Community 124 - "Base de páginas y avisos"
Cohesion: 0.13
Nodes (13): AppPageModel, FlashMessage, FlashOk, UserId, CitasModel, Items, PagosModel, Account (+5 more)

### Community 125 - "Roles, políticas y límites"
Cohesion: 0.40
Nodes (3): Policies, RateLimits, Roles

### Community 126 - "Reglas de reserva (BookingOptions)"
Cohesion: 0.40
Nodes (5): BookingOptions, ChangeWindowHours, CloseMinutesBefore, MaxDaysAhead, RequireSolvency

## Knowledge Gaps
- **482 isolated node(s):** `Tribu360.Web`, `Done`, `Input`, `Confirm`, `Current` (+477 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 702 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **52 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `AppDbContext` connect `DbContext, disciplinas y tasas` to `Espacios de nombres del proyecto`, `Pruebas automatizadas`, `Proveedores de base de datos y README`, `Cita personal con entrenador`, `Disponibilidad del entrenador`, `Admin: clases, horario y lista`, `Pagos (Payment)`, `Citas (Appointment)`, `Horario de clases (ClassSchedule)`, `Publicaciones y anuncios`, `Usuarios, roles y datos iniciales`, `Agenda del entrenador`, `Panel de administración`, `Citas (SchedulingService)`, `Reservas de clases`, `Jornada del personal (TimeEntry)`, `Perfil de entrenador`, `Gastos (Expense)`, `Planes desde appsettings`, `Membresías`, `Reservas y edición del horario`, `Bloques de disponibilidad`, `Avisos en el portal`, `Tasa de cambio Bs/USD`, `Admin: horas del personal`, `Panel del atleta`, `Comunidad y cumpleaños`, `Portada pública`, `Edición del horario de clases`, `Gastos`, `Lista del día (RosterClass)`, `Admin: agregar atletas`, `Conciliación de pagos`, `Consultas por rol`, `Admin: planes`, `Avisos (Notification)`, `Admin: atletas y enlaces de acceso`, `Admin: entrenadores`, `Base de páginas y avisos`?**
  _High betweenness centrality (0.118) - this node is a cross-community bridge._
- **What connects `Tribu360.Web`, `Done`, `Input` to the rest of the system?**
  _482 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Acciones de páginas (handlers)` be split into smaller, more focused modules?**
  _Cohesion score 0.089738430583501 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUser` connect `Usuarios, roles y datos iniciales` to `Tipos de fecha y hora`, `Pruebas automatizadas`, `Ingreso y barra de navegación`, `Páginas de cuenta (registro, salir, cambiar clave)`, `Pagos (Payment)`, `Citas (Appointment)`, `DbContext, disciplinas y tasas`, `Reservas de clases`, `Jornada del personal (TimeEntry)`, `Perfil de entrenador`, `Membresías`, `Tasa de cambio Bs/USD`, `Recuperación de contraseña`, `Restablecimiento por la administración`, `Lector CSV de atletas`, `Consultas por rol`, `Admin: atletas y enlaces de acceso`, `Admin: entrenadores`, `Restablecer contraseña`, `Tipos de publicación`?**
  _High betweenness centrality (0.078) - this node is a cross-community bridge._
- **Should `Espacios de nombres del proyecto` be split into smaller, more focused modules?**
  _Cohesion score 0.06258043758043758 - nodes in this community are weakly interconnected._
- **Why does `IBusinessClock` connect `Reloj del negocio y gastos` to `Tipos de fecha y hora`, `Proveedores de base de datos y README`, `Cita personal con entrenador`, `Admin: clases, horario y lista`, `Páginas de cuenta (registro, salir, cambiar clave)`, `Vista semanal de clases`, `Usuarios, roles y datos iniciales`, `Agenda del entrenador`, `Panel de administración`, `Citas (SchedulingService)`, `Reservas y edición del horario`, `Avisos en el portal`, `Tasa de cambio Bs/USD`, `Admin: horas del personal`, `Panel del atleta`, `Comunidad y cumpleaños`, `Edición del horario de clases`, `Gastos`, `Lista del día (RosterClass)`, `Admin: agregar atletas`, `Conciliación de pagos`, `Admin: planes`, `Admin: atletas y enlaces de acceso`, `Admin: entrenadores`, `Clases y cuenta del atleta`, `Base de páginas y avisos`?**
  _High betweenness centrality (0.045) - this node is a cross-community bridge._
- **Should `Tipos de fecha y hora` be split into smaller, more focused modules?**
  _Cohesion score 0.05671466353217749 - nodes in this community are weakly interconnected._