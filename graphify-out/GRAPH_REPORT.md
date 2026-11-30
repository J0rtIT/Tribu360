# Graph Report - tribu360  (2026-11-30)

## Corpus Check
- cluster-only mode — file stats not available

## Summary
- 1395 nodes · 3343 edges · 130 communities (78 shown, 52 thin omitted)
- Extraction: 89% EXTRACTED · 11% INFERRED · 0% AMBIGUOUS · INFERRED: 364 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `797e80af`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Espacios de nombres del proyecto
- Tipos de fecha y hora
- Pruebas automatizadas
- Ingreso y barra de navegación
- SqliteAppDbContext
- AgendarModel
- Perfiles de ejecución (launchSettings)
- DisponibilidadModel
- ClasesModel
- PageModel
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
- Usuario (ApplicationUser)
- Categorías de gasto
- Agenda del entrenador
- Panel de administración
- Resumen mensual consolidado
- AtletasModel
- Reservas de clases
- Jornada del personal (TimeEntry)
- Perfil de entrenador
- CancellationToken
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
- CorrectionsTests.Admin_created_athlete_gets_membership_invitation_and_can_set_password
- Métodos de pago
- Formulario de pago
- UserManager
- Portada pública
- Marcaje de jornada
- Contexto del cliente
- ClassBookingService
- Lector CSV de atletas
- AthleteOnboardingService.ResetPasswordByAdminAsync
- Formulario de registro
- Base de páginas y gastos
- Vista de pagos del atleta
- Formatos y etiquetas (Display)
- List
- Vista de gastos
- IReadOnlyList
- CorrectionsTests.Pickup_mode_writes_a_real_eml_file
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
- Configuración de correo
- Admin: agregar atletas
- FinanceService
- Modos de correo
- ExchangeRateService
- Avisos (Notification)
- AthleteOnboardingService
- EntrenadoresModel
- Formulario de alta de atleta
- Tribu Máquinas 360 · Portal web informativo y de gestión
- Monedas y equivalente en Bs
- EntrenadoresModel
- Clases y cuenta del atleta
- Restablecer contraseña
- CitasModel
- ScheduleInput
- InputModel
- ProviderTests.Development_uses_sqlite_and_production_uses_sql_server
- AccountEmails
- int
- AtletasAlta.cshtml
- Planes.cshtml
- Tasa.cshtml
- Olvide.cshtml
- Restablecer.cshtml
- Notificaciones.cshtml
- EmailOptionsValidator
- Entities.cs
- PagosModel
- Roles.cs
- BookingOptions
- PasswordGenerator.Generate
- DatabaseSetup.AddTribuDatabase
- CambiarClave.cshtml

## God Nodes (most connected - your core abstractions)
1. `AppDbContext` - 71 edges
2. `Tribu360.Web.Domain` - 54 edges
3. `TestHost` - 53 edges
4. `Tribu360.Web.Services` - 51 edges
5. `ApplicationUser` - 48 edges
6. `Tribu360.Web.Data` - 48 edges
7. `Tribu360.Web.Infrastructure` - 41 edges
8. `Payment` - 36 edges
9. `IBusinessClock` - 35 edges
10. `ClassBookingService` - 31 edges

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

## Communities (130 total, 52 thin omitted)

### Community 1 - "Espacios de nombres del proyecto"
Cohesion: 0.06
Nodes (18): Tribu360.Web.Pages.Personal, Tribu360.Web.Pages.Cuenta, Tribu360.Web.Pages.Admin, Tribu360.Web.Pages.Entrenador, Tribu360.Web.Data, Tribu360.Web.ViewComponents, Tribu360.Web.Pages, Tribu360.Web.Domain (+10 more)

### Community 2 - "Tipos de fecha y hora"
Cohesion: 0.07
Nodes (20): Tribu360.Web.Data.Migrations.Sqlite, Tribu360.Web.Data.Migrations.SqlServer, InitialCreate, Correcciones, ClaveTemporal, SqliteAppDbContextModelSnapshot, InitialCreate, Correcciones (+12 more)

