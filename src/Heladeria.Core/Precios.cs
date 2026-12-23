using System.Globalization;
using System.Text.RegularExpressions;

namespace Heladeria;

/// <summary>
/// Lectura y presentación de precios. Todo pasa por acá para que "2500.50" y "2500,50"
/// valgan lo mismo en cualquier equipo, sin importar su configuración regional.
/// </summary>
public static class Precios
{
    private static readonly CultureInfo Argentina = CrearCulturaArgentina();

    // 2500 | 2500,5 | 2500.50
    private static readonly Regex Simple = new(@"^[0-9]+([.,][0-9]{1,2})?$");

    // 2.500 | 1.234.567,89 y también 2,500 | 1,234,567.89
    private static readonly Regex ConMiles = new(
        @"^[1-9][0-9]{0,2}((\.[0-9]{3})+(,[0-9]{1,2})?|(,[0-9]{3})+(\.[0-9]{1,2})?)$");

    /// <summary>
    /// Interpreta lo que escribió el usuario. Los precios llevan hasta dos decimales, así que
    /// un separador seguido de tres cifras solo puede ser de miles: "2.500" es dos mil quinientos.
    /// </summary>
    public static bool TryParse(string? texto, out decimal precio)
    {
        precio = 0;
        string limpio = (texto ?? string.Empty).Replace("$", string.Empty).Trim();

        string normalizado;
        if (Simple.IsMatch(limpio))
        {
            normalizado = limpio.Replace(',', '.');
        }
        else if (ConMiles.IsMatch(limpio))
        {
            // El primer separador que aparece es el de miles; el otro, si está, es el decimal
            char miles = limpio[limpio.IndexOfAny(new[] { '.', ',' })];
            normalizado = limpio.Replace(miles.ToString(), string.Empty).Replace(',', '.');
        }
        else
        {
            return false;
        }

        return decimal.TryParse(normalizado, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out precio);
    }

    /// <summary>Precio para mostrar: $2.500,50.</summary>
    public static string Mostrar(decimal precio) => "$" + precio.ToString("N2", Argentina);

    /// <summary>Precio para un campo editable: 2500,50.</summary>
    public static string ParaEditar(decimal precio) => precio.ToString("F2", Argentina);

    private static CultureInfo CrearCulturaArgentina()
    {
        // Se parte de la cultura invariante para no depender de lo que tenga instalado el equipo
        var cultura = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        cultura.NumberFormat.NumberDecimalSeparator = ",";
        cultura.NumberFormat.NumberGroupSeparator = ".";
        return cultura;
    }
}
