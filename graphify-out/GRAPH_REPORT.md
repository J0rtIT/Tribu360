# Graph Report - tribu360  (2026-11-30)

## Corpus Check
- cluster-only mode — file stats not available

## Summary
- 1328 nodes · 3138 edges · 122 communities (69 shown, 53 thin omitted)
- Extraction: 89% EXTRACTED · 11% INFERRED · 0% AMBIGUOUS · INFERRED: 346 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `e4fdb7bb`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Espacios de nombres del proyecto
- Tipos de fecha y hora
- Pruebas automatizadas
- Ingreso y barra de navegación
- README y entornos de base de datos
- Cita personal con entrenador
- Perfiles de ejecución (launchSettings)
- Admin: clases, horario y lista
- Disponibilidad y reglas de horario
- Reloj del negocio en páginas
- Paquetes NuGet
- Pagos
- Vista semanal de clases
- CI GitHub Actions
- Citas
- DbContext, disciplinas y tasas
- Horario de clases (ClassSchedule)
- Reloj del negocio y gastos
- Publicaciones y anuncios
- Especificación SDD
- Usuario (ApplicationUser)
- Monedas y resumen mensual
- Base de páginas y conciliación
- Panel de administración
- Comunidad y cumpleaños
- Admin: atletas y solvencia
- Reservas de clases
- Jornada del personal (TimeEntry)
- Perfil de entrenador
- Gastos
- Planes desde appsettings
- Membresías
- Reservas y edición del horario
- Identidad visual (DESIGN.md)
- Enlaces de contraseña
- Avisos y citas
- Tasa de cambio Bs/USD
- Semanas y resumen de horas
- Recuperación de contraseña
- Panel del atleta
- Datos iniciales (DbSeeder)
- Métodos de pago
- Formulario de pago
- Portada pública
- Jornada y horas del personal
- Contexto del cliente
- Conceptos de pago
- Lector CSV de atletas
- Usuario actual (UserExtensions)
- Estados de pago
- Marcaje de jornada
- Vista de pagos del atleta
- Formatos y etiquetas (Display)
- Lista del día (RosterClass)
- Vista de gastos
- Importación CSV
- Eventos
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
- Pagos y avisos del usuario
- Modos de correo
- Admin: planes
- Avisos (Notification)
- Semana de clases del atleta
- Estados de cita
- Formulario de alta de atleta
- Proveedor de base de datos
- Pruebas de correo
- Formulario de personal
- Clases del atleta
- Restablecer contraseña
- Entorno de pruebas
- Formulario de nueva contraseña
- Formulario de ingreso
- Página de error
- Plantillas de correo
- int
- AtletasAlta.cshtml
- Planes.cshtml
- Tasa.cshtml
- Olvide.cshtml
- Restablecer.cshtml
- Notificaciones.cshtml

## God Nodes (most connected - your core abstractions)
1. `AppDbContext` - 75 edges
2. `TestHost` - 51 edges
3. `Tribu360.Web.Domain` - 51 edges
4. `Tribu360.Web.Services` - 48 edges
5. `Tribu360.Web.Data` - 45 edges
6. `ApplicationUser` - 40 edges
7. `Tribu360.Web.Infrastructure` - 39 edges
8. `Payment` - 35 edges
9. `ClassBookingService` - 31 edges
10. `ClasesModel` - 31 edges

## Surprising Connections (you probably didn't know these)
- `Configuración` --references--> `ExchangeRate`  [INFERRED]
  README.md → src/Tribu360.Web/Domain/Entities.cs
- `Base de datos por entorno` --references--> `SqliteAppDbContext`  [INFERRED]
  README.md → src/Tribu360.Web/Data/ProviderContexts.cs
- `Base de datos por entorno` --references--> `SqlServerAppDbContext`  [INFERRED]
  README.md → src/Tribu360.Web/Data/ProviderContexts.cs
- `TestHost` --references--> `AppDbContext`  [EXTRACTED]
  tests/Tribu360.Tests/TestHost.cs → src/Tribu360.Web/Data/AppDbContext.cs
- `CapturingEmail` --implements--> `IEmailSender`  [EXTRACTED]
  tests/Tribu360.Tests/CorrectionsTests.cs → src/Tribu360.Web/Services/EmailService.cs

