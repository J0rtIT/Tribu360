// Puerta del kit de movimiento (adaptado de la plantilla smart-home de 8B, MIT).
// Se carga en <head> sin defer: marca <html data-live> solo si el navegador soporta animaciones
// por scroll y la persona no pidió movimiento reducido. Sin la marca, todo se ve completo y quieto.
if (matchMedia('(prefers-reduced-motion: no-preference)').matches && CSS.supports('animation-timeline: view()'))
  document.documentElement.setAttribute('data-live', '');
