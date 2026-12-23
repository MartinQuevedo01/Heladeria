using System.Globalization;

namespace Heladeria;

/// <summary>
/// Artículo de la heladería.
/// Es un tipo de referencia: se almacena en el HEAP.
/// </summary>
public class Articulo
{
    /// <summary>Cada lote trae 3 cajas de 5 unidades.</summary>
    public const int UnidadesPorLote = 3 * 5;

    /// <summary>Separador de campos en el archivo. Por eso no puede aparecer en los textos.</summary>
    public const char Separador = '|';

    public string Codigo { get; }
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public int Lotes { get; set; }

    /// <summary>Stock en unidades. Es long para que muchos lotes no desborden.</summary>
    public long Stock => CalcularStock(Lotes);

    public Articulo(string codigo, string nombre, decimal precio, int lotes)
    {
        Codigo = codigo;
        Nombre = nombre;
        Precio = precio;
        Lotes = lotes;
    }

    public static long CalcularStock(int lotes) => (long)lotes * UnidadesPorLote;

    /// <summary>Indica si un código o nombre se puede guardar sin romper el archivo.</summary>
    public static bool TextoValido(string texto) =>
        !string.IsNullOrWhiteSpace(texto) && texto.IndexOfAny(new[] { Separador, '\r', '\n' }) < 0;

    public override string ToString() =>
        $"{Codigo} - {Nombre} - {Precios.Mostrar(Precio)} - {Lotes} lotes ({Stock} unidades)";

    /// <summary>
    /// Convierte el artículo en una línea del archivo: Codigo|Nombre|Precio|Lotes.
    /// El precio va siempre con punto decimal, sin depender de la configuración regional.
    /// </summary>
    public string ToFileFormat() => string.Join(
        Separador.ToString(),
        Codigo,
        Nombre,
        Precio.ToString(CultureInfo.InvariantCulture),
        Lotes.ToString(CultureInfo.InvariantCulture));

    /// <summary>
    /// Lee una línea del archivo. Devuelve null si está dañada, sin lanzar excepciones,
    /// para que una línea mala no corte la carga de las demás.
    /// </summary>
    public static Articulo? FromFileFormat(string linea)
    {
        string[] datos = linea.Split(Separador);
        if (datos.Length != 4)
        {
            return null;
        }

        string codigo = datos[0].Trim();
        string nombre = datos[1].Trim();

        // Las versiones anteriores guardaban el precio con coma en equipos en español
        string precioTexto = datos[2].Trim().Replace(',', '.');

        if (!TextoValido(codigo) || !TextoValido(nombre)
            || !decimal.TryParse(precioTexto, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal precio)
            || !int.TryParse(datos[3].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int lotes))
        {
            return null;
        }

        return new Articulo(codigo, nombre, precio, lotes);
    }
}