## Import Cycles
- None detected.

## Communities (122 total, 53 thin omitted)

### Community 1 - "Espacios de nombres del proyecto"
Cohesion: 0.07
Nodes (19): Tribu360.Web.Pages.Personal, Tribu360.Web.Pages.Cuenta, Tribu360.Web.Pages.Admin, Tribu360.Web.Pages.Entrenador, Tribu360.Web.Data, Tribu360.Web.ViewComponents, Tribu360.Web.Pages, Tribu360.Web.Domain (+11 more)

### Community 2 - "Tipos de fecha y hora"
Cohesion: 0.07
Nodes (29): Tribu360.Web.Data.Migrations.Sqlite, Tribu360.Web.Data.Migrations.SqlServer, InitialCreate, Correcciones, SqliteAppDbContextModelSnapshot, InitialCreate, Correcciones, SqlServerAppDbContextModelSnapshot (+21 more)

### Community 3 - "Pruebas automatizadas"
Cohesion: 0.09
Nodes (14): PaymentInput, NotificationBellViewComponent, ClassBookingTests, CorrectionsTests, CapturingEmail, IsConfigured, Sent, FinanceAndTimeTests (+6 more)

### Community 4 - "Ingreso y barra de navegación"
Cohesion: 0.25
Nodes (4): IngresarModel, Input, ReturnUrl, ApplicationUser

### Community 5 - "README y entornos de base de datos"
Cohesion: 0.06
Nodes (24): Base de datos por entorno, Cambios en el modelo, Configuración, Créditos, Ejecutar en local, Estructura, Grafo del código (graphify), Producción (+16 more)

### Community 6 - "Cita personal con entrenador"
Cohesion: 0.09
Nodes (18): AgendarModel, Date, Days, Notes, Slots, Start, TrainerId, TrainerName (+10 more)

### Community 7 - "Perfiles de ejecución (launchSettings)"
Cohesion: 0.09
Nodes (23): ASPNETCORE_ENVIRONMENT, ConnectionStrings__Default, Database__Provider, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser (+15 more)

### Community 8 - "Admin: clases, horario y lista"
Cohesion: 0.18
Nodes (9): ClasesModel, Date, Disciplines, Edit, Input, Now, Roster, Schedules (+1 more)

### Community 9 - "Disponibilidad y reglas de horario"
Cohesion: 0.05
Nodes (29): DateExtensions, ScheduleInput, Capacity, DayOfWeek, DisciplineId, DurationMinutes, Location, StartTime (+21 more)

### Community 10 - "Reloj del negocio en páginas"
Cohesion: 0.13
Nodes (11): PublicacionesModel, Input, Items, PagosModel, Account, History, Input, Rate (+3 more)

### Community 11 - "Paquetes NuGet"
Cohesion: 0.12
Nodes (14): coverlet.collector (6.0.4), MailKit (4.18.2), Microsoft.AspNetCore.Identity.EntityFrameworkCore (10.0.15), Microsoft.EntityFrameworkCore.Design (10.0.15), Microsoft.EntityFrameworkCore.SqlServer (10.0.15), Microsoft.NET.Test.Sdk (17.14.1), xunit (2.9.3), xunit.runner.visualstudio (3.1.4) (+6 more)

### Community 12 - "Pagos"
Cohesion: 0.11
Nodes (18): Payments, Payment, Amount, AmountUsd, Athlete, AthleteId, Concept, CreatedAt (+10 more)

### Community 13 - "Vista semanal de clases"
Cohesion: 0.22
Nodes (7): ClasesModel, From, Items, Today, ClassOccurrence, IsFull, Remaining

### Community 14 - "CI GitHub Actions"
Cohesion: 0.14
Nodes (13): runs-on, steps, jobs, build, name, on, pull_request, push (+5 more)

### Community 15 - "Citas"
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
Nodes (17): Posts, Post, Body, EventDate, Id, IsPinned, IsPublished, Kind (+9 more)

### Community 20 - "Especificación SDD"
Cohesion: 0.17
Nodes (11): Especificación funcional (SDD) · Fase 1, Fuera de alcance de la Fase 1, M1. Portal público y comunidad, M2. Clases por disciplina, M3. Citas personales con entrenador, M4. Finanzas, M5. Tiempo del personal, M6. Avisos y cuentas (+3 more)

