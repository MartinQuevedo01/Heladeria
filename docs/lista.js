// Misma lógica que src/Heladeria.Core, para la versión web.
(function (global) {
  'use strict';

  const UNIDADES_POR_LOTE = 3 * 5;
  const SEPARADOR = '|';
  const MAX_LOTES = 2147483647; // int.MaxValue, el límite de la versión de escritorio

  class Nodo {
    constructor(articulo) {
      this.dato = articulo;
      this.siguiente = null;
    }
  }

  const normalizar = (codigo) => codigo.trim().toUpperCase();

  // Cada operación devuelve los nodos que visitó y los pasos que dio,
  // para poder mostrar el recorrido en pantalla.
  class ListaEnlazada {
    constructor() {
      this.cabeza = null;
    }

    insertarAlFinal(articulo) {
      const nuevo = new Nodo(articulo);
      if (this.cabeza === null) {
        this.cabeza = nuevo;
        return { visitados: [], pasos: ['La lista estaba vacía.', `cabeza apunta a ${articulo.codigo}.`] };
      }

      const visitados = [];
      let actual = this.cabeza;
      visitados.push(actual.dato.codigo);
      while (actual.siguiente !== null) {
        actual = actual.siguiente;
        visitados.push(actual.dato.codigo);
      }
      actual.siguiente = nuevo;
      return {
        visitados,
        pasos: [
          recorrido(visitados),
          `${actual.dato.codigo} era el último: su siguiente era null.`,
          `${actual.dato.codigo}.Siguiente ahora apunta a ${articulo.codigo}.`,
        ],
      };
    }

    buscar(codigo) {
      const visitados = [];
      let actual = this.cabeza;
      while (actual !== null) {
        visitados.push(actual.dato.codigo);
        if (normalizar(actual.dato.codigo) === normalizar(codigo)) {
          return { articulo: actual.dato, visitados, pasos: [recorrido(visitados), `${actual.dato.codigo} es el que buscaba.`] };
        }
        actual = actual.siguiente;
      }
      return { articulo: null, visitados, pasos: [recorrido(visitados), 'Llegó a null: el código no está en la lista.'] };
    }

    eliminar(codigo) {
      if (this.cabeza === null) {
        return { eliminado: null, visitados: [], pasos: ['La lista está vacía.'] };
      }

      if (normalizar(this.cabeza.dato.codigo) === normalizar(codigo)) {
        const eliminado = this.cabeza.dato;
        this.cabeza = this.cabeza.siguiente;
        return {
          eliminado,
          visitados: [eliminado.codigo],
          pasos: [`${eliminado.codigo} era la cabeza.`, `cabeza ahora apunta a ${nombreDe(this.cabeza)}.`],
        };
      }

      const visitados = [this.cabeza.dato.codigo];
      let actual = this.cabeza;
      while (actual.siguiente !== null) {
        visitados.push(actual.siguiente.dato.codigo);
        if (normalizar(actual.siguiente.dato.codigo) === normalizar(codigo)) {
          const eliminado = actual.siguiente.dato;
          actual.siguiente = actual.siguiente.siguiente;
          return {
            eliminado,
            visitados,
            pasos: [
              recorrido(visitados),
              `${actual.dato.codigo} es el nodo anterior a ${eliminado.codigo}.`,
              `${actual.dato.codigo}.Siguiente ahora apunta a ${nombreDe(actual.siguiente)}.`,
              `Nadie apunta a ${eliminado.codigo}: queda fuera de la lista.`,
            ],
          };
        }
        actual = actual.siguiente;
      }
      return { eliminado: null, visitados, pasos: [recorrido(visitados), 'Llegó a null: el código no está en la lista.'] };
    }

    modificar(codigo, nombre, precio, lotes) {
      const resultado = this.buscar(codigo);
      if (resultado.articulo !== null) {
        Object.assign(resultado.articulo, { nombre, precio, lotes });
        resultado.pasos = [resultado.pasos[0], `Cambió los datos de ${resultado.articulo.codigo}. Los punteros quedan igual.`];
      }
      return resultado;
    }

    obtenerTodos() {
      const articulos = [];
      for (let actual = this.cabeza; actual !== null; actual = actual.siguiente) {
        articulos.push(actual.dato);
      }
      return articulos;
    }
  }

  function recorrido(codigos) {
    if (codigos.length === 0) return 'La lista está vacía.';
    if (codigos.length === 1) return `Miró 1 nodo: ${codigos[0]}.`;
    const lista = codigos.length > 6 ? `${codigos[0]}, ${codigos[1]}, …, ${codigos[codigos.length - 1]}` : codigos.join(', ');
    return `Miró ${codigos.length} nodos: ${lista}.`;
  }

  const nombreDe = (nodo) => (nodo === null ? 'null' : nodo.dato.codigo);

  const calcularStock = (lotes) => lotes * UNIDADES_POR_LOTE;

  const textoValido = (texto) => texto.trim() !== '' && !/[|\r\n]/.test(texto);

  // Los precios llevan hasta dos decimales: un separador seguido de tres cifras es de miles
  function leerPrecio(texto) {
    const limpio = String(texto).replace(/\$/g, '').trim();
    let normalizado;
    if (/^[0-9]+([.,][0-9]{1,2})?$/.test(limpio)) {
      normalizado = limpio.replace(',', '.');
    } else if (/^[1-9][0-9]{0,2}((\.[0-9]{3})+(,[0-9]{1,2})?|(,[0-9]{3})+(\.[0-9]{1,2})?)$/.test(limpio)) {
      const miles = limpio.match(/[.,]/)[0];
      normalizado = limpio.split(miles).join('').replace(',', '.');
    } else {
      return null;
    }
    const precio = Number(normalizado);
    return precio <= 1e12 ? precio : null;
  }

  function leerLotes(texto) {
    const limpio = String(texto).trim();
    if (!/^[0-9]+$/.test(limpio)) return null;
    const lotes = Number(limpio);
    return lotes <= MAX_LOTES ? lotes : null;
  }

  function mostrarPrecio(precio) {
    const [enteros, decimales] = precio.toFixed(2).split('.');
    return `$${enteros.replace(/\B(?=([0-9]{3})+$)/g, '.')},${decimales}`;
  }

  // Formato de heladeria.txt, compatible con la versión de escritorio
  const aLinea = (a) => [a.codigo, a.nombre, a.precio.toFixed(2), a.lotes].join(SEPARADOR);

  function deLinea(linea) {
    const datos = linea.split(SEPARADOR);
    if (datos.length !== 4) return null;
    const codigo = datos[0].trim();
    const nombre = datos[1].trim();
    const precioTexto = datos[2].trim().replace(',', '.');
    const lotes = leerLotes(datos[3]);
    if (!textoValido(codigo) || !textoValido(nombre) || lotes === null || !/^[0-9]+(\.[0-9]*)?$/.test(precioTexto)) {
      return null;
    }
    return { codigo, nombre, precio: Number(precioTexto), lotes };
  }

  function desdeTexto(texto) {
    const lista = new ListaEnlazada();
    const descartadas = [];
    texto.replace(/^\uFEFF/, '').split(/\r?\n/).forEach((linea, i) => {
      if (linea.trim() === '') return;
      const articulo = deLinea(linea);
      if (articulo === null || lista.buscar(articulo.codigo).articulo !== null) {
        descartadas.push(i + 1);
      } else {
        lista.insertarAlFinal(articulo);
      }
    });
    return { lista, descartadas };
  }

  const aTexto = (lista) => lista.obtenerTodos().map(aLinea).join('\n') + '\n';

  const api = { ListaEnlazada, calcularStock, textoValido, leerPrecio, leerLotes, mostrarPrecio, desdeTexto, aTexto };
  if (typeof module !== 'undefined') {
    module.exports = api;
  } else {
    global.Heladeria = api;
  }
})(typeof window !== 'undefined' ? window : globalThis);
