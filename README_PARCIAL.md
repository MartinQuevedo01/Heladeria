# Sistema de Gestión de Heladería - Parcial PyED
## Martín Quevedo

---

## ?? Descripción del Sistema

Sistema completo de gestión de artículos de heladería que cumple con todos los requisitos del parcial de Programación y Estructuras de Datos (PyED).

---

## ??? Estructura del Proyecto

### **1. Clases Principales**

#### **Articulo.cs**
- Clase que representa un artículo de heladería
- **Tipo de Referencia** - Se almacena en el **HEAP**
- Propiedades: Código, Nombre, Precio, Lotes
- **Cálculo de Stock**: `Stock = Lotes × 15` (3 cajas de 5 unidades)
- Métodos para conversión de/a formato de archivo

#### **Nodo.cs**
- Clase que implementa el concepto de **Nodo** de la teoría
- **Tipo de Referencia** - Se almacena en el **HEAP**
- Contiene:
  - `Dato`: Referencia al objeto Articulo
  - `Siguiente`: Puntero al siguiente nodo (TIPO DE REFERENCIA)
  - Si `Siguiente == NULL` ? Fin de la lista

#### **ListaEnlazada.cs**
- Implementación de **Lista Enlazada Simple**
- Puntero `cabeza` apunta al primer nodo
- **Métodos principales**:
  - `InsertarAlFinal()`: Para cargar datos del archivo a memoria
  - `Eliminar()`: Implementa búsqueda y **reconexión de punteros**
  - `ObtenerTodos()`: **Bucle while** que recorre hasta `NULL`
  - `Buscar()`: Busca por código
  - `Modificar()`: Actualiza datos de un artículo

---

## ?? Persistencia (Archivos Secuenciales)

### **Lectura del Archivo (Form1_Load)**
```csharp
// Usa StreamReader para leer línea por línea
using (StreamReader sr = new StreamReader(rutaArchivo))
{
    string linea;
    // Bucle while que lee hasta EOF (End Of File)
    // Cuando ReadLine() retorna NULL ? EOF detectado
    while ((linea = sr.ReadLine()) != null)
    {
        Articulo articulo = Articulo.FromFileFormat(linea);
        listaArticulos.InsertarAlFinal(articulo);
    }
    // Aquí se detectó EOF (linea == null)
}
```

### **Escritura del Archivo (Form1_FormClosing)**
```csharp
// Usa StreamWriter para escribir secuencialmente
using (StreamWriter sw = new StreamWriter(rutaArchivo))
{
    var articulos = listaArticulos.ObtenerTodos();
    foreach (var articulo in articulos)
    {
        sw.WriteLine(articulo.ToFileFormat());
    }
}
```

### **Formato del Archivo**
```
Codigo|Nombre|Precio|Lotes
H001|Helado Vainilla|2500.50|10
H002|Helado Chocolate|2800.00|15
```

---

## ??? Interfaz WinForms

### **Operaciones Disponibles**

1. **ALTA** (Botón Verde)
   - Inserta un nuevo artículo en la lista enlazada
   - Valida que el código no exista
   - Guarda automáticamente en el archivo

2. **BAJA** (Botón Rojo)
   - Elimina un artículo por código
   - Implementa **reconexión de punteros**
   - Solicita confirmación antes de eliminar

3. **MODIFICAR** (Botón Azul)
   - Actualiza los datos de un artículo existente
   - Busca por código en la lista enlazada
   - Guarda cambios en el archivo

4. **VER STOCK** (Botón Amarillo)
   - Muestra todos los artículos en el ListBox
   - Usa **bucle while** hasta `NULL` para recorrer la lista
   - Muestra resumen con totales

5. **BUSCAR**
   - Busca un artículo por código
   - Carga sus datos en los campos del formulario

6. **LIMPIAR**
   - Limpia todos los campos del formulario

### **Cálculo Automático de Stock**
- Al escribir en el campo "Lotes", el stock se calcula automáticamente
- **Fórmula**: `Stock = Lotes × 15`
- Se muestra en tiempo real en la etiqueta "Stock"

---

## ?? Manejo de Errores (try-catch)

### **Errores de Formato**
```csharp
try
{
    decimal precio;
    if (!decimal.TryParse(txtPrecio.Text, out precio))
    {
        MessageBox.Show("Error de Formato en Precio");
    }
    
    int lotes;
    if (!int.TryParse(txtLotes.Text, out lotes))
    {
        MessageBox.Show("Error de Formato en Lotes");
    }
}
catch (Exception ex)
{
    MessageBox.Show($"Error: {ex.Message}");
}
```

---

## ?? Conceptos Teóricos Implementados