### Community 21 - "Usuario (ApplicationUser)"
Cohesion: 0.11
Nodes (13): QueryExtensions, ApplicationUser, BirthDate, FullName, HourlyRate, IsActive, JoinedOn, ShowBirthday (+5 more)

### Community 22 - "Monedas y resumen mensual"
Cohesion: 0.06
Nodes (26): Currency, USD, VES, ExpenseCategory, Alquiler, Equipos, Eventos, Marketing (+18 more)

### Community 23 - "Base de páginas y conciliación"
Cohesion: 0.14
Nodes (12): AppPageModel, FlashMessage, FlashOk, UserId, CitasModel, Items, IndexModel, Items (+4 more)

### Community 24 - "Panel de administración"
Cohesion: 0.17
Nodes (11): IndexModel, ActiveAthletes, MonthName, OpenShifts, Pending, Rate, SolventAthletes, Staff (+3 more)

### Community 25 - "Comunidad y cumpleaños"
Cohesion: 0.24
Nodes (6): ComunidadModel, Announcements, Birthday, Birthdays, Events, Today

### Community 26 - "Admin: atletas y solvencia"
Cohesion: 0.29
Nodes (6): AtletasModel, Delivered, Items, Plans, Q, Today

### Community 27 - "Reservas de clases"
Cohesion: 0.20
Nodes (10): ClassBookings, ClassBooking, Athlete, AthleteId, ClassSchedule, ClassScheduleId, CreatedAt, Date (+2 more)

### Community 28 - "Jornada del personal (TimeEntry)"
Cohesion: 0.20
Nodes (10): TimeEntries, TimeEntry, Approved, ClockIn, ClockOut, Hours, Id, Notes (+2 more)

### Community 29 - "Perfil de entrenador"
Cohesion: 0.11
Nodes (19): AvailabilitySlots, Trainers, AvailabilitySlot, Capacity, DayOfWeek, EndTime, Id, StartTime (+11 more)

### Community 31 - "Gastos"
Cohesion: 0.22
Nodes (9): Expenses, Expense, Amount, Category, Currency, Date, Description, Id (+1 more)

### Community 32 - "Planes desde appsettings"
Cohesion: 0.05
Nodes (27): MembershipPlans, MembershipPlan, Currency, Description, Id, IsActive, Key, MonthlyFee (+19 more)

### Community 33 - "Membresías"
Cohesion: 0.18
Nodes (10): Memberships, Membership, Athlete, AthleteId, Id, MembershipPlanId, PaidThrough, Plan (+2 more)

### Community 34 - "Reservas y edición del horario"
Cohesion: 0.16
Nodes (3): ClassBookingService, Options, ScheduleChange

### Community 35 - "Identidad visual (DESIGN.md)"
Cohesion: 0.25
Nodes (7): Accesibilidad, Componentes, DESIGN.md · Identidad visual de Tribu Máquinas 360, Logos, Movimiento, Paleta, Tipografía

### Community 36 - "Enlaces de contraseña"
Cohesion: 0.25
Nodes (3): PageLinks, SalirModel, PasswordLinkBuilder

### Community 38 - "Tasa de cambio Bs/USD"
Cohesion: 0.15
Nodes (12): TasaModel, Current, History, Input, Options, ExchangeRateOptions, DefaultSource, MaxAgeDays (+4 more)

### Community 40 - "Recuperación de contraseña"
Cohesion: 0.14
Nodes (10): OlvideModel, EmailEnabled, Input, InputModel, Email, Sent, AthleteOnboardingService, LinkValidDays (+2 more)

### Community 41 - "Panel del atleta"
Cohesion: 0.20
Nodes (8): IndexModel, Account, Classes, Name, Pinned, RecentPayments, Upcoming, AthleteAccount

### Community 43 - "Métodos de pago"
Cohesion: 0.29
Nodes (6): PaymentMethod, Efectivo, PagoMovil, PuntoDeVenta, Transferencia, Zelle

### Community 44 - "Formulario de pago"
Cohesion: 0.29
Nodes (7): InputModel, Amount, Concept, Currency, Method, PaidOn, Reference

