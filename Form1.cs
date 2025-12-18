using System;
using System.IO;
using System.Windows.Forms;

namespace el_que_vaaaaa
{
    public partial class Form1 : Form
    {
        // TIPO DE REFERENCIA - Lista enlazada se crea en el HEAP
        private ListaEnlazada listaArticulos;
        
        // Ruta del archivo de persistencia
        private string rutaArchivo = "heladeria.txt";

        public Form1()
        {
            InitializeComponent();
            
            // Se crea el objeto ListaEnlazada en el HEAP mediante 'new'
            listaArticulos = new ListaEnlazada();
        }

        /// <summary>
        /// Evento que se ejecuta al cargar el formulario
        /// Carga los datos desde el archivo a la memoria (Lista Enlazada)
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            CargarDatosDesdeArchivo();
            ActualizarListBox();
        }

        /// <summary>
        /// Evento que se ejecuta al cerrar el formulario
        /// Guarda todos los datos de la memoria al archivo
        /// </summary>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            GuardarDatosEnArchivo();
        }

        /// <summary>
        /// Carga datos desde el archivo secuencial usando StreamReader
        /// Lee línea por línea hasta detectar EOF (End Of File)
        /// </summary>
        private void CargarDatosDesdeArchivo()
        {
            try
            {
                // Verifica si el archivo existe
                if (File.Exists(rutaArchivo))
                {
                    // StreamReader para leer el archivo secuencial
                    using (StreamReader sr = new StreamReader(rutaArchivo))
                    {
                        string linea;
                        
                        // Bucle que lee hasta detectar EOF (cuando ReadLine retorna NULL)
                        // NULL indica el FIN DE ARCHIVO (EOF)
                        while ((linea = sr.ReadLine()) != null)
                        {
                            try
                            {
                                // Convierte la línea del archivo en un objeto Articulo
                                // Se crea el objeto en el HEAP
                                Articulo articulo = Articulo.FromFileFormat(linea);
                                
                                // Inserta al final de la lista enlazada
                                listaArticulos.InsertarAlFinal(articulo);
                            }
                            catch (FormatException ex)
                            {
                                // try-catch para capturar errores de formato
                                MessageBox.Show($"Error al leer línea del archivo: {ex.Message}",
                                    "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        
                        // Aquí se detectó EOF (linea == null)
                    } // El StreamReader se cierra automáticamente aquí
                    
                    MessageBox.Show($"Se cargaron {listaArticulos.Contar()} artículos desde el archivo.",
                        "Carga Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Si el archivo no existe, se crea vacío
                    File.Create(rutaArchivo).Close();
                    MessageBox.Show("Archivo creado. No hay datos previos.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el archivo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Guarda todos los datos de la lista enlazada en el archivo
        /// Usa StreamWriter para escribir secuencialmente
        /// </summary>
        private void GuardarDatosEnArchivo()
        {
            try
            {
                // StreamWriter para escribir el archivo secuencial
                using (StreamWriter sw = new StreamWriter(rutaArchivo))
                {
                    // Obtiene todos los artículos recorriendo la lista con while hasta NULL
                    var articulos = listaArticulos.ObtenerTodos();
                    
                    // Escribe cada artículo en una línea del archivo
                    foreach (var articulo in articulos)
                    {
                        sw.WriteLine(articulo.ToFileFormat());
                    }
                } // El StreamWriter se cierra automáticamente aquí
                
                // No mostrar mensaje al cerrar para no molestar al usuario
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el archivo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Botón ALTA - Inserta un nuevo artículo
        /// </summary>
        private void btnAlta_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(txtCodigo.Text))
                {
                    MessageBox.Show("Debe ingresar un código.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCodigo.Focus();
                    return;
                }

                // Verifica que el código no exista
                if (listaArticulos.Buscar(txtCodigo.Text) != null)
                {
                    MessageBox.Show("El código ya existe. Use Modificar para actualizar.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Debe ingresar un nombre.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                // try-catch para capturar errores de formato en precio y lotes
                decimal precio;
                if (!decimal.TryParse(txtPrecio.Text, out precio) || precio < 0)
                {
                    MessageBox.Show("Debe ingresar un precio válido (número positivo).",
                        "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPrecio.Focus();
                    return;
                }

                int lotes;
                if (!int.TryParse(txtLotes.Text, out lotes) || lotes < 0)
                {
                    MessageBox.Show("Debe ingresar una cantidad de lotes válida (número entero positivo).",
                        "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtLotes.Focus();
                    return;
                }

                // Se crea el objeto Articulo en el HEAP mediante 'new'
                Articulo nuevoArticulo = new Articulo(
                    txtCodigo.Text.Trim(),
                    txtNombre.Text.Trim(),
                    precio,
                    lotes
                );

                // Inserta al final de la lista enlazada
                listaArticulos.InsertarAlFinal(nuevoArticulo);

                // Guarda en el archivo
                GuardarDatosEnArchivo();

                MessageBox.Show($"Artículo agregado exitosamente.\nStock calculado: {nuevoArticulo.Stock} unidades",
                    "Alta Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Actualiza el ListBox y limpia los campos
                ActualizarListBox();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al dar de alta el artículo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Botón BAJA - Elimina un artículo por código
        /// Implementa búsqueda y reconexión de punteros
        /// </summary>
        private void btnBaja_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCodigo.Text))
                {
                    MessageBox.Show("Debe ingresar un código para eliminar.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCodigo.Focus();
                    return;
                }

                // Busca el artículo para mostrar sus datos
                Articulo articulo = listaArticulos.Buscar(txtCodigo.Text.Trim());
                
                // Si es NULL, no existe
                if (articulo == null)
                {
                    MessageBox.Show("No se encontró un artículo con ese código.",
                        "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Confirmación
                DialogResult resultado = MessageBox.Show(
                    $"¿Está seguro de eliminar el artículo?\n\n{articulo.ToString()}",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    // Elimina implementando reconexión de punteros
                    if (listaArticulos.Eliminar(txtCodigo.Text.Trim()))
                    {
                        // Guarda cambios en el archivo
                        GuardarDatosEnArchivo();

                        MessageBox.Show("Artículo eliminado exitosamente.",
                            "Baja Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Actualiza el ListBox y limpia los campos
                        ActualizarListBox();
                        LimpiarCampos();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el artículo.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al dar de baja el artículo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Botón MODIFICAR - Actualiza los datos de un artículo existente
        /// </summary>
        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCodigo.Text))
                {
                    MessageBox.Show("Debe ingresar un código para modificar.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCodigo.Focus();
                    return;
                }

                // Busca el artículo
                Articulo articulo = listaArticulos.Buscar(txtCodigo.Text.Trim());
                
                // Si es NULL, no existe
                if (articulo == null)
                {
                    MessageBox.Show("No se encontró un artículo con ese código.",
                        "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Debe ingresar un nombre.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                // try-catch para capturar errores de formato
                decimal precio;
                if (!decimal.TryParse(txtPrecio.Text, out precio) || precio < 0)
                {
                    MessageBox.Show("Debe ingresar un precio válido (número positivo).",
                        "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPrecio.Focus();
                    return;
                }

                int lotes;
                if (!int.TryParse(txtLotes.Text, out lotes) || lotes < 0)
                {
                    MessageBox.Show("Debe ingresar una cantidad de lotes válida (número entero positivo).",
                        "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtLotes.Focus();
                    return;
                }

                // Modifica el artículo
                if (listaArticulos.Modificar(txtCodigo.Text.Trim(), txtNombre.Text.Trim(), precio, lotes))
                {
                    // Guarda cambios en el archivo
                    GuardarDatosEnArchivo();

                    MessageBox.Show($"Artículo modificado exitosamente.\nNuevo Stock: {articulo.Stock} unidades",
                        "Modificación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Actualiza el ListBox y limpia los campos
                    ActualizarListBox();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show("Error al modificar el artículo.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar el artículo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Botón VER STOCK - Muestra todos los artículos en el ListBox
        /// Recorre la lista con while hasta NULL
        /// </summary>
        private void btnVerStock_Click(object sender, EventArgs e)
        {
            ActualizarListBox();
            
            int totalStock = 0;
            var articulos = listaArticulos.ObtenerTodos();
            
            foreach (var art in articulos)
            {
                totalStock += art.Stock;
            }

            MessageBox.Show($"Total de artículos: {listaArticulos.Contar()}\n" +
                          $"Stock total: {totalStock} unidades",
                "Resumen de Stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Botón BUSCAR - Busca un artículo por código y muestra sus datos
        /// </summary>
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCodigo.Text))
                {
                    MessageBox.Show("Debe ingresar un código para buscar.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCodigo.Focus();
                    return;
                }

                // Busca el artículo en la lista enlazada
                Articulo articulo = listaArticulos.Buscar(txtCodigo.Text.Trim());
                
                // Si es NULL, no existe
                if (articulo == null)
                {
                    MessageBox.Show("No se encontró un artículo con ese código.",
                        "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                }
                else
                {
                    // Muestra los datos en los controles
                    txtNombre.Text = articulo.Nombre;
                    txtPrecio.Text = articulo.Precio.ToString();
                    txtLotes.Text = articulo.Lotes.ToString();
                    lblStockValor.Text = $"{articulo.Stock} unidades";

                    MessageBox.Show($"Artículo encontrado:\n\n{articulo.ToString()}",
                        "Búsqueda Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar el artículo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Botón LIMPIAR - Limpia todos los campos del formulario
        /// </summary>
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        /// <summary>
        /// Actualiza el ListBox con todos los artículos de la lista enlazada
        /// Usa un bucle while que recorre hasta NULL (fin de lista)
        /// </summary>
        private void ActualizarListBox()
        {
            listBoxArticulos.Items.Clear();

            if (listaArticulos.EstaVacia())
            {
                listBoxArticulos.Items.Add("No hay artículos registrados.");
                return;
            }

            // Obtiene todos los artículos (el método usa while hasta NULL)
            var articulos = listaArticulos.ObtenerTodos();

            foreach (var articulo in articulos)
            {
                listBoxArticulos.Items.Add(articulo.ToString());
            }
        }

        /// <summary>
        /// Limpia todos los campos de entrada
        /// </summary>
        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtLotes.Clear();
            lblStockValor.Text = "0 unidades";
            txtCodigo.Focus();
        }

        /// <summary>
        /// Evento que se ejecuta al cambiar el texto de txtLotes o txtPrecio
        /// Calcula y muestra el stock en tiempo real
        /// </summary>
        private void txtLotes_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int lotes;
                if (int.TryParse(txtLotes.Text, out lotes) && lotes >= 0)
                {
                    // Calcula el stock: Lotes * 15 (3 cajas de 5 unidades)
                    int stock = lotes * 15;
                    lblStockValor.Text = $"{stock} unidades";
                }
                else
                {
                    lblStockValor.Text = "0 unidades";
                }
            }
            catch
            {
                lblStockValor.Text = "0 unidades";
            }
        }

        /// <summary>
        /// Evento al seleccionar un artículo del ListBox
        /// Carga los datos en los campos para facilitar modificación/baja
        /// </summary>
        private void listBoxArticulos_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (listBoxArticulos.SelectedIndex >= 0)
                {
                    // Obtiene el artículo seleccionado
                    var articulos = listaArticulos.ObtenerTodos();
                    
                    if (listBoxArticulos.SelectedIndex < articulos.Count)
                    {
                        Articulo articuloSeleccionado = articulos[listBoxArticulos.SelectedIndex];
                        
                        // Carga los datos en los controles
                        txtCodigo.Text = articuloSeleccionado.Codigo;
                        txtNombre.Text = articuloSeleccionado.Nombre;
                        txtPrecio.Text = articuloSeleccionado.Precio.ToString();
                        txtLotes.Text = articuloSeleccionado.Lotes.ToString();
                        lblStockValor.Text = $"{articuloSeleccionado.Stock} unidades";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el artículo seleccionado: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