### Community 3 - "Pruebas automatizadas"
Cohesion: 0.12
Nodes (10): PaymentInput, ClassBookingTests, CorrectionsTests, FinanceAndTimeTests, SchedulingTests, FixedClock, Now, TestHost (+2 more)

### Community 4 - "Ingreso y barra de navegación"
Cohesion: 0.22
Nodes (7): IngresarModel, Input, InputModel, Email, Password, Remember, ReturnUrl

### Community 5 - "SqliteAppDbContext"
Cohesion: 0.21
Nodes (7): Base de datos por entorno, Cambios en el modelo, DbProviders, SqliteAppDbContext, SqliteDesignFactory, SqlServerAppDbContext, SqlServerDesignFactory

### Community 6 - "AgendarModel"
Cohesion: 0.14
Nodes (13): AgendarModel, Date, Days, Notes, Slots, Start, TrainerId, TrainerName (+5 more)

### Community 7 - "Perfiles de ejecución (launchSettings)"
Cohesion: 0.09
Nodes (23): ASPNETCORE_ENVIRONMENT, ConnectionStrings__Default, Database__Provider, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser (+15 more)

### Community 8 - "DisponibilidadModel"
Cohesion: 0.11
Nodes (15): DisponibilidadModel, HasProfile, Settings, SettingsInput, AcceptsBookings, Bio, SessionMinutes, Specialty (+7 more)

### Community 9 - "ClasesModel"
Cohesion: 0.18
Nodes (9): ClasesModel, Date, Disciplines, Edit, Input, Now, Roster, Schedules (+1 more)

### Community 10 - "PageModel"
Cohesion: 0.08
Nodes (16): PageLinks, CambiarClaveModel, Done, Input, InputModel, Confirm, Current, Password (+8 more)

### Community 11 - "Paquetes NuGet"
Cohesion: 0.12
Nodes (15): coverlet.collector (6.0.4), MailKit (4.18.2), Microsoft.AspNetCore.Identity.EntityFrameworkCore (10.0.15), Microsoft.AspNetCore.Mvc.Testing (10.0.15), Microsoft.EntityFrameworkCore.Design (10.0.15), Microsoft.EntityFrameworkCore.SqlServer (10.0.15), Microsoft.NET.Test.Sdk (17.14.1), xunit (2.9.3) (+7 more)

### Community 12 - "Pagos (Payment)"
Cohesion: 0.11
Nodes (18): Payments, Payment, Amount, AmountUsd, Athlete, AthleteId, Concept, CreatedAt (+10 more)

### Community 13 - "Vista semanal de clases"
Cohesion: 0.22
Nodes (7): ClasesModel, From, Items, Today, ClassOccurrence, IsFull, Remaining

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

### Community 21 - "Usuario (ApplicationUser)"
Cohesion: 0.15
Nodes (10): QueryExtensions, ApplicationUser, BirthDate, FullName, HourlyRate, IsActive, JoinedOn, MustChangePassword (+2 more)

### Community 22 - "Categorías de gasto"
Cohesion: 0.13
Nodes (14): ExpenseCategory, Alquiler, Equipos, Eventos, Marketing, Nomina, Otros, Servicios (+6 more)

### Community 23 - "Agenda del entrenador"
Cohesion: 0.29
Nodes (6): IndexModel, Items, Now, PendingCount, Profile, TodayCount

### Community 24 - "Panel de administración"
Cohesion: 0.17
Nodes (11): IndexModel, ActiveAthletes, MonthName, OpenShifts, Pending, Rate, SolventAthletes, Staff (+3 more)

### Community 25 - "Resumen mensual consolidado"
Cohesion: 0.31
Nodes (5): ConsolidatedUsd, Net, CurrencyTotals, Net, MonthlySummary

### Community 26 - "AtletasModel"
Cohesion: 0.12
Nodes (8): DbSeeder, AtletasModel, Delivered, EmailEnabled, Items, Plans, Q, Today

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
Nodes (26): MembershipPlans, MembershipPlan, Currency, Description, Id, IsActive, Key, MonthlyFee (+18 more)

### Community 33 - "Membresías"
Cohesion: 0.18
Nodes (10): Memberships, Membership, Athlete, AthleteId, Id, MembershipPlanId, PaidThrough, Plan (+2 more)

