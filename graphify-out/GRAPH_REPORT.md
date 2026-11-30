# Graph Report - tribu360  (2026-11-30)

## Corpus Check
- cluster-only mode — file stats not available

## Summary
- 1507 nodes · 3694 edges · 125 communities (73 shown, 52 thin omitted)
- Extraction: 89% EXTRACTED · 11% INFERRED · 0% AMBIGUOUS · INFERRED: 404 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `0769cb70`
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
- Admin: clases, horario y lista
- Ingreso
- Paquetes NuGet
- Pagos (Payment)
- Base de páginas (avisos Flash)
- CI GitHub Actions
- Citas (Appointment)
- DbContext, disciplinas y tasas
- Horario de clases (ClassSchedule)
- Reloj del negocio y gastos
- Publicaciones y anuncios
- Especificación SDD
- CitasModel
- Categorías de gasto
- Verificación en dos pasos (MFA)
- Panel de administración
- Resumen mensual consolidado
- Entrenadores públicos y horarios libres
- Reservas de clases
- Jornada del personal (TimeEntry)
- Perfil de entrenador
- Gastos (Expense)
- Planes desde appsettings
- Membresías
- Reservas y edición del horario
- Identidad visual (DESIGN.md)
- AppointmentStatus
- Avisos en el portal
- Tasa de cambio Bs/USD
- PersonalModel
- Recuperación de contraseña
- Cambiar contraseña
- Comunidad y cumpleaños
- Métodos de pago
- Formulario de pago
- Restablecimiento por la administración
- IndexModel
- Usuarios de prueba (TestData)
- Contexto del cliente
- Edición del horario de clases
- Lector CSV de atletas
- IndexModel
- Admin: publicaciones y anuncios
- IndexModel
- Vista de pagos del atleta
- Formatos y etiquetas (Display)
- JornadaModel
- Vista de gastos
- Paso de verificación al ingresar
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
- PaymentConcept
- Estados de pago y publicaciones
- Consultas por rol
- Admin: planes
- Avisos (Notification)
- Admin: atletas y enlaces de acceso
- SettingsInput
- Admin: personal
- Monedas y equivalente en Bs
- Pagos y clases del atleta
- Restablecer contraseña
- Plantillas de correo
- Redirección según rol
- Páginas sin sesión y enlaces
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
1. `AppDbContext` - 79 edges
2. `ApplicationUser` - 62 edges
3. `Tribu360.Web.Domain` - 59 edges
4. `Tribu360.Web.Services` - 57 edges
5. `TestHost` - 53 edges
6. `Tribu360.Web.Data` - 50 edges
7. `Tribu360.Web.Infrastructure` - 44 edges
8. `IBusinessClock` - 40 edges
9. `Result` - 38 edges
10. `Payment` - 36 edges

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

## Communities (125 total, 52 thin omitted)

### Community 1 - "Espacios de nombres del proyecto"
Cohesion: 0.06
Nodes (21): Tribu360.Web.Pages.Personal, Tribu360.Web.Pages.Cuenta, Tribu360.Web.Pages.Admin, Tribu360.Web.Pages.Entrenador, Tribu360.Web.Data, Tribu360.Web.ViewComponents, Tribu360.Web.Pages, Tribu360.Web.Domain (+13 more)

### Community 2 - "Tipos de fecha y hora"
Cohesion: 0.06
Nodes (36): Tribu360.Web.Data.Migrations.Sqlite, Tribu360.Web.Data.Migrations.SqlServer, InitialCreate, Correcciones, ClaveTemporal, SqliteAppDbContextModelSnapshot, InitialCreate, Correcciones (+28 more)

### Community 3 - "Pruebas automatizadas"
Cohesion: 0.09
Nodes (13): FinanceService, PaymentInput, NotificationBellViewComponent, ClassBookingTests, CorrectionsTests, CapturingEmail, IsConfigured, Sent (+5 more)

