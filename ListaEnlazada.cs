using System;
using System.Collections.Generic;

namespace el_que_vaaaaa
{
    /// <summary>
    /// Clase ListaEnlazada - Implementación de Lista Enlazada Simple
    /// Gestiona los nodos con artículos
    /// </summary>
    public class ListaEnlazada
    {
        // Puntero al primer nodo de la lista (Cabeza)
        // TIPO DE REFERENCIA - Si es NULL, la lista está vacía
        private Nodo cabeza;

        // Constructor
        public ListaEnlazada()
        {
            cabeza = null; // Lista inicialmente vacía (NULL)
        }

        /// <summary>
        /// Inserta un artículo al final de la lista
        /// Se usa para cargar datos del archivo a memoria
        /// </summary>
        public void InsertarAlFinal(Articulo articulo)
        {
            // Se crea un nuevo nodo en el HEAP mediante 'new'
            Nodo nuevoNodo = new Nodo(articulo);

            // Si la lista está vacía (cabeza es NULL)
            if (cabeza == null)
            {
                cabeza = nuevoNodo; // El nuevo nodo se convierte en la cabeza
            }
            else
            {
                // Recorrer hasta el último nodo
                Nodo actual = cabeza;
                
                // Bucle while que avanza hasta que Siguiente sea NULL
                // NULL indica el fin de la lista
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente; // Avanza al siguiente nodo
                }

                // Conectar el último nodo con el nuevo nodo
                actual.Siguiente = nuevoNodo;
            }
        }

        /// <summary>
        /// Busca un artículo por código
        /// </summary>
        public Articulo Buscar(string codigo)
        {
            Nodo actual = cabeza;

            // Recorre la lista hasta encontrar el artículo o llegar al final (NULL)
            while (actual != null)
            {
                if (actual.Dato.Codigo == codigo)
                {
                    return actual.Dato; // Retorna el artículo encontrado
                }
                actual = actual.Siguiente;
            }

            return null; // NULL indica que no se encontró el artículo
        }

        /// <summary>
        /// Elimina un artículo por código
        /// Implementa la lógica de búsqueda y reconexión de punteros
        /// </summary>
        public bool Eliminar(string codigo)
        {
            // Si la lista está vacía (NULL)
            if (cabeza == null)
            {
                return false;
            }

            // Caso especial: el nodo a eliminar es la cabeza
            if (cabeza.Dato.Codigo == codigo)
            {
                cabeza = cabeza.Siguiente; // Reconectar: la cabeza ahora apunta al segundo nodo
                return true;
            }

            // Buscar el nodo anterior al que se va a eliminar
            Nodo actual = cabeza;
            
            // Recorre hasta encontrar el nodo o llegar al final (NULL)
            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.Dato.Codigo == codigo)
                {
                    // RECONEXIÓN DE PUNTEROS:
                    // El nodo actual salta al siguiente del siguiente
                    // eliminando la referencia al nodo intermedio
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    return true;
                }
                actual = actual.Siguiente;
            }

            return false; // No se encontró el artículo
        }

        /// <summary>
        /// Modifica un artículo existente
        /// </summary>
        public bool Modificar(string codigo, string nuevoNombre, decimal nuevoPrecio, int nuevosLotes)
        {
            Articulo articulo = Buscar(codigo);
            
            // Si NULL, el artículo no existe
            if (articulo == null)
            {
                return false;
            }

            // Modificar los datos del artículo existente
            articulo.Nombre = nuevoNombre;
            articulo.Precio = nuevoPrecio;
            articulo.Lotes = nuevosLotes;

            return true;
        }

        /// <summary>
        /// Obtiene todos los artículos de la lista
        /// Recorre la lista con un bucle while hasta que el puntero sea NULL
        /// </summary>
        public List<Articulo> ObtenerTodos()
        {
            List<Articulo> lista = new List<Articulo>();
            Nodo actual = cabeza;

            // Bucle while que avanza hasta que el puntero sea NULL (fin de lista)
            while (actual != null)
            {
                lista.Add(actual.Dato); // Agrega el artículo a la lista
                actual = actual.Siguiente; // Avanza al siguiente nodo
            }

            return lista;
        }

        /// <summary>
        /// Verifica si la lista está vacía
        /// </summary>
        public bool EstaVacia()
        {
            return cabeza == null; // NULL indica lista vacía
        }

        /// <summary>
        /// Limpia toda la lista
        /// </summary>
        public void Limpiar()
        {
            cabeza = null; // Al poner NULL, se pierde la referencia a todos los nodos
        }

        /// <summary>
        /// Cuenta la cantidad de artículos en la lista
        /// </summary>
        public int Contar()
        {
            int contador = 0;
            Nodo actual = cabeza;

            // Recorre hasta NULL (fin de lista)
            while (actual != null)
            {
                contador++;
                actual = actual.Siguiente;
            }

            return contador;
        }
    }
}
