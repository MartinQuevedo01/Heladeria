namespace el_que_vaaaaa
{
    /// Clase Nodo - Tipo de Referencia (se almacena en el HEAP)

    /// Representa un nodo de la lista enlazada simple
  
    public class Nodo
    {
        // Dato: Referencia al objeto Articulo (TIPO DE REFERENCIA)
        public Articulo Dato { get; set; }

        // Puntero: Referencia al siguiente nodo (TIPO DE REFERENCIA)
        // Si es NULL, indica el final de la lista
        public Nodo Siguiente { get; set; }

        // Constructor por defecto
        public Nodo()
        {
            Dato = null; // NULL indica que no hay artículo
            Siguiente = null; // NULL indica que no hay siguiente nodo
        }

        // Constructor parametrizado
        // Se crea el objeto Nodo en el HEAP mediante 'new'
        public Nodo(Articulo articulo)
        {
            Dato = articulo; // Asigna la referencia al artículo
            Siguiente = null; // Inicialmente no apunta a ningún nodo
        }
    }
}