### Community 4 - "App de prueba y pruebas de seguridad"
Cohesion: 0.12
Nodes (8): Program, AppFactory, SecurityTests, TestApp, AdminPassword, AthletePassword, DbFile, TrainerPassword

### Community 5 - "Proveedores de base de datos y README"
Cohesion: 0.07
Nodes (22): Base de datos por entorno, Cambios en el modelo, Configuración, Créditos, Ejecutar en local, Estructura, Grafo del código (graphify), Producción (+14 more)

### Community 6 - "Cita personal con entrenador"
Cohesion: 0.14
Nodes (13): AgendarModel, Date, Days, Notes, Slots, Start, TrainerId, TrainerName (+5 more)

### Community 7 - "Perfiles de ejecución (launchSettings)"
Cohesion: 0.09
Nodes (23): ASPNETCORE_ENVIRONMENT, ConnectionStrings__Default, Database__Provider, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser (+15 more)

### Community 8 - "Disponibilidad del entrenador"
Cohesion: 0.12
Nodes (13): AvailabilitySlot, Capacity, DayOfWeek, EndTime, Id, StartTime, TrainerProfile, TrainerProfileId (+5 more)

### Community 9 - "Admin: clases, horario y lista"
Cohesion: 0.07
Nodes (23): DateExtensions, RosterClass, ClasesModel, Date, Disciplines, Edit, Input, Now (+15 more)

### Community 10 - "Ingreso"
Cohesion: 0.22
Nodes (7): IngresarModel, Input, InputModel, Email, Password, Remember, ReturnUrl

### Community 11 - "Paquetes NuGet"
Cohesion: 0.11
Nodes (16): coverlet.collector (6.0.4), MailKit (4.18.2), Microsoft.AspNetCore.Identity.EntityFrameworkCore (10.0.15), Microsoft.AspNetCore.Mvc.Testing (10.0.15), Microsoft.EntityFrameworkCore.Design (10.0.15), Microsoft.EntityFrameworkCore.SqlServer (10.0.15), Microsoft.NET.Test.Sdk (17.14.1), QRCoder (1.9.0) (+8 more)

### Community 12 - "Pagos (Payment)"
Cohesion: 0.12
Nodes (17): Payment, Amount, AmountUsd, Athlete, AthleteId, Concept, CreatedAt, Currency (+9 more)

### Community 13 - "Base de páginas (avisos Flash)"
Cohesion: 0.22
Nodes (8): AppPageModel, FlashMessage, FlashOk, UserId, PagosModel, Items, Rates, Status

### Community 14 - "CI GitHub Actions"
Cohesion: 0.14
Nodes (13): runs-on, steps, jobs, build, name, on, pull_request, push (+5 more)

### Community 15 - "Citas (Appointment)"
Cohesion: 0.14
Nodes (14): Appointments, Appointment, Athlete, AthleteId, BlocksSlot, CancelReason, CreatedAt, End (+6 more)

### Community 16 - "DbContext, disciplinas y tasas"
Cohesion: 0.11
Nodes (17): AppDbContext, AvailabilitySlots, Disciplines, ExchangeRates, Payments, Discipline, Description, Id (+9 more)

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

### Community 21 - "CitasModel"
Cohesion: 0.25
Nodes (6): CitasModel, Counts, From, Items, TrainerId, Trainers

### Community 22 - "Categorías de gasto"
Cohesion: 0.14
Nodes (14): ExpenseCategory, Alquiler, Equipos, Eventos, Marketing, Nomina, Otros, Servicios (+6 more)

### Community 23 - "Verificación en dos pasos (MFA)"
Cohesion: 0.05
Nodes (26): ClassWeekMode, Athlete, Move, Public, ClassWeekModel, ClasesModel, From, Items (+18 more)

### Community 24 - "Panel de administración"
Cohesion: 0.17
Nodes (11): IndexModel, ActiveAthletes, MonthName, OpenShifts, Pending, Rate, SolventAthletes, Staff (+3 more)