### Community 34 - "Reservas y edición del horario"
Cohesion: 0.15
Nodes (3): Result, SchedulingService, TimeTrackingService

### Community 35 - "Identidad visual (DESIGN.md)"
Cohesion: 0.25
Nodes (7): Accesibilidad, Componentes, DESIGN.md · Identidad visual de Tribu Máquinas 360, Logos, Movimiento, Paleta, Tipografía

### Community 36 - "Bloques de disponibilidad"
Cohesion: 0.22
Nodes (9): AvailabilitySlots, AvailabilitySlot, Capacity, DayOfWeek, EndTime, Id, StartTime, TrainerProfile (+1 more)

### Community 37 - "Avisos en el portal"
Cohesion: 0.09
Nodes (7): PublicacionesModel, Input, Items, NotificacionesModel, Items, NotificationService, NotificationBellViewComponent

### Community 38 - "Tasa de cambio Bs/USD"
Cohesion: 0.20
Nodes (9): TasaModel, Current, History, Input, Options, ExchangeRateOptions, DefaultSource, MaxAgeDays (+1 more)

### Community 39 - "Admin: horas del personal"
Cohesion: 0.25
Nodes (6): PersonalModel, Entries, From, Summary, To, StaffHours

### Community 40 - "Recuperación de contraseña"
Cohesion: 0.25
Nodes (6): OlvideModel, EmailEnabled, Input, InputModel, Email, Sent

### Community 41 - "Panel del atleta"
Cohesion: 0.25
Nodes (7): IndexModel, Account, Classes, Name, Pinned, RecentPayments, Upcoming

### Community 42 - "CorrectionsTests.Admin_created_athlete_gets_membership_invitation_and_can_set_password"
Cohesion: 0.12
Nodes (6): AppClaimsPrincipalFactory, IEmailSender, IsConfigured, CapturingEmail, IsConfigured, Sent

### Community 43 - "Métodos de pago"
Cohesion: 0.29
Nodes (6): PaymentMethod, Efectivo, PagoMovil, PuntoDeVenta, Transferencia, Zelle

### Community 44 - "Formulario de pago"
Cohesion: 0.15
Nodes (12): PaymentConcept, Evento, Mensualidad, Otro, SesionPersonal, InputModel, Amount, Concept (+4 more)

### Community 45 - "UserManager"
Cohesion: 0.20
Nodes (6): Program, ReviewFixesTests, AppFactory, CapturingEmail, IsConfigured, Sent

### Community 46 - "Portada pública"
Cohesion: 0.25
Nodes (6): IndexModel, ClassCount, Plans, Posts, Rate, TrainerCount

### Community 47 - "Marcaje de jornada"
Cohesion: 0.29
Nodes (6): JornadaModel, Now, Open, Recent, TimeZone, WeekHours

### Community 48 - "Contexto del cliente"
Cohesion: 0.33
Nodes (5): Contexto del cliente (nota de voz, 30/11/2026), Fase 1 (alcance de la tesis), Fase 2 (después), Pedido adicional del desarrollador, Situación actual

### Community 49 - "ClassBookingService"
Cohesion: 0.30
Nodes (3): ClassBookingService, Options, ScheduleChange

### Community 50 - "Lector CSV de atletas"
Cohesion: 0.23
Nodes (4): AthleteCsv, AthleteDraft, CsvParseResult, CsvRow

### Community 52 - "Formulario de registro"
Cohesion: 0.22
Nodes (9): InputModel, AcceptsPrivacy, BirthDate, Confirm, Email, FullName, Password, Phone (+1 more)

### Community 53 - "Base de páginas y gastos"
Cohesion: 0.25
Nodes (7): AppPageModel, FlashMessage, FlashOk, UserId, GastosModel, Input, Items

### Community 54 - "Vista de pagos del atleta"
Cohesion: 0.40
Nodes (4): Currency, PaymentConcept, PaymentMethod, Tribu360.Web.Pages.Atleta.PagosModel

### Community 55 - "Formatos y etiquetas (Display)"
Cohesion: 0.11
Nodes (12): AppointmentStatus, Cancelada, Completada, Confirmada, NoAsistio, Solicitada, BookingStatus, Asistio (+4 more)

