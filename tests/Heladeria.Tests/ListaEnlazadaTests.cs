using Heladeria;
using Xunit;

namespace Heladeria.Tests;

public class ListaEnlazadaTests
{
    private static ListaEnlazada Crear(params string[] codigos)
    {
        var lista = new ListaEnlazada();
        foreach (string codigo in codigos)
        {
            lista.InsertarAlFinal(new Articulo(codigo, "Helado " + codigo, 1000, 1));
        }

        return lista;
    }

    private static string Codigos(ListaEnlazada lista) =>
        string.Join(",", lista.ObtenerTodos().Select(articulo => articulo.Codigo));

    [Fact]
    public void Una_lista_nueva_esta_vacia()
    {
        var lista = new ListaEnlazada();

        Assert.True(lista.EstaVacia());
        Assert.Equal(0, lista.Contar());
        Assert.False(lista.Eliminar("A"));
    }

    [Fact]
    public void Inserta_al_final_y_conserva_el_orden()
    {
        Assert.Equal("A,B,C", Codigos(Crear("A", "B", "C")));
    }

    [Theory]
    [InlineData("A", "B,C")]
    [InlineData("B", "A,C")]
    [InlineData("C", "A,B")]
    public void Al_eliminar_reconecta_los_punteros(string codigo, string esperado)
    {
        ListaEnlazada lista = Crear("A", "B", "C");

        Assert.True(lista.Eliminar(codigo));
        Assert.Equal(esperado, Codigos(lista));

        lista.InsertarAlFinal(new Articulo("D", "Helado D", 1000, 1));
        Assert.Equal(esperado + ",D", Codigos(lista));
    }

    [Fact]
    public void Eliminar_un_codigo_inexistente_no_cambia_nada()
    {
        ListaEnlazada lista = Crear("A", "B");

        Assert.False(lista.Eliminar("Z"));
        Assert.Equal("A,B", Codigos(lista));
    }

    [Theory]
    [InlineData("H001")]
    [InlineData("h001")]
    [InlineData(" H001 ")]
    public void Busca_sin_distinguir_mayusculas_ni_espacios(string codigo)
    {
        Assert.NotNull(Crear("H001").Buscar(codigo));
    }

    [Fact]
    public void Modifica_un_articulo_existente()
    {
        ListaEnlazada lista = Crear("A");

        Assert.True(lista.Modificar("A", "Limón", 1500, 4));
        Assert.False(lista.Modificar("Z", "Limón", 1500, 4));

        Articulo articulo = lista.Buscar("A")!;
        Assert.Equal("Limón", articulo.Nombre);
        Assert.Equal(60, articulo.Stock);
    }

    [Fact]
    public void El_stock_no_desborda_con_muchos_lotes()
    {
        Assert.Equal(32212254705L, Articulo.CalcularStock(int.MaxValue));
    }
}