### Community 25 - "Resumen mensual consolidado"
Cohesion: 0.31
Nodes (5): ConsolidatedUsd, Net, CurrencyTotals, Net, MonthlySummary

### Community 26 - "Entrenadores públicos y horarios libres"
Cohesion: 0.23
Nodes (5): EntrenadoresModel, Today, TrainerCard, Trainers, SlotOption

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

### Community 34 - "Reservas y edición del horario"
Cohesion: 0.13
Nodes (4): Result, Result, SchedulingService, TimeTrackingService

### Community 35 - "Identidad visual (DESIGN.md)"
Cohesion: 0.25
Nodes (7): Accesibilidad, Componentes, DESIGN.md · Identidad visual de Tribu Máquinas 360, Logos, Movimiento, Paleta, Tipografía

### Community 36 - "AppointmentStatus"
Cohesion: 0.25
Nodes (6): AppointmentStatus, Cancelada, Completada, Confirmada, NoAsistio, Solicitada

### Community 37 - "Avisos en el portal"
Cohesion: 0.18
Nodes (3): NotificacionesModel, Items, NotificationService

### Community 38 - "Tasa de cambio Bs/USD"
Cohesion: 0.12
Nodes (14): TasaModel, Current, History, Input, Options, ExchangeRateOptions, DefaultSource, MaxAgeDays (+6 more)

### Community 39 - "PersonalModel"
Cohesion: 0.25
Nodes (6): PersonalModel, Entries, From, Summary, To, StaffHours

### Community 40 - "Recuperación de contraseña"
Cohesion: 0.15
Nodes (10): OlvideModel, EmailEnabled, Input, InputModel, Email, Sent, AthleteOnboardingService, LinkValidDays (+2 more)

### Community 41 - "Cambiar contraseña"
Cohesion: 0.12
Nodes (11): CambiarClaveModel, Done, Input, InputModel, Confirm, Current, Password, Required (+3 more)

### Community 42 - "Comunidad y cumpleaños"
Cohesion: 0.24
Nodes (6): ComunidadModel, Announcements, Birthday, Birthdays, Events, Today

### Community 43 - "Métodos de pago"
Cohesion: 0.29
Nodes (6): PaymentMethod, Efectivo, PagoMovil, PuntoDeVenta, Transferencia, Zelle

### Community 44 - "Formulario de pago"
Cohesion: 0.29
Nodes (7): InputModel, Amount, Concept, Currency, Method, PaidOn, Reference

### Community 45 - "Restablecimiento por la administración"
Cohesion: 0.35
Nodes (4): ReviewFixesTests, CapturingEmail, IsConfigured, Sent

### Community 46 - "IndexModel"
Cohesion: 0.29
Nodes (6): IndexModel, ClassCount, Plans, Posts, Rate, TrainerCount

### Community 47 - "Usuarios de prueba (TestData)"
Cohesion: 0.17
Nodes (9): DbSeeder, TestDataOptions, EmailDomain, Enabled, Passwords, TestPasswords, Administrador, Atleta (+1 more)

### Community 48 - "Contexto del cliente"
Cohesion: 0.33
Nodes (5): Contexto del cliente (nota de voz, 30/11/2026), Fase 1 (alcance de la tesis), Fase 2 (después), Pedido adicional del desarrollador, Situación actual

### Community 49 - "Edición del horario de clases"
Cohesion: 0.28
Nodes (3): ClassBookingService, Options, ScheduleChange

### Community 50 - "Lector CSV de atletas"
Cohesion: 0.07
Nodes (24): AtletasAltaModel, Access, CreatedName, EmailEnabled, Input, InputModel, BirthDate, Email (+16 more)

### Community 51 - "IndexModel"
Cohesion: 0.25
Nodes (7): IndexModel, Account, Classes, Name, Pinned, RecentPayments, Upcoming

### Community 52 - "Admin: publicaciones y anuncios"
Cohesion: 0.33
Nodes (3): PublicacionesModel, Input, Items

### Community 53 - "IndexModel"
Cohesion: 0.29
Nodes (6): IndexModel, Items, Now, PendingCount, Profile, TodayCount

