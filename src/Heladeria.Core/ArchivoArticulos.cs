namespace Heladeria;

/// <summary>Resultado de leer el archivo de artículos.</summary>
/// <param name="Cargados">Cantidad de artículos que pasaron a la lista.</param>
/// <param name="LineasDescartadas">Líneas que no se pudieron leer, con su número.</param>
/// <param name="RutaRespaldo">Copia del archivo original, si hubo líneas descartadas.</param>
public record ResultadoCarga(int Cargados, IReadOnlyList<string> LineasDescartadas, string? RutaRespaldo);

/// <summary>
/// Persistencia en un archivo secuencial de texto, un artículo por línea.
/// </summary>
public class ArchivoArticulos
{
    public string Ruta { get; }

    public ArchivoArticulos(string ruta)
    {
        Ruta = ruta;
    }

    /// <summary>
    /// Pasa los artículos del archivo a la lista. Si hay líneas dañadas o códigos repetidos,
    /// carga el resto y deja un respaldo del original: al guardar, esas líneas se pierden.
    /// </summary>
    public ResultadoCarga Cargar(ListaEnlazada lista)
    {
        var descartadas = new List<string>();
        int cargados = 0;

        if (!File.Exists(Ruta))
        {
            return new ResultadoCarga(0, descartadas, null);
        }

        using (StreamReader sr = new StreamReader(Ruta))
        {
            string? linea;
            int numero = 0;

            // ReadLine() devuelve null al llegar al fin de archivo (EOF)
            while ((linea = sr.ReadLine()) != null)
            {
                numero++;
                if (string.IsNullOrWhiteSpace(linea))
                {
                    continue;
                }

                Articulo? articulo = Articulo.FromFileFormat(linea);
                if (articulo == null || lista.Buscar(articulo.Codigo) != null)
                {
                    descartadas.Add($"Línea {numero}: {linea}");
                    continue;
                }

                lista.InsertarAlFinal(articulo);
                cargados++;
            }
        }

        string? respaldo = descartadas.Count > 0 ? Respaldar() : null;
        return new ResultadoCarga(cargados, descartadas, respaldo);
    }

    /// <summary>
    /// Guarda toda la lista. Escribe primero en un temporal y después reemplaza el archivo,
    /// así un corte a mitad de camino no deja los datos incompletos.
    /// </summary>
    public void Guardar(ListaEnlazada lista)
    {
        string temporal = Ruta + ".tmp";

        using (StreamWriter sw = new StreamWriter(temporal))
        {
            foreach (Articulo articulo in lista.ObtenerTodos())
            {
                sw.WriteLine(articulo.ToFileFormat());
            }
        }

        if (File.Exists(Ruta))
        {
            File.Replace(temporal, Ruta, null);
        }
        else
        {
            File.Move(temporal, Ruta);
        }
    }

    private string Respaldar()
    {
        string carpeta = Path.GetDirectoryName(Path.GetFullPath(Ruta))!;
        string nombre = $"{Path.GetFileNameWithoutExtension(Ruta)}-respaldo-{DateTime.Now:yyyyMMdd-HHmmss}.txt";
        string destino = Path.Combine(carpeta, nombre);
        File.Copy(Ruta, destino, overwrite: true);
        return destino;
    }
}
