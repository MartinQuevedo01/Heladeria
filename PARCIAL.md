# Conceptos del parcial

Parcial de Programación y Estructuras de Datos (PyED), Martín Quevedo.

## Estructura dinámica: lista enlazada simple

[`ListaEnlazada.cs`](src/Heladeria.Core/ListaEnlazada.cs) guarda un puntero `cabeza` al primer nodo. Cada [`Nodo`](src/Heladeria.Core/Nodo.cs) tiene:

- `Dato`: la referencia al artículo.
- `Siguiente`: el puntero al próximo nodo. Si es `null`, es el último de la lista.

| Método | Qué hace |
| --- | --- |
| `InsertarAlFinal()` | Recorre hasta el último nodo y le engancha uno nuevo |
| `Buscar()` | Recorre hasta encontrar el código o llegar a `null` |
| `Eliminar()` | Encuentra el nodo anterior y reconecta los punteros |
| `Modificar()` | Cambia los datos de un artículo, sin tocar los punteros |
| `ObtenerTodos()` | Recorre toda la lista |

### Recorrido con while hasta null

```csharp
Nodo? actual = cabeza;
while (actual != null) // null indica el fin de la lista
{
    // Procesar actual.Dato
    actual = actual.Siguiente; // Avanzar al siguiente
}
```

### Reconexión de punteros al eliminar

```csharp
// Antes:   [Nodo A] → [Nodo B] → [Nodo C]
actual.Siguiente = actual.Siguiente.Siguiente;
// Después: [Nodo A] → [Nodo C]
// Nadie referencia al Nodo B, así que lo libera el recolector de basura
```

## HEAP y tipos de referencia

`Articulo`, `Nodo` y `ListaEnlazada` son clases, es decir, tipos de referencia. Los objetos se crean en el HEAP con `new`, y las variables guardan la referencia.

## Archivos secuenciales

[`ArchivoArticulos.cs`](src/Heladeria.Core/ArchivoArticulos.cs) lee con `StreamReader` al abrir el programa y escribe con `StreamWriter` después de cada cambio y al cerrar.

```csharp
string? linea;
while ((linea = sr.ReadLine()) != null) // null indica el fin de archivo (EOF)
{
    // Convertir la línea en un Articulo e insertarlo al final
}
```

## Validaciones y manejo de errores

- Los precios y los lotes se validan antes de guardar, con `TryParse`.
- No se aceptan códigos repetidos.
- Los errores de lectura y escritura se atrapan con `try-catch`. Si el archivo no se puede leer, la edición queda deshabilitada para no pisar los datos.
