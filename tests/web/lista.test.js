const test = require('node:test');
const assert = require('node:assert/strict');
const { ListaEnlazada, leerPrecio, leerLotes, mostrarPrecio, desdeTexto, aTexto, calcularStock } = require('../../docs/lista.js');

const crear = (...codigos) => {
  const lista = new ListaEnlazada();
  codigos.forEach((codigo) => lista.insertarAlFinal({ codigo, nombre: codigo, precio: 1000, lotes: 1 }));
  return lista;
};
const codigos = (lista) => lista.obtenerTodos().map((a) => a.codigo).join(',');

test('al eliminar reconecta los punteros', () => {
  for (const [codigo, esperado] of [['A', 'B,C'], ['B', 'A,C'], ['C', 'A,B']]) {
    const lista = crear('A', 'B', 'C');
    assert.equal(lista.eliminar(codigo).eliminado.codigo, codigo);
    assert.equal(codigos(lista), esperado);
    lista.insertarAlFinal({ codigo: 'D', nombre: 'D', precio: 1, lotes: 1 });
    assert.equal(codigos(lista), `${esperado},D`);
  }
});

test('eliminar un código inexistente no cambia nada', () => {
  const lista = crear('A', 'B');
  assert.equal(lista.eliminar('Z').eliminado, null);
  assert.equal(codigos(lista), 'A,B');
  assert.equal(new ListaEnlazada().eliminar('A').eliminado, null);
});

test('busca sin distinguir mayúsculas ni espacios', () => {
  assert.ok(crear('H001').buscar(' h001 ').articulo);
});

test('interpreta los mismos precios que la versión de escritorio', () => {
  const validos = { 2500: 2500, '2500.50': 2500.5, '2500,50': 2500.5, '2.500': 2500, '2.500,50': 2500.5, '2,500.50': 2500.5, '1.234.567': 1234567, ' $ 900 ': 900, 0: 0 };
  for (const [texto, esperado] of Object.entries(validos)) assert.equal(leerPrecio(texto), esperado, texto);
  for (const texto of ['', 'abc', '-5', '25,5000', '0.500', '1.23.456', '1,234,56', '9'.repeat(32)]) assert.equal(leerPrecio(texto), null, texto);
});

test('valida los lotes y calcula el stock', () => {
  assert.equal(leerLotes(' 10 '), 10);
  for (const texto of ['', '-1', '1.5', 'diez', '99999999999']) assert.equal(leerLotes(texto), null, texto);
  assert.equal(calcularStock(10), 150);
});

test('muestra los precios en formato argentino', () => {
  assert.equal(mostrarPrecio(2500.5), '$2.500,50');
  assert.equal(mostrarPrecio(1234567), '$1.234.567,00');
  assert.equal(mostrarPrecio(0), '$0,00');
});

test('lee y escribe heladeria.txt, y descarta las líneas dañadas', () => {
  const { lista, descartadas } = desdeTexto('H001|Vainilla|2500.50|10\r\nH002|a|b|900|3\n\nh001|Repetido|1|1\nH005|Menta|2450,00|12\n');
  assert.equal(codigos(lista), 'H001,H005');
  assert.deepEqual(descartadas, [2, 4]);
  assert.equal(aTexto(lista), 'H001|Vainilla|2500.50|10\nH005|Menta|2450.00|12\n');
});
