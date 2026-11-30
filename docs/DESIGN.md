# DESIGN.md · Identidad visual de Tribu Máquinas 360

La identidad parte de los logos que entregó el cliente: **Tribu Máquinas**, con dos peces koi dentro de un marco tribal, y **Evolution 360 Trainer**, el programa de entrenadores. El sistema de interfaz adapta la plantilla [Smart home website template de 8B](https://github.com/8bsite/smart-home-website-template) (licencia MIT): capas CSS, tipografía Stack Sans, botones con barrido naranja y "lámpara", líneas finas de 1 px, tierras claras y oscuras alternadas y animaciones ligadas al scroll. Lo que cambia es la paleta, que se tomó de los logos con un cuentagotas.

## Logos

| Archivo | Uso |
|---|---|
| `img/brand/tribu-maquinas.png` | Logo principal sobre fondo claro (barra de navegación, favicon). |
| `img/brand/tribu-maquinas-dark.png` | Logo con transparencia para fondos oscuros (portada, pie, acceso). |
| `img/brand/evolution360-trainer.png` | Sello del programa de entrenadores sobre fondo claro. |
| `img/brand/evolution360-badge.png` | Sello circular, para registro y material de entrenadores. |

- Deja alrededor del logo un espacio libre igual a la altura de la letra "T" de TRIBU.
- No cambies los colores del logo, no le agregues sombras y no lo deformes.
- Sobre fotografías, ponlo encima de una capa `--ink` con al menos 60 % de opacidad.

## Paleta

| Token | Hex | Origen | Uso |
|---|---|---|---|
| `--ink` | `#0A0908` | Fondo del logo Tribu | Tierras oscuras: portada, pie, tarjetas KPI destacadas |
| `--carbon` | `#302B29` | Letras de Evolution 360 | Texto principal y botones |
| `--koi` | `#FC5F00` | Letras "TRIBU MAQUINAS" | Acento principal: barridos, lámparas, indicadores, selección |
| `--flame` | `#F05535` | Cinta "TRAINER" | Acento secundario: brillos y cintas |
| `--white` | `#FFFFFF` | — | Fondo general y tarjetas |
| `--paper` | `#F6F3F0` | Neutro cálido | Tierra clara alterna, encabezados de tabla |
| `--stone` | `#6B625D` | Neutro cálido | Texto secundario (contraste 5,9:1 sobre blanco) |
| `--line` | `#E7E1DC` | Neutro cálido | Líneas finas y bordes |

Estados: verde `--ok` `#1D7A46`, ámbar `--warn` `#9A6400` y rojo `--bad` `#B8321C`, cada uno con su fondo suave.

**Contraste:** `--koi` sobre blanco da 3,0:1. Por eso no se usa en texto pequeño, solo en rellenos, iconos, titulares grandes y texto sobre `--ink`. Sobre `--koi` el texto va en `--ink` (6,7:1).

## Tipografía

- **Stack Sans Headline** (500–600): títulos, cifras y la marca `TRIBU_360`, con tracking negativo (−0,035 a −0,06 em).
- **Stack Sans Text** (400–600): texto corrido, formularios y tablas.
- Escala: display `clamp(40px, 6.4vw, 92px)`, h1 `clamp(32px, 4.2vw, 56px)`, h2 `clamp(26px, 3vw, 40px)`, h3 21 px, cuerpo 16 px, secundario 14 px, etiquetas 12,5 px en mayúsculas con +0,12 em.
- Si las fuentes de Google no cargan, entra un respaldo con métricas ajustadas sobre Arial para que el diseño no salte.

## Componentes

- **Botón** `.btn`: fondo carbón y texto en mayúsculas. Al pasar el cursor, un círculo naranja crece desde la lámpara. Variantes: `--light` (sobre fondos oscuros), `--ghost`, `--ghost-dark` y `--sm`.
- **Insignias** `.badge`: estado con punto de color (`--ok`, `--warn`, `--bad`, `--muted`, `--koi`).
- **KPI** `.kpi`: cifra grande en Stack Sans Headline. `--dark` sobre `--ink` con la cifra en koi; `--accent` lleva una barra koi a la izquierda.
- **Horario de clases** `.classweek`: siete columnas, una por día. Cada clase muestra hora, disciplina en koi, entrenador, barra de ocupación y la acción que corresponde (apartar, cambiar, cancelar o mover aquí). La reserva propia se marca con un borde koi.
- **Pestañas** `.tabs`: al pasar el cursor, un barrido koi sube desde abajo; la pestaña actual va en carbón.
- **Wordmark** `TRIBU_360`: la marca en texto. El guion bajo es koi, como el de "Kelvin_House" en la plantilla original.

## Movimiento

Kit adaptado de la plantilla smart-home de 8B (MIT), con las mismas curvas y tiempos. Archivos: `wwwroot/js/motion-gate.js` (en `<head>`), `wwwroot/js/motion.js` y la sección «Movimiento» de `site.css`.

- **Puerta:** `motion-gate.js` marca `<html data-live>` solo si el navegador soporta animaciones por scroll y la persona no pidió movimiento reducido. Sin la marca, todo se ve completo y quieto.
- **Portada y encabezados:** entrada escalonada `op-rise` (.95 s), `op-slide` (.8 s, +.15 s) y `op-up` (.8 s, +.2 s y +.32 s) con `cubic-bezier(.2, .7, .1, 1)`. Los brillos derivan con `op-drift` en 9 y 11 s y se pausan fuera de pantalla.
- **Atributos:**
  - `data-motion="rise"`: el título sube desde una máscara (`expo-out`, .9 s) al cruzar el 88 % de la pantalla, o el punto que indique `data-enter`.
  - `data-motion="glow"` + `data-split="words"`: cada palabra pasa de 20 % a 100 % de opacidad con el scroll.
  - `data-motion="clear"`: la imagen se descubre de izquierda a derecha.
  - `data-motion="fill"`: las barras se llenan, escalonadas.
  - `data-items="selector"`: numera a los hijos con `--i/--n` y entran 70 ms uno tras otro.
- **Escenas:** los pasos de la portada llegan en escalera con `process-step`, ligado al scroll.
- **Siempre activos:** la barra se oculta al bajar y vuelve al subir (`.5s cubic-bezier(.6,0,.2,1)`), y los botones y enlaces conservan su relleno al pasar el puntero.
- **Rueda suave:** solo con mouse y con el kit activo. No interfiere con áreas que tienen scroll propio.
- Con `prefers-reduced-motion: reduce` todo el contenido se ve completo y sin animación.

## Accesibilidad

- Enlace "Saltar al contenido", foco visible en koi y etiquetas en todos los campos.
- La reserva de clases funciona con teclado.
- Política de seguridad de contenido sin scripts en línea; el único JavaScript está en `wwwroot/js/site.js`.