### Community 56 - "List"
Cohesion: 0.15
Nodes (9): PageHeadModel, Tabs, RosterClass, CitasModel, Items, ClasesModel, Date, Now (+1 more)

### Community 57 - "Vista de gastos"
Cohesion: 0.50
Nodes (3): Currency, ExpenseCategory, Tribu360.Web.Pages.Admin.GastosModel

### Community 58 - "IReadOnlyList"
Cohesion: 0.29
Nodes (5): ClassWeekMode, Athlete, Move, Public, ClassWeekModel

### Community 59 - "CorrectionsTests.Pickup_mode_writes_a_real_eml_file"
Cohesion: 0.22
Nodes (7): EmailSender, IsConfigured, TestEnv, ApplicationName, ContentRootFileProvider, ContentRootPath, EnvironmentName

### Community 95 - "Configuración de correo"
Cohesion: 0.18
Nodes (10): EmailOptions, FromAddress, FromName, Host, Mode, Password, PickupDirectory, Port (+2 more)

### Community 96 - "Admin: agregar atletas"
Cohesion: 0.15
Nodes (11): AtletasAltaModel, Access, CreatedName, EmailEnabled, Input, LinkDays, Plans, Report (+3 more)

### Community 97 - "FinanceService"
Cohesion: 0.13
Nodes (9): PaymentStatus, Conciliado, Pendiente, Rechazado, PagosModel, Items, Rates, Status (+1 more)

### Community 98 - "Modos de correo"
Cohesion: 0.22
Nodes (4): EmailMode, None, Pickup, Smtp

### Community 99 - "ExchangeRateService"
Cohesion: 0.18
Nodes (7): PlanesModel, Items, Rate, Row, ExchangeRateService, Options, RateQuote

### Community 100 - "Avisos (Notification)"
Cohesion: 0.22
Nodes (9): Notifications, Notification, Body, CreatedAt, Id, Link, ReadAt, Title (+1 more)

### Community 101 - "AthleteOnboardingService"
Cohesion: 0.19
Nodes (5): AccessLink, AthleteOnboardingService, LinkValidDays, ImportRowResult, PasswordLinkBuilder

### Community 102 - "EntrenadoresModel"
Cohesion: 0.22
Nodes (5): EntrenadoresModel, Today, TrainerCard, Trainers, SlotOption

### Community 103 - "Formulario de alta de atleta"
Cohesion: 0.25
Nodes (8): InputModel, BirthDate, Email, FullName, PaidThrough, Phone, PlanKey, SendInvite

### Community 104 - "Tribu Máquinas 360 · Portal web informativo y de gestión"
Cohesion: 0.18
Nodes (10): Configuración, Créditos, Ejecutar en local, Estructura, Grafo del código (graphify), Producción, Pruebas, SmarterASP.NET (site4now) (+2 more)

### Community 105 - "Monedas y equivalente en Bs"
Cohesion: 0.24
Nodes (4): Currency, USD, VES, RateTable

### Community 106 - "EntrenadoresModel"
Cohesion: 0.14
Nodes (11): EntrenadoresModel, Input, InputModel, Email, FullName, HourlyRate, Password, Role (+3 more)

### Community 107 - "Clases y cuenta del atleta"
Cohesion: 0.22
Nodes (7): ClasesModel, Account, From, Items, Moving, Today, AthleteAccount

### Community 108 - "Restablecer contraseña"
Cohesion: 0.20
Nodes (9): RestablecerModel, Done, Input, InputModel, Code, Confirm, Email, Password (+1 more)

### Community 109 - "CitasModel"
Cohesion: 0.25
Nodes (6): CitasModel, Counts, From, Items, TrainerId, Trainers

### Community 110 - "ScheduleInput"
Cohesion: 0.25
Nodes (8): ScheduleInput, Capacity, DayOfWeek, DisciplineId, DurationMinutes, Location, StartTime, TrainerProfileId

### Community 111 - "InputModel"
Cohesion: 0.25
Nodes (8): InputModel, Body, EventDate, IsPinned, Kind, Location, Summary, Title

