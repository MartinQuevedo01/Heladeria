using System.Globalization;
using Heladeria;
using Xunit;

namespace Heladeria.Tests;

public class PreciosTests
{
    [Theory]
    [InlineData("2500", "2500")]
    [InlineData("2500.50", "2500.50")]
    [InlineData("2500,50", "2500.50")]
    [InlineData("2500,5", "2500.5")]
    [InlineData("2.500", "2500")]
    [InlineData("2.500,50", "2500.50")]
    [InlineData("2,500.50", "2500.50")]
    [InlineData("1.234.567", "1234567")]
    [InlineData(" $ 900 ", "900")]
    [InlineData("0", "0")]
    public void Interpreta_los_formatos_habituales(string texto, string esperado)
    {
        Assert.True(Precios.TryParse(texto, out decimal precio));
        Assert.Equal(decimal.Parse(esperado, CultureInfo.InvariantCulture), precio);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("abc")]
    [InlineData("-5")]
    [InlineData("25,5000")]
    [InlineData("0.500")]
    [InlineData("1.23.456")]
    [InlineData("1,234,56")]
    [InlineData("99999999999999999999999999999999")]
    public void Rechaza_lo_que_no_es_un_precio(string? texto)
    {
        Assert.False(Precios.TryParse(texto, out _));
    }

    [Theory]
    [InlineData("es-AR")]
    [InlineData("en-US")]
    public void No_depende_de_la_configuracion_regional(string cultura)
    {
        CultureInfo anterior = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(cultura);

            Assert.True(Precios.TryParse("2500.50", out decimal precio));
            Assert.Equal(2500.50m, precio);
            Assert.Equal("$2.500,50", Precios.Mostrar(precio));

            string linea = new Articulo("H001", "Vainilla", precio, 10).ToFileFormat();
            Assert.Equal("H001|Vainilla|2500.50|10", linea);
            Assert.Equal(2500.50m, Articulo.FromFileFormat(linea)!.Precio);
        }
        finally
        {
            CultureInfo.CurrentCulture = anterior;
        }
    }
}
