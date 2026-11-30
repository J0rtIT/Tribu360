// Kit de movimiento de Tribu Máquinas 360, adaptado del kit de la plantilla smart-home de 8B (MIT).
// Atributos que lee:
//   data-motion="rise"      título que sube desde una máscara al entrar en pantalla
//   data-motion="glow"      frase que se ilumina palabra por palabra con el scroll (usa data-split="words")
//   data-motion="clear"     imagen que se descubre al entrar
//   data-motion="fill"      barras que se llenan al entrar
//   data-items="selector"   numera a los hijos con --i y --n para escalonar sus entradas
//   data-enter="82%"        punto de la pantalla en que cuenta como "entró" (88 % por defecto)
(() => {
  const root = document.documentElement;
  const live = root.hasAttribute('data-live');

  // Barra de navegación: se oculta al bajar y vuelve al subir. Corre siempre, como en la plantilla.
  const nav = document.querySelector('.nav');
  if (nav) {
    let last = scrollY, travel = 0;
    addEventListener('scroll', () => {
      const y = scrollY, d = y - last;
      last = y;
      if (y < nav.offsetHeight || nav.hasAttribute('data-open')) { travel = 0; nav.removeAttribute('data-hidden'); return; }
      travel = Math.sign(d) === Math.sign(travel) ? travel + d : d;
      if (travel > 24) nav.setAttribute('data-hidden', '');
      else if (travel < -12) nav.removeAttribute('data-hidden');
    }, { passive: true });
    nav.addEventListener('focusin', () => nav.removeAttribute('data-hidden'));
  }

  if (!live) return;

  // Numeración de grupos para escalonar.
  const number = () => document.querySelectorAll('[data-items]').forEach(group => {
    let items;
    try { items = [...group.querySelectorAll(group.getAttribute('data-items'))]; } catch { return; }
    items.forEach((item, i) => { item.style.setProperty('--i', i); item.style.setProperty('--n', items.length); });
  });
  number();

  // Palabras sueltas para data-split="words": el texto accesible no cambia, solo se envuelve cada palabra.
  document.querySelectorAll('[data-split="words"]').forEach(element => {
    const walker = document.createTreeWalker(element, NodeFilter.SHOW_TEXT), texts = [];
    while (walker.nextNode()) texts.push(walker.currentNode);
    let index = 0;
    for (const node of texts) {
      const fragment = document.createDocumentFragment();
      for (const piece of node.data.split(/(\s+)/)) {
        if (!piece) continue;
        if (/^\s+$/.test(piece)) { fragment.append(piece); continue; }
        const word = document.createElement('span');
        word.className = 'w';
        word.textContent = piece;
        word.style.setProperty('--i', index++);
        fragment.append(word);
      }
      node.replaceWith(fragment);
    }
    element.style.setProperty('--n', index);
  });

  // Entradas: agrega .is-in cuando el elemento cruza su punto de la pantalla.
  const at = element => {
    const own = /^(\d{1,3}(?:\.\d+)?)%$/.exec((element.getAttribute('data-enter') || '').trim());
    return own && +own[1] <= 100 ? own[1] / 100 : 0.88;
  };
  let pending = [...document.querySelectorAll('[data-motion], [data-items]')];
  let queued = false;
  const check = () => {
    queued = false;
    pending = pending.filter(element => {
      if (element.getBoundingClientRect().top > innerHeight * at(element)) return true;
      element.classList.add('is-in');
      return false;
    });
  };
  const queue = () => { if (!queued) { queued = true; requestAnimationFrame(check); } };
  addEventListener('scroll', queue, { passive: true });
  addEventListener('resize', queue);
  queue();

  // Las animaciones infinitas (brillos) se pausan fuera de pantalla.
  const watch = new IntersectionObserver(entries => entries.forEach(entry => entry.target.toggleAttribute('data-off', !entry.isIntersecting)));
  document.querySelectorAll('.hero__glow').forEach(element => watch.observe(element));

  // Rueda suave con mouse (como el kit de 8B): solo con puntero fino y sin pisar áreas con scroll propio.
  if (!matchMedia('(pointer: fine)').matches) return;
  let target = scrollY, current = scrollY, lastTime = 0, running = false;
  const inner = (node, dy) => {
    for (; node && node !== document.body && node !== root; node = node.parentElement) {
      if (!/(auto|scroll)/.test(getComputedStyle(node).overflowY) || node.scrollHeight <= node.clientHeight) continue;
      if (dy > 0 ? node.scrollTop + node.clientHeight < node.scrollHeight - 1 : node.scrollTop > 0) return true;
    }
    return false;
  };
  const step = now => {
    current += (target - current) * (1 - Math.exp(-5.3 * Math.min(0.05, (now - lastTime) / 1000)));
    lastTime = now;
    if (Math.abs(target - current) < 0.5) current = target;
    scrollTo({ top: current, behavior: 'instant' });
    if (current !== target) requestAnimationFrame(step); else running = false;
  };
  addEventListener('wheel', event => {
    if (event.ctrlKey || Math.abs(event.deltaX) > Math.abs(event.deltaY) || inner(event.target, event.deltaY)) return;
    event.preventDefault();
    if (!running) target = current = scrollY;
    const unit = event.deltaMode === 1 ? 40 : event.deltaMode === 2 ? innerHeight : 1;
    target = Math.max(0, Math.min(root.scrollHeight - innerHeight, target + event.deltaY * unit * 0.95));
    if (!running) { running = true; lastTime = performance.now(); requestAnimationFrame(step); }
  }, { passive: false });
  // El teclado y los enlaces internos no pasan por la rueda: sincronizar al usarlos.
  addEventListener('scroll', () => { if (!running) target = current = scrollY; }, { passive: true });
})();
