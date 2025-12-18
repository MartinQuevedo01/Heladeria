# Sistema de Gestión de Heladería

Sistema completo de gestión de artículos de heladería implementado en C# .NET 8 con Windows Forms.

## ?? Descripción

Este proyecto implementa un sistema de gestión de heladería utilizando **Lista Enlazada Simple** como estructura de datos dinámica principal, cumpliendo con todos los requisitos del parcial de Programación y Estructuras de Datos (PyED).

## ??? Características Principales

- ? **Lista Enlazada Simple**: Implementación con nodos y punteros
- ? **Persistencia de Datos**: Archivos secuenciales con StreamReader/StreamWriter
- ? **CRUD Completo**: Alta, Baja, Modificación y Consulta
- ? **Interfaz Gráfica**: Windows Forms intuitiva y funcional
- ? **Cálculo Automático**: Stock = Lotes × 15 (3 cajas de 5 unidades)
- ? **Validaciones**: Control de errores y formatos

## ?? Tecnologías

- **Lenguaje**: C# 12.0
- **Framework**: .NET 8
- **UI**: Windows Forms
- **Persistencia**: Archivos de texto (heladeria.txt)

## ?? Estructura del Proyecto

```
el que vaaaaa/
??? Articulo.cs         # Clase de entidad Articulo
??? Nodo.cs             # Clase Nodo para lista enlazada
??? ListaEnlazada.cs    # Implementación de lista enlazada
??? Form1.cs            # Lógica del formulario principal
??? Form1.Designer.cs   # Diseño de la interfaz
??? Program.cs          # Punto de entrada
??? README_PARCIAL.md   # Documentación detallada
```

## ?? Funcionalidades

### Operaciones Disponibles

1. **Alta de Artículos**: Agregar nuevos productos al inventario
2. **Baja de Artículos**: Eliminar productos por código (con confirmación)
3. **Modificación**: Actualizar datos de artículos existentes
4. **Ver Stock**: Visualizar todos los artículos y stock total
5. **Búsqueda**: Localizar artículos por código
6. **Cálculo Automático**: Stock se calcula en tiempo real

## ?? Formato de Datos

El archivo `heladeria.txt` utiliza el formato:
```
Codigo|Nombre|Precio|Lotes
H001|Helado Vainilla|2500.50|10
H002|Helado Chocolate|2800.00|15
```

## ?? Instalación y Ejecución

1. Clonar el repositorio:
```bash
git clone https://github.com/MartinQuevedo01/Heladeria.git
```

2. Abrir el proyecto en Visual Studio 2022

3. Compilar y ejecutar (F5)

## ?? Conceptos Implementados

- **Estructuras Dinámicas**: Lista Enlazada con nodos
- **Manejo de Punteros**: Referencias y reconexión
- **Persistencia**: Archivos secuenciales
- **POO**: Encapsulamiento y abstracción
- **Manejo de Excepciones**: try-catch para validaciones
- **HEAP vs STACK**: Gestión de memoria explicada

## ????? Autor

**Martín Quevedo**  
Parcial de Programación y Estructuras de Datos (PyED)

## ?? Licencia

Proyecto académico - 2024

---

Para más detalles técnicos, consultar [README_PARCIAL.md](README_PARCIAL.md)