### Community 123 - "Entities.cs"
Cohesion: 0.33
Nodes (5): PostKind, Anuncio, Evento, Logro, Noticia

### Community 124 - "PagosModel"
Cohesion: 0.33
Nodes (5): PagosModel, Account, History, Input, Rate

### Community 125 - "Roles.cs"
Cohesion: 0.40
Nodes (3): Policies, RateLimits, Roles

### Community 126 - "BookingOptions"
Cohesion: 0.40
Nodes (5): BookingOptions, ChangeWindowHours, CloseMinutesBefore, MaxDaysAhead, RequireSolvency

## Knowledge Gaps
- **482 isolated node(s):** `Tribu360.Web`, `Done`, `Input`, `Confirm`, `Current` (+477 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 709 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **52 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `AppDbContext` connect `DbContext, disciplinas y tasas` to `DatabaseSetup.AddTribuDatabase`, `Espacios de nombres del proyecto`, `Tipos de fecha y hora`, `Pruebas automatizadas`, `SqliteAppDbContext`, `AgendarModel`, `DisponibilidadModel`, `ClasesModel`, `Pagos (Payment)`, `Citas (Appointment)`, `Horario de clases (ClassSchedule)`, `Publicaciones y anuncios`, `Usuario (ApplicationUser)`, `Agenda del entrenador`, `Panel de administración`, `Reservas de clases`, `Jornada del personal (TimeEntry)`, `Perfil de entrenador`, `Gastos (Expense)`, `Planes desde appsettings`, `Membresías`, `Reservas y edición del horario`, `Bloques de disponibilidad`, `Avisos en el portal`, `Admin: horas del personal`, `Panel del atleta`, `CorrectionsTests.Admin_created_athlete_gets_membership_invitation_and_can_set_password`, `Portada pública`, `Marcaje de jornada`, `ClassBookingService`, `Base de páginas y gastos`, `List`, `Admin: agregar atletas`, `FinanceService`, `ExchangeRateService`, `Avisos (Notification)`, `EntrenadoresModel`, `EntrenadoresModel`, `CitasModel`, `ProviderTests.Development_uses_sqlite_and_production_uses_sql_server`, `PagosModel`?**
  _High betweenness centrality (0.100) - this node is a cross-community bridge._
- **What connects `Tribu360.Web`, `Done`, `Input` to the rest of the system?**
  _482 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Acciones de páginas (handlers)` be split into smaller, more focused modules?**
  _Cohesion score 0.11515151515151516 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUser` connect `Usuario (ApplicationUser)` to `Acciones de páginas (handlers)`, `Tipos de fecha y hora`, `Pruebas automatizadas`, `Ingreso y barra de navegación`, `PageModel`, `Pagos (Payment)`, `Citas (Appointment)`, `DbContext, disciplinas y tasas`, `AtletasModel`, `Reservas de clases`, `Jornada del personal (TimeEntry)`, `Perfil de entrenador`, `Membresías`, `Recuperación de contraseña`, `CorrectionsTests.Admin_created_athlete_gets_membership_invitation_and_can_set_password`, `UserManager`, `AthleteOnboardingService`, `EntrenadoresModel`, `Restablecer contraseña`, `Entities.cs`?**
  _High betweenness centrality (0.059) - this node is a cross-community bridge._
- **Should `Espacios de nombres del proyecto` be split into smaller, more focused modules?**
  _Cohesion score 0.06455379482902418 - nodes in this community are weakly interconnected._
- **Why does `ClasesModel` connect `ClasesModel` to `Acciones de páginas (handlers)`, `Espacios de nombres del proyecto`, `Tipos de fecha y hora`, `CitasModel`, `ScheduleInput`, `DbContext, disciplinas y tasas`, `Horario de clases (ClassSchedule)`, `ClassBookingService`, `Reloj del negocio y gastos`, `Base de páginas y gastos`, `List`, `CancellationToken`?**
  _High betweenness centrality (0.052) - this node is a cross-community bridge._
- **Should `Tipos de fecha y hora` be split into smaller, more focused modules?**
  _Cohesion score 0.07283702213279677 - nodes in this community are weakly interconnected._