### **1. HEAP vs STACK**
- **HEAP**: Se crean objetos con `new`
  ```csharp
  // Se crea en el HEAP
  Articulo articulo = new Articulo("H001", "Vainilla", 2500, 10);
  Nodo nodo = new Nodo(articulo);
  ListaEnlazada lista = new ListaEnlazada();
  ```

### **2. Tipos de Referencia**
- **Articulo**: Tipo de referencia (clase)
- **Nodo**: Tipo de referencia (clase)
- **Nodo.Siguiente**: Referencia a otro nodo (puede ser NULL)

### **3. Detección de EOF (End Of File)**
```csharp
// Al leer con StreamReader:
string linea = sr.ReadLine();
if (linea == null) // NULL indica EOF
{
    // Fin del archivo alcanzado
}
```

### **4. Reconexión de Punteros (Eliminación)**
```csharp
// Para eliminar un nodo:
// Antes: [Nodo A] ? [Nodo B] ? [Nodo C]
actual.Siguiente = actual.Siguiente.Siguiente;
// Después: [Nodo A] ? [Nodo C]
// El Nodo B queda sin referencias y será recolectado por el GC
```

### **5. Recorrido con while hasta NULL**
```csharp
Nodo actual = cabeza;
while (actual != null) // NULL indica fin de lista
{
    // Procesar actual.Dato
    actual = actual.Siguiente; // Avanzar al siguiente
}
```

---

## ?? Cómo Usar el Sistema

1. **Iniciar la aplicación**: Se cargan automáticamente los datos desde `heladeria.txt`

2. **Dar de Alta un artículo**:
   - Completar todos los campos
   - Click en "Alta"
   - El stock se calcula automáticamente

3. **Buscar un artículo**:
   - Ingresar código
   - Click en "Buscar"
   - Los datos se cargan en los campos

4. **Modificar un artículo**:
   - Buscar el artículo o seleccionarlo del ListBox
   - Modificar los datos
   - Click en "Modificar"

5. **Eliminar un artículo**:
   - Ingresar el código
   - Click en "Baja"
   - Confirmar la eliminación

6. **Ver Stock Total**:
   - Click en "Ver Stock"
   - Se muestra el resumen completo

7. **Cerrar la aplicación**: Los datos se guardan automáticamente en el archivo

---

## ?? Datos de Ejemplo

El archivo `heladeria.txt` incluye 5 artículos de ejemplo:

| Código | Nombre                | Precio   | Lotes | Stock (calculado) |
|--------|----------------------|----------|-------|-------------------|
| H001   | Helado Vainilla      | $2500.50 | 10    | 150 unidades      |
| H002   | Helado Chocolate     | $2800.00 | 15    | 225 unidades      |
| H003   | Helado Frutilla      | $2600.75 | 8     | 120 unidades      |
| H004   | Helado Dulce de Leche| $3000.00 | 20    | 300 unidades      |
| H005   | Helado Menta Granizada| $2450.00| 12    | 180 unidades      |

---

## ? Requisitos Cumplidos

- ? **Estructura Dinámica**: Lista Enlazada Simple con Nodos
- ? **Clase Nodo**: Con Dato (Articulo) y Siguiente (puntero)
- ? **Insertar al Final**: Implementado para carga desde archivo
- ? **Eliminar por Código**: Con reconexión de punteros
- ? **Recorrido con while**: Hasta NULL para mostrar en ListBox
- ? **Persistencia**: StreamReader/StreamWriter con archivos secuenciales
- ? **Carga al abrir**: Desde heladeria.txt a memoria
- ? **Guardado al cerrar**: De memoria a archivo
- ? **Interfaz WinForms**: Alta, Baja, Modificación, Ver Stock
- ? **Cálculo de Stock**: Lotes × 15
- ? **try-catch**: Para errores de formato
- ? **Comentarios**: Identifican HEAP, Tipos de Referencia, EOF

---

## ?? Evaluación del Parcial

Este proyecto demuestra comprensión de:
- Estructuras dinámicas (Listas Enlazadas)
- Manejo de punteros y referencias
- Persistencia con archivos secuenciales
- Programación orientada a objetos
- Interfaz gráfica en WinForms
- Manejo de excepciones
- Validaciones de datos

---

## ????? Autor
**Parcial de PyED - Martín Quevedo**

Implementado en **C# .NET 8** con **Windows Forms**

---

## ?? Notas Importantes

1. El archivo `heladeria.txt` se crea automáticamente si no existe
2. Los datos se guardan automáticamente al cerrar la aplicación
3. Todos los cambios (Alta/Baja/Modificación) se persisten inmediatamente
4. El sistema valida formatos de precio y lotes
5. No se permiten códigos duplicados
6. El ListBox permite seleccionar artículos para facilitar la edición

---

**¡Sistema listo para evaluación! ??**
