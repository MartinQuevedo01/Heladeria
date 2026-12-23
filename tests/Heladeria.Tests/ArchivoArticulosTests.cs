using Heladeria;
using Xunit;

namespace Heladeria.Tests;

public class ArchivoArticulosTests : IDisposable
{
    private readonly string carpeta = Path.Combine(Path.GetTempPath(), "heladeria-" + Guid.NewGuid().ToString("N"));
    private readonly string ruta;

    public ArchivoArticulosTests()
    {
        Directory.CreateDirectory(carpeta);
        ruta = Path.Combine(carpeta, "heladeria.txt");
    }

    public void Dispose() => Directory.Delete(carpeta, recursive: true);

    [Fact]
    public void Si_el_archivo_no_existe_empieza_vacio()
    {
        ResultadoCarga resultado = new ArchivoArticulos(ruta).Cargar(new ListaEnlazada());

        Assert.Equal(0, resultado.Cargados);
        Assert.Null(resultado.RutaRespaldo);
    }

    [Fact]
    public void Lo_que_se_guarda_se_vuelve_a_leer_igual()
    {
        var archivo = new ArchivoArticulos(ruta);
        var original = new ListaEnlazada();
        original.InsertarAlFinal(new Articulo("H001", "Dulce de leche ñandú", 2500.50m, 10));
        original.InsertarAlFinal(new Articulo("H002", "Limón", 900, 0));

        archivo.Guardar(original);
        archivo.Guardar(original); // la segunda vez reemplaza un archivo que ya existe

        var leida = new ListaEnlazada();
        Assert.Equal(2, archivo.Cargar(leida).Cargados);
        Assert.Equal(
            original.ObtenerTodos().Select(articulo => articulo.ToFileFormat()),
            leida.ObtenerTodos().Select(articulo => articulo.ToFileFormat()));
    }

    [Fact]
    public void Lee_precios_con_coma_de_versiones_anteriores()
    {
        File.WriteAllText(ruta, "H001|Vainilla|2500,50|10\n");

        var lista = new ListaEnlazada();
        new ArchivoArticulos(ruta).Cargar(lista);

        Assert.Equal(2500.50m, lista.Buscar("H001")!.Precio);
    }

    [Fact]
    public void Una_linea_danada_no_corta_la_carga_y_deja_respaldo()
    {
        string contenido = "H001|Vainilla|2500.50|10\n"
            + "H002|Mix a|b|900|3\n"
            + "H003|Frutilla|1000|99999999999\n"
            + "\n"
            + "h001|Repetido|1|1\n"
            + "H005|Menta|2450.00|12\n";
        File.WriteAllText(ruta, contenido);

        var lista = new ListaEnlazada();
        ResultadoCarga resultado = new ArchivoArticulos(ruta).Cargar(lista);

        Assert.Equal(2, resultado.Cargados);
        Assert.Equal(3, resultado.LineasDescartadas.Count);
        Assert.NotNull(lista.Buscar("H005"));
        Assert.Equal(contenido, File.ReadAllText(resultado.RutaRespaldo!));
    }

    [Theory]
    [InlineData("Mix a|b", false)]
    [InlineData("dos\nlíneas", false)]
    [InlineData("  ", false)]
    [InlineData("Dulce de leche", true)]
    public void Detecta_textos_que_romperian_el_archivo(string texto, bool valido)
    {
        Assert.Equal(valido, Articulo.TextoValido(texto));
    }
}
