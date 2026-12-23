namespace Heladeria.App;

public partial class FormPrincipal : Form
{
    // TIPO DE REFERENCIA - La lista enlazada se crea en el HEAP
    private readonly ListaEnlazada listaArticulos = new ListaEnlazada();

    // El archivo vive al lado del ejecutable, sin importar desde dónde se lo abra
    private readonly ArchivoArticulos archivo =
        new ArchivoArticulos(Path.Combine(AppContext.BaseDirectory, "heladeria.txt"));

    // Si la carga falló, no se guarda: se pisarían los datos con una lista vacía
    private bool datosCargados;

    public FormPrincipal()
    {
        InitializeComponent();
    }

    // ---------- Persistencia ----------

    private void FormPrincipal_Load(object? sender, EventArgs e)
    {
        MinimumSize = Size; // El tamaño ya viene escalado a la pantalla del equipo
        AjustarColumnas();

        try
        {
            ResultadoCarga resultado = archivo.Cargar(listaArticulos);
            datosCargados = true;
            ActualizarTabla();
            MostrarEstado($"Se cargaron {resultado.Cargados} artículos.");

            if (resultado.RutaRespaldo != null)
            {
                MessageBox.Show(
                    "Estas líneas del archivo están dañadas o repiten un código, y no se cargaron:\n\n"
                    + string.Join("\n", resultado.LineasDescartadas.Take(10))
                    + $"\n\nEl archivo original quedó copiado en {Path.GetFileName(resultado.RutaRespaldo)}.",
                    "Líneas sin cargar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            datosCargados = false;
            HabilitarEdicion(false);
            MostrarEstado("No se pudieron leer los datos. La edición quedó deshabilitada.");
            MostrarError($"No se pudo leer {archivo.Ruta}.\n\n{ex.Message}\n\n"
                + "Cerrá la aplicación, revisá el archivo y volvé a abrirla. Los datos no se modificaron.");
        }
    }

    private void FormPrincipal_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (datosCargados)
        {
            Guardar();
        }
    }

    private bool Guardar()
    {
        try
        {
            archivo.Guardar(listaArticulos);
            return true;
        }
        catch (Exception ex)
        {
            MostrarError($"No se pudieron guardar los cambios en {archivo.Ruta}.\n\n{ex.Message}");
            return false;
        }
    }

    // ---------- Operaciones ----------

    private void btnAlta_Click(object? sender, EventArgs e)
    {
        if (!LeerCodigo(out string codigo))
        {
            return;
        }

        if (listaArticulos.Buscar(codigo) != null)
        {
            Avisar($"El código {codigo} ya existe. Para cambiar sus datos usá Modificar.", txtCodigo);
            return;
        }

        if (!LeerDatos(out string nombre, out decimal precio, out int lotes))
        {
            return;
        }

        // Se crea el objeto en el HEAP y se engancha al final de la lista
        listaArticulos.InsertarAlFinal(new Articulo(codigo, nombre, precio, lotes));
        Confirmar($"Alta de {nombre}: {Articulo.CalcularStock(lotes)} unidades en stock.");
    }

    private void btnBaja_Click(object? sender, EventArgs e)
    {
        if (!LeerCodigo(out string codigo) || !Encontrar(codigo, out Articulo articulo))
        {
            return;
        }

        DialogResult respuesta = MessageBox.Show(
            $"¿Eliminar este artículo?\n\n{articulo}",
            "Confirmar baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

        // Eliminar busca el nodo anterior y reconecta los punteros
        if (respuesta == DialogResult.Yes && listaArticulos.Eliminar(codigo))
        {
            Confirmar($"Baja de {articulo.Nombre}.");
        }
    }

    private void btnModificar_Click(object? sender, EventArgs e)
    {
        if (!LeerCodigo(out string codigo) || !Encontrar(codigo, out _)
            || !LeerDatos(out string nombre, out decimal precio, out int lotes))
        {
            return;
        }

        listaArticulos.Modificar(codigo, nombre, precio, lotes);
        Confirmar($"{nombre} actualizado: {Articulo.CalcularStock(lotes)} unidades en stock.");
    }

    private void btnBuscar_Click(object? sender, EventArgs e)
    {
        if (LeerCodigo(out string codigo) && Encontrar(codigo, out Articulo articulo))
        {
            MostrarEnCampos(articulo);
            MostrarEstado($"Encontrado: {articulo}");
        }
    }

    private void btnVerStock_Click(object? sender, EventArgs e)
    {
        ActualizarTabla();
        long total = listaArticulos.ObtenerTodos().Sum(articulo => articulo.Stock);

        MessageBox.Show($"Artículos: {listaArticulos.Contar()}\nStock total: {total} unidades",
            "Resumen de stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnLimpiar_Click(object? sender, EventArgs e)
    {
        LimpiarCampos();
    }

    /// <summary>Calcula el stock mientras se escriben los lotes.</summary>
    private void txtLotes_TextChanged(object? sender, EventArgs e)
    {
        bool valido = LeerLotes(txtLotes.Text, out int lotes);
        lblStockValor.Text = $"{(valido ? Articulo.CalcularStock(lotes) : 0)} unidades";
    }

    /// <summary>Al elegir una fila, pasa sus datos a los campos para modificar o dar de baja.</summary>
    private void tablaArticulos_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (tablaArticulos.SelectedItems.Count > 0 && tablaArticulos.SelectedItems[0].Tag is Articulo articulo)
        {
            MostrarEnCampos(articulo);
        }
    }

    // ---------- Validaciones ----------

    private bool LeerCodigo(out string codigo)
    {
        codigo = txtCodigo.Text.Trim();
        return ValidarTexto(codigo, "código", txtCodigo);
    }

    private bool LeerDatos(out string nombre, out decimal precio, out int lotes)
    {
        nombre = txtNombre.Text.Trim();
        precio = 0;
        lotes = 0;

        if (!ValidarTexto(nombre, "nombre", txtNombre))
        {
            return false;
        }

        if (!Precios.TryParse(txtPrecio.Text, out precio))
        {
            Avisar("El precio no es válido. Escribilo así: 2500 o 2500,50.", txtPrecio);
            return false;
        }

        if (!LeerLotes(txtLotes.Text, out lotes))
        {
            Avisar("Los lotes tienen que ser un número entero, por ejemplo 10.", txtLotes);
            return false;
        }

        return true;
    }

    private static bool LeerLotes(string texto, out int lotes) =>
        int.TryParse(texto.Trim(), out lotes) && lotes >= 0;

    private bool ValidarTexto(string texto, string campo, TextBox control)
    {
        if (texto.Length == 0)
        {
            Avisar($"Falta el {campo}.", control);
            return false;
        }

        if (!Articulo.TextoValido(texto))
        {
            Avisar($"El {campo} no puede tener el símbolo {Articulo.Separador}, porque separa los datos en el archivo.", control);
            return false;
        }

        return true;
    }

    private bool Encontrar(string codigo, out Articulo articulo)
    {
        Articulo? encontrado = listaArticulos.Buscar(codigo);
        articulo = encontrado!;

        if (encontrado == null)
        {
            Avisar($"No hay ningún artículo con el código {codigo}.", txtCodigo);
        }

        return encontrado != null;
    }

    // ---------- Pantalla ----------

    /// <summary>Guarda, refresca la tabla y deja el formulario listo para otra operación.</summary>
    private void Confirmar(string mensaje)
    {
        bool guardado = Guardar();
        ActualizarTabla();
        LimpiarCampos();
        MostrarEstado(guardado ? mensaje : $"{mensaje} Falta guardarlo en el archivo.");
    }

    private void ActualizarTabla()
    {
        tablaArticulos.BeginUpdate();
        tablaArticulos.Items.Clear();

        // ObtenerTodos recorre la lista con un while hasta llegar a null
        foreach (Articulo articulo in listaArticulos.ObtenerTodos())
        {
            tablaArticulos.Items.Add(new ListViewItem(new[]
            {
                articulo.Codigo,
                articulo.Nombre,
                Precios.Mostrar(articulo.Precio),
                articulo.Lotes.ToString(),
                articulo.Stock.ToString(),
            })
            { Tag = articulo });
        }

        tablaArticulos.EndUpdate();
    }

    private void tablaArticulos_Resize(object? sender, EventArgs e) => AjustarColumnas();

    /// <summary>El nombre ocupa el ancho que dejan libre las otras columnas.</summary>
    private void AjustarColumnas()
    {
        int otras = colCodigo.Width + colPrecio.Width + colLotes.Width + colStock.Width;
        colNombre.Width = Math.Max(120, tablaArticulos.ClientSize.Width - otras);
    }

    private void MostrarEnCampos(Articulo articulo)
    {
        txtCodigo.Text = articulo.Codigo;
        txtNombre.Text = articulo.Nombre;
        txtPrecio.Text = Precios.ParaEditar(articulo.Precio);
        txtLotes.Text = articulo.Lotes.ToString();
    }

    private void LimpiarCampos()
    {
        txtCodigo.Clear();
        txtNombre.Clear();
        txtPrecio.Clear();
        txtLotes.Clear();
        txtCodigo.Focus();
    }

    private void HabilitarEdicion(bool habilitar)
    {
        groupBoxDatos.Enabled = habilitar;
        btnAlta.Enabled = habilitar;
        btnBaja.Enabled = habilitar;
        btnModificar.Enabled = habilitar;
        btnVerStock.Enabled = habilitar;
        btnBuscar.Enabled = habilitar;
        btnLimpiar.Enabled = habilitar;
    }

    private void MostrarEstado(string mensaje) => lblEstado.Text = mensaje;

    private static void Avisar(string mensaje, Control control)
    {
        MessageBox.Show(mensaje, "Revisá los datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        control.Focus();
    }

    private static void MostrarError(string mensaje) =>
        MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
