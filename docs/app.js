(function () {
  'use strict';

  const H = window.Heladeria;
  const CLAVE = 'heladeria.txt';
  const EJEMPLO = [
    'H001|Vainilla|2500.50|10',
    'H002|Chocolate|2800.00|15',
    'H003|Frutilla|2600.75|8',
    'H004|Dulce de leche|3000.00|20',
    'H005|Menta granizada|2450.00|12',
  ].join('\n');

  const SABORES = [
    [/chocolate blanco|coco|crema|americana|lim[oó]n/i, '#f6efcf'],
    [/chocolate|cacao|bariloche/i, '#5c3a2a'],
    [/dulce de leche|caramelo|tramontana/i, '#bf8045'],
    [/frutilla|cereza|frambuesa/i, '#ee8fa6'],
    [/menta|pistacho/i, '#9fd4b5'],
    [/vainilla|banana|sambay[oó]n|maracuy[aá]|anan[aá]/i, '#f2dc94'],
    [/caf[eé]|tiramis[uú]|almendra|nuez/i, '#a47a58'],
    [/ar[aá]ndano|uva|mora|frutos/i, '#8b6bb0'],
    [/durazno|naranja|mango|mel[oó]n/i, '#f6b26b'],
  ];
  const OTROS = ['#8cc5dd', '#e7a7c9', '#c5cf7a', '#f0a884', '#a9b6e0'];

  const $ = (id) => document.getElementById(id);
  const campos = { codigo: $('codigo'), nombre: $('nombre'), precio: $('precio'), lotes: $('lotes') };
  const sinMovimiento = window.matchMedia('(prefers-reduced-motion: reduce)');

  let lista = H.desdeTexto(leerGuardado() ?? EJEMPLO).lista;
  let turno = 0; // cada operación cancela la animación de la anterior

  // ---------- Guardado ----------

  function leerGuardado() {
    try {
      return localStorage.getItem(CLAVE);
    } catch {
      return null;
    }
  }

  function guardar() {
    try {
      localStorage.setItem(CLAVE, H.aTexto(lista));
    } catch {
      // Sin almacenamiento disponible, la demo funciona igual durante la visita
    }
  }

  // ---------- Vitrina ----------

  function crear(etiqueta, clase, texto) {
    const elemento = document.createElement(etiqueta);
    if (clase) elemento.className = clase;
    if (texto !== undefined) elemento.textContent = texto;
    return elemento;
  }

  function puntero() {
    const caja = crear('span', 'puntero');
    caja.setAttribute('aria-hidden', 'true');
    caja.innerHTML = '<svg viewBox="0 0 36 16" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><path d="M2 8h31M26 2l7 6-7 6"/></svg>';
    return caja;
  }

  function color(nombre) {
    const conocido = SABORES.find(([patron]) => patron.test(nombre));
    if (conocido) return conocido[1];
    let suma = 0;
    for (const letra of nombre) suma += letra.codePointAt(0);
    return OTROS[suma % OTROS.length];
  }

  const unidades = (n) => `${n.toLocaleString('es-AR')} ${n === 1 ? 'unidad' : 'unidades'}`;

  function dibujar(codigoNuevo) {
    const articulos = lista.obtenerTodos();
    const maximo = Math.max(1, ...articulos.map((a) => a.lotes));
    const contenedor = $('nodos');
    contenedor.replaceChildren();

    if (articulos.length === 0) {
      const vacia = crear('li', 'vacia', 'La vitrina está vacía: cabeza apunta a null. Completá los datos de un sabor y tocá Alta.');
      contenedor.append(vacia);
    } else {
      const inicio = crear('li', 'nodo');
      inicio.append(crear('span', 'extremo', 'cabeza'), puntero());
      contenedor.append(inicio);

      for (const articulo of articulos) {
        const nodo = crear('li', 'nodo');
        nodo.dataset.codigo = articulo.codigo;
        if (articulo.codigo === codigoNuevo) nodo.classList.add('entrando');

        const balde = crear('button', 'balde');
        balde.type = 'button';
        balde.title = 'Pasar los datos al formulario';
        const vaso = crear('span', 'vaso');
        const helado = crear('span', 'helado');
        helado.style.setProperty('--nivel', articulo.lotes === 0 ? '0%' : `${8 + 80 * (articulo.lotes / maximo)}%`);
        helado.style.setProperty('--sabor', color(articulo.nombre));
        vaso.append(helado);

        const cartel = crear('span', 'cartel');
        cartel.append(
          crear('strong', '', articulo.nombre),
          crear('span', '', articulo.codigo),
          crear('span', '', H.mostrarPrecio(articulo.precio)),
          crear('span', '', unidades(H.calcularStock(articulo.lotes))),
        );
        balde.append(vaso, cartel);
        balde.addEventListener('click', () => completar(articulo));
        nodo.append(balde, puntero());
        contenedor.append(nodo);
      }

      // null va junto al último puntero, para que no quede solo en otra fila
      contenedor.lastElementChild.append(crear('span', 'extremo', 'null'));
    }

    const total = articulos.reduce((suma, a) => suma + H.calcularStock(a.lotes), 0);
    $('resumen').textContent = `${articulos.length} ${articulos.length === 1 ? 'artículo' : 'artículos'}, ${unidades(total)} en total`;
  }

  const esperar = (ms) => new Promise((listo) => setTimeout(listo, ms));
  const nodoDe = (codigo) => [...document.querySelectorAll('.nodo')].find((n) => n.dataset.codigo === codigo);

  // Marca los nodos en el orden en que los visitó el while. Devuelve false si empezó otra operación.
  async function recorrer(visitados, mio) {
    if (sinMovimiento.matches) return true;
    document.querySelectorAll('.visitado').forEach((n) => n.classList.remove('visitado'));
    const pausa = Math.min(220, 1400 / Math.max(1, visitados.length));
    for (const codigo of visitados) {
      const nodo = nodoDe(codigo);
      nodo?.classList.add('visitado');
      await esperar(pausa);
      if (mio !== turno) return false;
      if (codigo !== visitados[visitados.length - 1]) nodo?.classList.remove('visitado');
    }
    return true;
  }

  function contar(mensaje, pasos) {
    $('mensaje').textContent = mensaje;
    $('pasos').replaceChildren(...pasos.map((paso) => crear('li', '', paso)));
  }

  // ---------- Formulario ----------

  function completar(articulo) {
    limpiarErrores();
    campos.codigo.value = articulo.codigo;
    campos.nombre.value = articulo.nombre;
    campos.precio.value = articulo.precio.toFixed(2).replace('.', ',');
    campos.lotes.value = articulo.lotes;
    mostrarStock();
  }

  function vaciar() {
    limpiarErrores();
    Object.values(campos).forEach((campo) => { campo.value = ''; });
    mostrarStock();
  }

  function mostrarStock() {
    const lotes = H.leerLotes(campos.lotes.value);
    $('stock').textContent = unidades(lotes === null ? 0 : H.calcularStock(lotes));
  }

  function limpiarErrores() {
    for (const [nombre, campo] of Object.entries(campos)) {
      campo.removeAttribute('aria-invalid');
      $(`error-${nombre}`).textContent = '';
    }
  }

  function marcar(nombre, mensaje) {
    campos[nombre].setAttribute('aria-invalid', 'true');
    $(`error-${nombre}`).textContent = mensaje;
  }

  function leerTexto(nombre, etiqueta) {
    const valor = campos[nombre].value.trim();
    if (valor === '') marcar(nombre, `Falta el ${etiqueta}.`);
    else if (!H.textoValido(valor)) marcar(nombre, `El ${etiqueta} no puede tener el símbolo |, porque separa los datos en el archivo.`);
    else return valor;
    return null;
  }

  function leerDatos() {
    const nombre = leerTexto('nombre', 'nombre');
    const precio = H.leerPrecio(campos.precio.value);
    const lotes = H.leerLotes(campos.lotes.value);
    if (precio === null) marcar('precio', 'Escribilo así: 2500 o 2500,50.');
    if (lotes === null) marcar('lotes', 'Tiene que ser un número entero, por ejemplo 10.');
    return nombre === null || precio === null || lotes === null ? null : { nombre, precio, lotes };
  }

  const enfocarError = () => document.querySelector('[aria-invalid=true]')?.focus();

  function empezar() {
    turno += 1;
    limpiarErrores();
    dibujar();
    return turno;
  }

  async function alta() {
    const mio = empezar();
    const codigo = leerTexto('codigo', 'código');
    const datos = leerDatos();
    if (codigo !== null && lista.buscar(codigo).articulo !== null) {
      marcar('codigo', 'Ese código ya existe. Para cambiar sus datos usá Modificar.');
      return enfocarError();
    }
    if (codigo === null || datos === null) return enfocarError();

    const { visitados, pasos } = lista.insertarAlFinal({ codigo, ...datos });
    guardar();
    contar(`Alta de ${datos.nombre}.`, pasos);
    vaciar();
    if (await recorrer(visitados, mio)) dibujar(codigo);
  }

  async function modificar() {
    const mio = empezar();
    const codigo = leerTexto('codigo', 'código');
    if (codigo === null) return enfocarError();
    if (!existe(codigo)) return enfocarError();
    const datos = leerDatos();
    if (datos === null) return enfocarError();

    const { visitados, pasos } = lista.modificar(codigo, datos.nombre, datos.precio, datos.lotes);
    guardar();
    contar(`${datos.nombre} actualizado.`, pasos);
    vaciar();
    if (await recorrer(visitados, mio)) dibujar();
  }

  function existe(codigo) {
    if (lista.buscar(codigo).articulo !== null) return true;
    marcar('codigo', `No hay ningún artículo con el código ${codigo}.`);
    return false;
  }

  async function baja() {
    empezar();
    const codigo = leerTexto('codigo', 'código');
    if (codigo === null || !existe(codigo)) return enfocarError();
    const { articulo } = lista.buscar(codigo);
    if (!(await confirmar(`¿Sacar ${articulo.nombre} (${articulo.codigo}) de la vitrina?`, 'Dar de baja'))) return;

    const mio = empezar();
    const { eliminado, visitados, pasos } = lista.eliminar(codigo);
    guardar();
    contar(`Baja de ${eliminado.nombre}.`, pasos);
    vaciar();
    if (await recorrer(visitados, mio)) {
      if (!sinMovimiento.matches) {
        nodoDe(eliminado.codigo)?.classList.add('saliendo');
        await esperar(360);
        if (mio !== turno) return;
      }
      dibujar();
    }
  }

  async function buscar() {
    const mio = empezar();
    const codigo = leerTexto('codigo', 'código');
    if (codigo === null) return enfocarError();
    const { articulo, visitados, pasos } = lista.buscar(codigo);
    if (articulo) completar(articulo);
    else marcar('codigo', `No hay ningún artículo con el código ${codigo}.`);
    contar(articulo ? `Encontró ${articulo.nombre}.` : `No encontró ${codigo}.`, pasos);
    const termino = await recorrer(visitados, mio);
    if (termino && !articulo) document.querySelectorAll('.visitado').forEach((n) => n.classList.remove('visitado'));
  }

  function confirmar(texto, accion) {
    const dialogo = $('confirmar');
    $('confirmar-texto').textContent = texto;
    $('confirmar-si').textContent = accion;
    dialogo.returnValue = 'no';
    dialogo.showModal();
    return new Promise((listo) => {
      dialogo.addEventListener('close', () => listo(dialogo.returnValue === 'si'), { once: true });
    });
  }

  // ---------- Archivo ----------

  function descargar() {
    const enlace = document.createElement('a');
    enlace.href = URL.createObjectURL(new Blob([H.aTexto(lista)], { type: 'text/plain' }));
    enlace.download = 'heladeria.txt';
    enlace.click();
    setTimeout(() => URL.revokeObjectURL(enlace.href), 1000);
  }

  async function abrir(evento) {
    const archivo = evento.target.files[0];
    evento.target.value = '';
    if (!archivo) return;

    const { lista: leida, descartadas } = H.desdeTexto(await archivo.text());
    const cantidad = leida.obtenerTodos().length;
    if (cantidad === 0) {
      contar('No se cargó nada: el archivo no tiene artículos con el formato Codigo|Nombre|Precio|Lotes.', []);
      return;
    }
    const aviso = descartadas.length === 0 ? '' : ` Se van a saltear estas líneas dañadas o repetidas: ${descartadas.slice(0, 10).join(', ')}.`;
    if (!(await confirmar(`¿Reemplazar la vitrina por los ${cantidad} artículos de ${archivo.name}?${aviso}`, 'Reemplazar'))) return;
    reemplazar(leida, `Se cargaron ${cantidad} artículos.`);
  }

  function reemplazar(nueva, mensaje) {
    turno += 1;
    lista = nueva;
    guardar();
    vaciar();
    contar(mensaje, []);
    dibujar();
  }

  // ---------- Eventos ----------

  $('formulario').addEventListener('submit', (evento) => { evento.preventDefault(); alta(); });
  $('modificar').addEventListener('click', modificar);
  $('baja').addEventListener('click', baja);
  $('buscar').addEventListener('click', buscar);
  $('limpiar').addEventListener('click', () => { empezar(); vaciar(); campos.codigo.focus(); });
  campos.lotes.addEventListener('input', mostrarStock);
  $('descargar').addEventListener('click', descargar);
  $('abrir').addEventListener('click', () => $('archivo').click());
  $('archivo').addEventListener('change', abrir);
  $('reiniciar').addEventListener('click', async () => {
    if (await confirmar('¿Volver a los cinco sabores de ejemplo? Se pierden los cambios que hiciste.', 'Volver al ejemplo')) {
      reemplazar(H.desdeTexto(EJEMPLO).lista, 'Volvieron los datos de ejemplo.');
    }
  });

  dibujar();
})();
