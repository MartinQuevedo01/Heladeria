using System;

namespace el_que_vaaaaa
{
    /// <summary>
    /// Clase Articulo - Tipo de Referencia (se almacena en el HEAP)
    /// Representa un artículo de la heladería
    /// </summary>
    public class Articulo
    {
        // Propiedades del artículo
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Lotes { get; set; }

        // Propiedad calculada: Stock = Lotes * 15 (3 cajas de 5 unidades)
        public int Stock
        {
            get { return Lotes * 15; }
        }

        // Constructor por defecto
        public Articulo()
        {
            Codigo = string.Empty;
            Nombre = string.Empty;
            Precio = 0;
            Lotes = 0;
        }

        // Constructor parametrizado
        // Aquí se crea el objeto en el HEAP mediante 'new'
        public Articulo(string codigo, string nombre, decimal precio, int lotes)
        {
            Codigo = codigo;
            Nombre = nombre;
            Precio = precio;
            Lotes = lotes;
        }

        // Método para mostrar el artículo en formato legible
        public override string ToString()
        {
            return $"Código: {Codigo} | Nombre: {Nombre} | Precio: ${Precio:F2} | Lotes: {Lotes} | Stock: {Stock} unidades";
        }

        // Método para convertir el artículo a formato de archivo (separado por pipes)
        public string ToFileFormat()
        {
            return $"{Codigo}|{Nombre}|{Precio}|{Lotes}";
        }

        // Método estático para crear un artículo desde una línea del archivo
        public static Articulo FromFileFormat(string linea)
        {
            string[] datos = linea.Split('|');
            if (datos.Length == 4)
            {
                return new Articulo(
                    datos[0],
                    datos[1],
                    decimal.Parse(datos[2]),
                    int.Parse(datos[3])
                );
            }
            throw new FormatException("Formato de línea inválido en el archivo.");
        }
    }
}