### Community 54 - "Vista de pagos del atleta"
Cohesion: 0.40
Nodes (4): Currency, PaymentConcept, PaymentMethod, Tribu360.Web.Pages.Atleta.PagosModel

### Community 55 - "Formatos y etiquetas (Display)"
Cohesion: 0.17
Nodes (6): BookingStatus, Asistio, Cancelada, NoAsistio, Reservada, Display

### Community 56 - "JornadaModel"
Cohesion: 0.29
Nodes (6): JornadaModel, Now, Open, Recent, TimeZone, WeekHours

### Community 57 - "Vista de gastos"
Cohesion: 0.50
Nodes (3): Currency, ExpenseCategory, Tribu360.Web.Pages.Admin.GastosModel

### Community 58 - "Paso de verificación al ingresar"
Cohesion: 0.22
Nodes (8): VerificarModel, Input, InputModel, Code, RememberMachine, Recovery, Remember, ReturnUrl

### Community 59 - "Correo (SMTP y carpeta de recogida)"
Cohesion: 0.07
Nodes (22): EmailMode, None, Pickup, Smtp, EmailOptions, FromAddress, FromName, Host (+14 more)

### Community 95 - "Encabezado y pestañas"
Cohesion: 0.17
Nodes (7): PageHeadModel, Tabs, GastosModel, Input, Items, CitasModel, Items

### Community 96 - "PaymentConcept"
Cohesion: 0.33
Nodes (5): PaymentConcept, Evento, Mensualidad, Otro, SesionPersonal

### Community 97 - "Estados de pago y publicaciones"
Cohesion: 0.18
Nodes (9): PaymentStatus, Conciliado, Pendiente, Rechazado, PostKind, Anuncio, Evento, Logro (+1 more)

### Community 98 - "Consultas por rol"
Cohesion: 0.10
Nodes (11): QueryExtensions, ApplicationUser, BirthDate, FullName, HourlyRate, IsActive, JoinedOn, MustChangePassword (+3 more)

### Community 99 - "Admin: planes"
Cohesion: 0.28
Nodes (4): PlanesModel, Items, Rate, Row

### Community 100 - "Avisos (Notification)"
Cohesion: 0.22
Nodes (9): Notifications, Notification, Body, CreatedAt, Id, Link, ReadAt, Title (+1 more)

### Community 101 - "Admin: atletas y enlaces de acceso"
Cohesion: 0.20
Nodes (8): AtletasModel, Delivered, EmailEnabled, Items, Plans, Q, Row, Today

### Community 102 - "SettingsInput"
Cohesion: 0.40
Nodes (5): SettingsInput, AcceptsBookings, Bio, SessionMinutes, Specialty

### Community 104 - "Admin: personal"
Cohesion: 0.14
Nodes (11): EntrenadoresModel, Input, InputModel, Email, FullName, HourlyRate, Password, Role (+3 more)

### Community 105 - "Monedas y equivalente en Bs"
Cohesion: 0.24
Nodes (4): Currency, USD, VES, RateTable

### Community 107 - "Pagos y clases del atleta"
Cohesion: 0.13
Nodes (12): ClasesModel, Account, From, Items, Moving, Today, PagosModel, Account (+4 more)

### Community 108 - "Restablecer contraseña"
Cohesion: 0.17
Nodes (9): RestablecerModel, Done, Input, InputModel, Code, Confirm, Email, Password (+1 more)

### Community 112 - "Páginas sin sesión y enlaces"
Cohesion: 0.17
Nodes (6): PageLinks, SalirModel, ErrorModel, Code, RequestId, PasswordLinkBuilder

### Community 125 - "Roles, políticas y límites"
Cohesion: 0.40
Nodes (3): Policies, RateLimits, Roles

### Community 126 - "Reglas de reserva (BookingOptions)"
Cohesion: 0.40
Nodes (5): BookingOptions, ChangeWindowHours, CloseMinutesBefore, MaxDaysAhead, RequireSolvency

