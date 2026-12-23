namespace Heladeria;

/// <summary>
/// Nodo de la lista enlazada simple.
/// Es un tipo de referencia: cada nodo vive en el HEAP.
/// </summary>
public class Nodo
{
    /// <summary>Referencia al artículo que guarda el nodo.</summary>
    public Articulo Dato { get; }

    /// <summary>Puntero al siguiente nodo. Si es null, es el último de la lista.</summary>
    public Nodo? Siguiente { get; set; }

    public Nodo(Articulo articulo)
    {
        Dato = articulo;
        Siguiente = null; // Un nodo nuevo todavía no apunta a nadie
    }
}
