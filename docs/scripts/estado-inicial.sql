/* =====================================================================================
   Tribu Máquinas 360 · Volver al estado inicial (SQL Server)
   -------------------------------------------------------------------------------------
   Borra TODA la información de la aplicación: personas, membresías, pagos, gastos,
   tasas, clases, reservas, citas, jornada, publicaciones y avisos.
   Conserva la estructura, el historial de migraciones (__EFMigrationsHistory) y los roles.

   Después de ejecutarlo:
     1. En appsettings.Production.json deja configurado el administrador inicial:
          "Seed": { "AdminEmail": "correo@dominio", "AdminPassword": "contraseña temporal" }
        y quita (o pon en false) "Seed:TestData:Enabled".
     2. Reinicia la aplicación (en SmarterASP: reciclar el sitio). Al arrancar:
          - vuelve a crear los planes desde la sección Plans;
          - crea el administrador con esa contraseña y le EXIGE cambiarla al primer ingreso.
     3. Ingresa, cambia la contraseña y borra Seed:AdminPassword del archivo.

   No se puede deshacer. Haz un respaldo antes (en SmarterASP: Databases → Backup).
   Para ejecutarlo, cambia la línea de confirmación por:  N'BORRAR TODO'
   ===================================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Confirmar nvarchar(40) = N'NO';   -- ← escribe N'BORRAR TODO' para ejecutar

IF @Confirmar <> N'BORRAR TODO'
BEGIN
    RAISERROR(N'No se borró nada. Cambia @Confirmar a N''BORRAR TODO'' para ejecutar el script.', 16, 1);
    RETURN;
END;

BEGIN TRANSACTION;

-- Movimientos y actividad (dependen de personas, clases y planes)
DELETE FROM [Notifications];
DELETE FROM [ClassBookings];
DELETE FROM [Appointments];
DELETE FROM [TimeEntries];
DELETE FROM [Payments];
DELETE FROM [Memberships];
DELETE FROM [Expenses];
DELETE FROM [ExchangeRates];
DELETE FROM [Posts];

-- Horario y catálogo
DELETE FROM [ClassSchedules];
DELETE FROM [Disciplines];
DELETE FROM [AvailabilitySlots];
DELETE FROM [Trainers];
DELETE FROM [MembershipPlans];      -- se vuelven a crear desde appsettings al arrancar

-- Cuentas (Identity). Los roles se conservan.
DELETE FROM [AspNetUserTokens];     -- incluye claves de MFA y códigos de recuperación
DELETE FROM [AspNetUserLogins];
DELETE FROM [AspNetUserClaims];
DELETE FROM [AspNetUserRoles];
DELETE FROM [AspNetUsers];

COMMIT TRANSACTION;

SELECT N'Listo: base vacía. Reinicia la aplicación para crear el administrador inicial.' AS Resultado;