## Knowledge Gaps
- **511 isolated node(s):** `Tribu360.Web`, `Input`, `Email`, `Password`, `Remember` (+506 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 749 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **52 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `AppDbContext` connect `DbContext, disciplinas y tasas` to `Espacios de nombres del proyecto`, `Pruebas automatizadas`, `App de prueba y pruebas de seguridad`, `Proveedores de base de datos y README`, `Cita personal con entrenador`, `Disponibilidad del entrenador`, `Admin: clases, horario y lista`, `Pagos (Payment)`, `Base de páginas (avisos Flash)`, `Citas (Appointment)`, `Horario de clases (ClassSchedule)`, `Publicaciones y anuncios`, `CitasModel`, `Panel de administración`, `Entrenadores públicos y horarios libres`, `Reservas de clases`, `Jornada del personal (TimeEntry)`, `Perfil de entrenador`, `Gastos (Expense)`, `Planes desde appsettings`, `Membresías`, `Reservas y edición del horario`, `Avisos en el portal`, `Tasa de cambio Bs/USD`, `PersonalModel`, `Recuperación de contraseña`, `Comunidad y cumpleaños`, `IndexModel`, `Usuarios de prueba (TestData)`, `Edición del horario de clases`, `Lector CSV de atletas`, `IndexModel`, `Admin: publicaciones y anuncios`, `IndexModel`, `JornadaModel`, `Encabezado y pestañas`, `Consultas por rol`, `Admin: planes`, `Avisos (Notification)`, `Admin: atletas y enlaces de acceso`, `Admin: personal`, `Pagos y clases del atleta`?**
  _High betweenness centrality (0.128) - this node is a cross-community bridge._
- **Are the 3 inferred relationships involving `ApplicationUser` (e.g. with `EntrenadoresModel.OnPostAsync()` and `RegistroModel.OnPostAsync()`) actually correct?**
  _`ApplicationUser` has 3 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Tribu360.Web`, `Input`, `Email` to the rest of the system?**
  _511 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Acciones de páginas (handlers)` be split into smaller, more focused modules?**
  _Cohesion score 0.08383838383838384 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUser` connect `Consultas por rol` to `Acciones de páginas (handlers)`, `Tipos de fecha y hora`, `Pruebas automatizadas`, `App de prueba y pruebas de seguridad`, `Ingreso`, `Pagos (Payment)`, `Citas (Appointment)`, `DbContext, disciplinas y tasas`, `Verificación en dos pasos (MFA)`, `Reservas de clases`, `Jornada del personal (TimeEntry)`, `Perfil de entrenador`, `Consultas asíncronas de servicios`, `Membresías`, `Reservas y edición del horario`, `Tasa de cambio Bs/USD`, `Recuperación de contraseña`, `Cambiar contraseña`, `Restablecimiento por la administración`, `Usuarios de prueba (TestData)`, `Lector CSV de atletas`, `Paso de verificación al ingresar`, `Estados de pago y publicaciones`, `Admin: atletas y enlaces de acceso`, `Admin: personal`, `Restablecer contraseña`, `Plantillas de correo`, `Páginas sin sesión y enlaces`?**
  _High betweenness centrality (0.053) - this node is a cross-community bridge._
- **Should `Espacios de nombres del proyecto` be split into smaller, more focused modules?**
  _Cohesion score 0.05704169944925256 - nodes in this community are weakly interconnected._
- **Why does `ClasesModel` connect `Admin: clases, horario y lista` to `Acciones de páginas (handlers)`, `Espacios de nombres del proyecto`, `Tipos de fecha y hora`, `Base de páginas (avisos Flash)`, `DbContext, disciplinas y tasas`, `Horario de clases (ClassSchedule)`, `Edición del horario de clases`, `Reloj del negocio y gastos`, `CitasModel`, `Consultas asíncronas de servicios`, `Encabezado y pestañas`?**
  _High betweenness centrality (0.044) - this node is a cross-community bridge._