### Community 46 - "Portada pública"
Cohesion: 0.29
Nodes (6): IndexModel, ClassCount, Plans, Posts, Rate, TrainerCount

### Community 47 - "Jornada y horas del personal"
Cohesion: 0.13
Nodes (11): PersonalModel, Entries, From, Summary, To, JornadaModel, Now, Open (+3 more)

### Community 48 - "Contexto del cliente"
Cohesion: 0.33
Nodes (5): Contexto del cliente (nota de voz, 30/11/2026), Fase 1 (alcance de la tesis), Fase 2 (después), Pedido adicional del desarrollador, Situación actual

### Community 49 - "Conceptos de pago"
Cohesion: 0.33
Nodes (5): PaymentConcept, Evento, Mensualidad, Otro, SesionPersonal

### Community 50 - "Lector CSV de atletas"
Cohesion: 0.24
Nodes (4): AthleteCsv, AthleteDraft, CsvParseResult, CsvRow

### Community 52 - "Estados de pago"
Cohesion: 0.33
Nodes (4): PaymentStatus, Conciliado, Pendiente, Rechazado

### Community 53 - "Marcaje de jornada"
Cohesion: 0.25
Nodes (3): Result, Result, TimeTrackingService

### Community 54 - "Vista de pagos del atleta"
Cohesion: 0.40
Nodes (4): Currency, PaymentConcept, PaymentMethod, Tribu360.Web.Pages.Atleta.PagosModel

### Community 55 - "Formatos y etiquetas (Display)"
Cohesion: 0.18
Nodes (6): BookingStatus, Asistio, Cancelada, NoAsistio, Reservada, Display

### Community 56 - "Lista del día (RosterClass)"
Cohesion: 0.19
Nodes (7): PageHeadModel, Tabs, RosterClass, ClasesModel, Date, Now, Roster

### Community 57 - "Vista de gastos"
Cohesion: 0.50
Nodes (3): Currency, ExpenseCategory, Tribu360.Web.Pages.Admin.GastosModel

### Community 58 - "Importación CSV"
Cohesion: 0.29
Nodes (4): ImportReport, Created, Failed, ImportRowResult

### Community 95 - "Configuración de correo"
Cohesion: 0.18
Nodes (10): EmailOptions, FromAddress, FromName, Host, Mode, Password, PickupDirectory, Port (+2 more)

### Community 96 - "Admin: agregar atletas"
Cohesion: 0.18
Nodes (9): AtletasAltaModel, Access, CreatedName, EmailEnabled, Input, LinkDays, Plans, Report (+1 more)

### Community 97 - "Pagos y avisos del usuario"
Cohesion: 0.22
Nodes (6): PagosModel, Items, Rates, Status, NotificacionesModel, Items

### Community 98 - "Modos de correo"
Cohesion: 0.22
Nodes (4): EmailMode, None, Pickup, Smtp

### Community 99 - "Admin: planes"
Cohesion: 0.28
Nodes (4): PlanesModel, Items, Rate, Row

### Community 100 - "Avisos (Notification)"
Cohesion: 0.22
Nodes (9): Notifications, Notification, Body, CreatedAt, Id, Link, ReadAt, Title (+1 more)

### Community 101 - "Semana de clases del atleta"
Cohesion: 0.29
Nodes (5): ClassWeekMode, Athlete, Move, Public, ClassWeekModel

### Community 102 - "Estados de cita"
Cohesion: 0.25
Nodes (6): AppointmentStatus, Cancelada, Completada, Confirmada, NoAsistio, Solicitada

### Community 103 - "Formulario de alta de atleta"
Cohesion: 0.25
Nodes (8): InputModel, BirthDate, Email, FullName, PaidThrough, Phone, PlanKey, SendInvite

### Community 105 - "Pruebas de correo"
Cohesion: 0.38
Nodes (3): EmailOptionsValidator, EmailSender, IsConfigured

### Community 106 - "Formulario de personal"
Cohesion: 0.29
Nodes (7): InputModel, Email, FullName, HourlyRate, Password, Role, Specialty

### Community 107 - "Clases del atleta"
Cohesion: 0.29
Nodes (6): ClasesModel, Account, From, Items, Moving, Today

### Community 108 - "Restablecer contraseña"
Cohesion: 0.29
Nodes (4): RestablecerModel, Done, Input, InvalidLink

