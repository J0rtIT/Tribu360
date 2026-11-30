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
- Una mensualidad conciliada en la moneda del plan extiende la solvencia un mes por cada cuota completa.
- El resumen mensual muestra ingresos conciliados, gastos por categoría y resultado neto, por moneda y sin convertir.

### M5. Tiempo del personal
- El personal marca entrada y salida, con un solo turno abierto a la vez.
- Una salida olvidada se ajusta a 14 h y queda marcada para revisión.
- La administración aprueba las horas por registro o por período.
- Costo estimado = horas aprobadas × tarifa por hora de cada persona.

## Fuera de alcance de la Fase 1
- Evaluaciones y rendimiento por atleta (Fase 2, pedido por el cliente).
- Notificaciones por correo o WhatsApp.
- Conversión de moneda con la tasa BCV.
- Pasarela de pago en línea.

## Requisitos no funcionales
- ASP.NET Core 10 con Razor Pages, Identity y EF Core. SQLite en desarrollo; el proveedor se puede cambiar.
- Contraseñas con hash de Identity, bloqueo tras 5 intentos fallidos, cookie `HttpOnly`/`Secure`, antiforgery en todos los formularios, HTTPS y HSTS, y CSP sin scripts en línea.
- Transacciones en las operaciones de reserva (propiedades ACID).
- Diseño adaptable desde 375 px y movimiento reducido respetado.
