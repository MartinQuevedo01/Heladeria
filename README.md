# Heladería

Sistema de stock para una heladería, hecho en C# con Windows Forms. Los artículos se guardan en una **lista enlazada simple** programada desde cero.

**[Probar la demo web](https://martinquevedo01.github.io/Heladeria/)** · **[Descargar para Windows](https://github.com/MartinQuevedo01/Heladeria/releases/latest)**

![Demo web: cada sabor es un nodo de la lista, unido al siguiente por un puntero](docs/captura-web.png)

La demo web muestra la misma lista como una vitrina. Al cargar, buscar o dar de baja un sabor, se ve qué nodos recorre y qué puntero cambia.

## Qué hace

- Alta, baja, modificación y búsqueda de artículos por código.
- Calcula el stock a partir de los lotes: cada lote son 3 cajas de 5 unidades.
- Guarda los datos en `heladeria.txt` después de cada cambio.
- Acepta los precios como se escriben habitualmente: `2500`, `2500,50`, `2500.50` o `2.500,50`.
- Si el archivo tiene líneas dañadas, carga el resto y deja una copia del original.

## Cómo usarlo

**En Windows:** bajá el `.zip` de la [última versión](https://github.com/MartinQuevedo01/Heladeria/releases/latest), descomprimilo y abrí `Heladeria.exe`. No hace falta instalar .NET. Como el ejecutable no está firmado, Windows puede mostrar una advertencia la primera vez.

**Desde el código**, con el SDK de .NET 10:

```bash
git clone https://github.com/MartinQuevedo01/Heladeria.git
cd Heladeria
dotnet run --project src/Heladeria.App   # solo en Windows
dotnet test tests/Heladeria.Tests        # en cualquier sistema
```

Para la demo web alcanza con abrir `docs/index.html` en el navegador.

## Cómo está organizado

| Carpeta | Contenido |
| --- | --- |
| `src/Heladeria.Core` | La lista enlazada, los artículos, los precios y la lectura del archivo |
| `src/Heladeria.App` | La ventana de Windows Forms |
| `tests` | Pruebas de la lógica en C# (xUnit) y en JavaScript |
| `docs` | La demo web, en HTML, CSS y JavaScript sin dependencias |

En cada cambio, GitHub Actions compila, corre las pruebas y abre la aplicación en Windows para comprobar que arranca.

## Formato del archivo

Un artículo por línea, con punto decimal: `Codigo|Nombre|Precio|Lotes`.

```
H001|Vainilla|2500.50|10
H002|Chocolate|2800.00|15
```

La demo web lee y escribe el mismo archivo, así que se pueden pasar los datos de una versión a la otra.

## Origen

Empezó como parcial de Programación y Estructuras de Datos. En [PARCIAL.md](PARCIAL.md) están los conceptos que pedía la materia y dónde se aplica cada uno.
