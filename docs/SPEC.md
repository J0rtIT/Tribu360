# Especificación funcional (SDD) · Fase 1

Spec-first, como plantea el TEG: primero se especifica y después se implementa. Las fuentes son el Capítulo I y el Capítulo IV del TEG, la nota de voz del cliente (`CONTEXTO-CLIENTE.md`) y el pedido del desarrollador.

## Roles (RBAC)

| Rol | Puede |
|---|---|
| **Atleta** | Registrarse; ver su solvencia; apartar, cancelar y cambiar cupos en clases; pedir citas personales con entrenadores; reportar pagos; ver la comunidad. |
| **Entrenador** | Ver su agenda de citas y confirmarlas o cerrarlas; ver sus clases y marcar asistencia; definir su disponibilidad; marcar entrada y salida. |
| **Administrador** | Todo lo operativo: clases y disciplinas, conciliación de pagos, gastos, planes y solvencia, horas del personal, alta de personal, publicaciones y anuncios. |

## Módulos y reglas

### M1. Portal público y comunidad
- Portada, horario de clases, entrenadores con sus días de atención y eventos.
- **Comunidad** (requiere sesión): anuncios con fijado, cumpleaños del mes y próximos eventos.
- Un cumpleaños se muestra solo si el atleta lo autorizó al registrarse, y aparece con día, mes y nombre más inicial del apellido, nunca el año.

### M2. Clases por disciplina
- La administración crea disciplinas (TRX, Funcional, HIIT…) y clases recurrentes con día, hora, duración, cupo, entrenador y lugar.
- Para apartar un cupo deben cumplirse estas condiciones:
  - La clase existe ese día.
  - Faltan al menos `Booking:CloseMinutesBefore` minutos para el inicio (30 por defecto).
  - La fecha está dentro de `Booking:MaxDaysAhead` días (14 por defecto).
  - El atleta está solvente y su solvencia cubre la fecha de la clase, si `Booking:RequireSolvency` está activo.
  - El atleta no tiene ya cupo en esa clase ni otra clase que se cruce en horario.
  - Quedan cupos.
- Cancelar o cambiar solo se permite hasta `Booking:ChangeWindowHours` antes del inicio (2 h por defecto).
- **Cambiar** es una operación atómica: si la nueva clase no se puede tomar, la reserva original se mantiene.
- Asistencia: el entrenador de la clase o la administración la marcan cuando la clase ya empezó.

### M3. Citas personales con entrenador
- Cada entrenador define bloques semanales con cupo y la duración de su sesión.
- Los horarios libres se calculan dividiendo cada bloque en sesiones y descontando las citas activas y el margen mínimo (`Scheduling:MinLeadMinutes`).
- El atleta no puede tener dos citas a la misma hora.
- Estados: Solicitada → Confirmada → Completada o No asistió, y Cancelada desde Solicitada o Confirmada.

### M4. Finanzas
- El atleta reporta un pago con monto, moneda (USD o Bs.), método (pago móvil, transferencia, Zelle, punto de venta o efectivo), concepto, referencia y fecha.
- La referencia es obligatoria salvo en efectivo.
- Una misma referencia con el mismo método no se puede reportar dos veces, salvo que la anterior se haya rechazado.
- La administración concilia o rechaza el pago; para rechazar debe dar un motivo.
- Los planes (tres) se definen en `appsettings.json`, sección `Plans`, con clave estable, nombre, precio, moneda y sesiones. Se sincronizan con la base al arrancar y al guardar el archivo, sin reiniciar. Un plan que se quita queda inactivo y conserva su historial.
- La administración registra la tasa oficial de bolívares por dólar (BCV). Una tasa rige desde su fecha hasta que se registre otra y se marca vencida pasados `ExchangeRate:MaxAgeDays` días.
- Al conciliar se fija la tasa del día del pago y su equivalente en dólares. Un pago en bolívares sin tasa para esa fecha no se concilia.
- Una mensualidad conciliada extiende la solvencia un mes por cada cuota completa, comparando en dólares con un margen de `ExchangeRate:TolerancePercent`.
- El resumen mensual muestra lo cobrado y lo gastado en cada moneda, y un consolidado en dólares (gastos por categoría incluidos). Los movimientos en bolívares sin tasa se cuentan aparte.
- Los precios en dólares se muestran también en bolívares a la tasa vigente.

### M6. Avisos y cuentas
- Avisos dentro del portal (campana con conteo): pago reportado (a la administración), pago conciliado o rechazado, solicitud, confirmación, cancelación o inasistencia de citas, cambios de horario de una clase reservada y anuncios fijados. Cada aviso se guarda en la misma transacción que la operación que lo origina.
- La administración da de alta atletas uno a uno o desde un CSV (`nombre;correo;telefono;plan;solvente_hasta`, hasta 500 filas y 1 MB). Cada atleta recibe un enlace para crear su contraseña, que vence a los 3 días y sirve una sola vez.
- Recuperación de contraseña por correo. Solo los envíos cuentan para el límite de 5 intentos por IP cada 15 minutos; abrir o recargar la página no consume intentos.
- La administración ve el enlace de acceso solo de atletas sin contraseña (reenviar invitación). A quien ya tiene contraseña, la administración puede restablecérsela: el sistema genera una contraseña temporal, la envía por SMTP al correo del atleta sin mostrarla y obliga a cambiarla al ingresar. Si el correo no sale, la contraseña no cambia.
- Verificación en dos pasos (MFA) con apps TOTP: el QR lleva el sello Evolution 360. Al activarla se dan 10 códigos de recuperación de un solo uso. `Security:RequireMfaForAdmins` obliga a la administración a activarla. La administración puede quitar el MFA a quien perdió el teléfono, nunca a sí misma.
- Desactivar a un atleta cierra sus sesiones abiertas en un máximo de 5 minutos. Lo mismo ocurre al restablecer una contraseña o quitar el MFA.
- Conciliar un pago es atómico: dos revisiones simultáneas (por ejemplo, un doble clic) no extienden la solvencia dos veces.
- Una clase del horario se puede editar. Con reservas futuras no cambia de día ni baja el cupo por debajo de la ocupación más alta, y los atletas con reserva reciben un aviso si cambia la hora, el lugar, el entrenador o la disciplina.

### M5. Tiempo del personal
- El personal marca entrada y salida, con un solo turno abierto a la vez.
- Una salida olvidada se ajusta a 14 h y queda marcada para revisión.
- La administración aprueba las horas por registro o por período.
- Costo estimado = horas aprobadas × tarifa por hora de cada persona.

## Fuera de alcance de la Fase 1
- Evaluaciones y rendimiento por atleta (Fase 2, pedido por el cliente).
- Avisos por WhatsApp.
- Descarga automática de la tasa BCV (hoy la registra la administración).
- Pasarela de pago en línea.

## Requisitos no funcionales
- ASP.NET Core 10 con Razor Pages, Identity y EF Core. SQLite en desarrollo; el proveedor se puede cambiar.
- Contraseñas con hash de Identity, bloqueo tras 5 intentos fallidos, cookie `HttpOnly`/`Secure`, antiforgery en todos los formularios, HTTPS y HSTS, y CSP sin scripts en línea.
- Transacciones en las operaciones de reserva (propiedades ACID).
- Diseño adaptable desde 375 px y movimiento reducido respetado.