### Community 109 - "Entorno de pruebas"
Cohesion: 0.33
Nodes (5): TestEnv, ApplicationName, ContentRootFileProvider, ContentRootPath, EnvironmentName

### Community 110 - "Formulario de nueva contraseña"
Cohesion: 0.40
Nodes (5): InputModel, Code, Confirm, Email, Password

### Community 111 - "Formulario de ingreso"
Cohesion: 0.50
Nodes (4): InputModel, Email, Password, Remember

### Community 112 - "Página de error"
Cohesion: 0.50
Nodes (3): ErrorModel, Code, RequestId

## Knowledge Gaps
- **470 isolated node(s):** `Tribu360.Web`, `Input`, `Items`, `Account`, `History` (+465 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 686 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **53 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `AppDbContext` connect `DbContext, disciplinas y tasas` to `Espacios de nombres del proyecto`, `Pruebas automatizadas`, `README y entornos de base de datos`, `Cita personal con entrenador`, `Admin: clases, horario y lista`, `Disponibilidad y reglas de horario`, `Reloj del negocio en páginas`, `Pagos`, `Citas`, `Horario de clases (ClassSchedule)`, `Publicaciones y anuncios`, `Usuario (ApplicationUser)`, `Monedas y resumen mensual`, `Base de páginas y conciliación`, `Panel de administración`, `Comunidad y cumpleaños`, `Admin: atletas y solvencia`, `Reservas de clases`, `Jornada del personal (TimeEntry)`, `Perfil de entrenador`, `Gastos`, `Planes desde appsettings`, `Membresías`, `Reservas y edición del horario`, `Avisos y citas`, `Tasa de cambio Bs/USD`, `Recuperación de contraseña`, `Panel del atleta`, `Datos iniciales (DbSeeder)`, `Portada pública`, `Jornada y horas del personal`, `Marcaje de jornada`, `Lista del día (RosterClass)`, `Eventos`, `Admin: agregar atletas`, `Pagos y avisos del usuario`, `Admin: planes`, `Avisos (Notification)`, `Proveedor de base de datos`?**
  _High betweenness centrality (0.136) - this node is a cross-community bridge._
- **Are the 27 inferred relationships involving `TestHost` (e.g. with `ClassBookingTests.Athlete_without_solvency_cannot_book()` and `ClassBookingTests.Booking_closes_before_class_starts_and_rejects_wrong_weekday()`) actually correct?**
  _`TestHost` has 27 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Tribu360.Web`, `Input`, `Items` to the rest of the system?**
  _470 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Acciones de páginas (handlers)` be split into smaller, more focused modules?**
  _Cohesion score 0.1358974358974359 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUser` connect `Usuario (ApplicationUser)` to `Acciones de páginas (handlers)`, `Tipos de fecha y hora`, `Pruebas automatizadas`, `Ingreso y barra de navegación`, `Reloj del negocio en páginas`, `Pagos`, `Citas`, `DbContext, disciplinas y tasas`, `Publicaciones y anuncios`, `Admin: atletas y solvencia`, `Reservas de clases`, `Jornada del personal (TimeEntry)`, `Perfil de entrenador`, `Membresías`, `Enlaces de contraseña`, `Recuperación de contraseña`, `Datos iniciales (DbSeeder)`, `Alta de atletas y enlaces de acceso`, `Restablecer contraseña`?**
  _High betweenness centrality (0.065) - this node is a cross-community bridge._
- **Should `Espacios de nombres del proyecto` be split into smaller, more focused modules?**
  _Cohesion score 0.07069306930693069 - nodes in this community are weakly interconnected._
- **Why does `ClasesModel` connect `Admin: clases, horario y lista` to `Acciones de páginas (handlers)`, `Espacios de nombres del proyecto`, `Tipos de fecha y hora`, `Pagos y avisos del usuario`, `Reservas y edición del horario`, `README y entornos de base de datos`, `Disponibilidad y reglas de horario`, `Reloj del negocio en páginas`, `DbContext, disciplinas y tasas`, `Horario de clases (ClassSchedule)`, `Lista del día (RosterClass)`, `Consultas asíncronas de servicios`?**
  _High betweenness centrality (0.056) - this node is a cross-community bridge._