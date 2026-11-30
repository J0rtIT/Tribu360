// Tribu Máquinas 360: menú móvil y confirmaciones. Sin dependencias.
(() => {
  const nav = document.querySelector('.nav');
  const toggle = document.querySelector('.nav__menu');
  if (nav && toggle) {
    toggle.addEventListener('click', () => {
      const open = nav.toggleAttribute('data-open');
      toggle.setAttribute('aria-expanded', String(open));
      toggle.textContent = open ? 'Cerrar' : 'Menú';
    });
    document.addEventListener('keydown', e => {
      if (e.key === 'Escape' && nav.hasAttribute('data-open')) toggle.click();
    });
  }

  // Formularios que piden confirmación: data-confirm="mensaje"
  document.addEventListener('submit', e => {
    const msg = e.submitter?.dataset.confirm || e.target.dataset.confirm;
    if (msg && !window.confirm(msg)) e.preventDefault();
  });

  // Campos con enlaces para copiar: se seleccionan completos al enfocarlos
  document.addEventListener('focusin', e => {
    if (e.target.matches?.('[data-select-on-focus]')) e.target.select();
  });

  // Reloj de la jornada
  const clock = document.querySelector('[data-clock]');
  if (clock) {
    const fmt = new Intl.DateTimeFormat('es-VE', { hour: 'numeric', minute: '2-digit', timeZone: clock.dataset.clock });
    const tick = () => { clock.textContent = fmt.format(new Date()); };
    tick();
    setInterval(tick, 15000);
  }
})();
