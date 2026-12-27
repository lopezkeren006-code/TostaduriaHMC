using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Text.Json;
namespace Tostaduria
{
    public partial class FrmGastos : Form
    {
        public FrmGastos() { InitializeComponent(); }
        public FrmGastos(Repositorio repositorio) : this()
        {
            repo = repositorio;
            CargarCatalogoCostos();
            ConfigurarComportamiento();
            ValidacionFormulario.Inicializar(this);
            var refrescarPantalla = Refrescar;
            Refrescar = () => { repo.ActualizarDesdeServidor(); refrescarPantalla(); };
        }
        private Repositorio repo = null!;
        private static string RutaCatalogoCostos => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TostaduriaHMC", "categorias-costos.json");
        private readonly TextBox buscador = new();
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Action Refrescar { get; private set; } = () => { };
        private Button Accion(string texto, Action evento)
        {
            Button boton = Descendientes(this).OfType<Button>().Single(b => b.Text == texto);
            boton.Click += (_, _) => Estilo.Intentar(() => { if (ValidacionFormulario.Comprobar(this, texto)) evento(); });
            return boton;
        }
        private static IEnumerable<Control> Descendientes(Control padre)
        {
            foreach (Control c in padre.Controls)
            {
                yield return c;
                foreach (Control hijo in Descendientes(c)) yield return hijo;
            }
        }
        private void Datos(object datos)
        {
            Tabla.DataSource = null; Tabla.Columns.Clear(); Tabla.DataSource = datos;
            Tabla.ColumnHeadersHeight = 42;
            float[] anchos = { 7F, 11F, 15F, 24F, 16F, 10F };
            int indice = 0;
            foreach (DataGridViewColumn c in Tabla.Columns)
            {
                c.HeaderText = c.Name.Replace("_", " ").Replace("Merma porcentaje", "Merma %").Replace("Numero", "No.");
                c.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                if (c.ValueType == typeof(decimal)) c.DefaultCellStyle.Format = Estilo.FormatoDecimal(c.Name);
                if (c.Name == "Descripcion")
                {
                    c.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                    c.ToolTipText = "Pase el cursor sobre una descripción para verla completa.";
                }
                c.FillWeight = anchos[Math.Min(indice, anchos.Length - 1)];
                indice++;
            }
            Tabla.CellToolTipTextNeeded -= DescripcionCompleta;
            Tabla.CellToolTipTextNeeded += DescripcionCompleta;
        }
        private void DescripcionCompleta(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && Tabla.Columns[e.ColumnIndex].DataPropertyName == "Descripcion")
                e.ToolTipText = Convert.ToString(Tabla.Rows[e.RowIndex].Cells[e.ColumnIndex].Value) ?? "";
        }
        private void Exportar() => Exportacion.Guardar(Tabla);
        private void ActualizarLotes(ComboBox c)
        {
            if (!c.Enabled) return;
            string texto = c.Text; c.Items.Clear();
            c.Items.AddRange(repo.Datos.Entradas.Select(x => x.Lote).Distinct().OrderBy(x => x).Cast<object>().ToArray());
            c.Text = texto;
        }
        private static string Lote(ComboBox c) => c.Text.Trim().ToUpperInvariant();
        private static void Bloquear(IEnumerable<Control> controles, bool bloqueado)
        {
            foreach (Control c in controles) c.Enabled = !bloqueado;
        }
        private void CargarCatalogoCostos()
        {
            var predeterminadas = categoria.Items.Cast<object>().Select(x => x.ToString() ?? "").ToList();
            categoria.Items.Clear();
            categoria.Items.AddRange(predeterminadas.Cast<object>().ToArray());
            categoria.SelectedIndex = -1;
        }
        private void GuardarCatalogoCostos(IEnumerable<string>? categorias = null)
        {
            string carpeta = Path.GetDirectoryName(RutaCatalogoCostos)!;
            Directory.CreateDirectory(carpeta);
            var lista = categorias?.ToList() ?? categoria.Items.Cast<object>().Select(x => x.ToString() ?? "").ToList();
            File.WriteAllText(RutaCatalogoCostos, JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true }));
        }
        private string? SolicitarCategoria(string titulo, string valorInicial = "", IWin32Window? propietario = null)
        {
            using var ventana = new Form
            {
                Text = titulo, FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false,
                ShowInTaskbar = false, ClientSize = new Size(360, 112), BackColor = Color.FromArgb(245, 242, 238),
                Font = Font
            };
            var entrada = new TextBox { Location = new Point(16, 16), Size = new Size(328, 26), Text = valorInicial, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var aceptar = new Button { Text = "GUARDAR", DialogResult = DialogResult.OK, Location = new Point(146, 60), Size = new Size(96, 34), BackColor = Color.FromArgb(112, 57, 25), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var cancelar = new Button { Text = "CANCELAR", DialogResult = DialogResult.Cancel, Location = new Point(248, 60), Size = new Size(96, 34), BackColor = Color.FromArgb(112, 57, 25), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            ventana.Controls.AddRange(new Control[] { entrada, aceptar, cancelar });
            ventana.AcceptButton = aceptar; ventana.CancelButton = cancelar;
            return ventana.ShowDialog(propietario ?? this) == DialogResult.OK ? entrada.Text.Trim() : null;
        }
        private void AbrirCatalogoCategorias()
        {
            var categorias = categoria.Items.Cast<object>().Select(x => x.ToString() ?? "").ToList();
            using var catalogo = new Form
            {
                Text = "Catálogo de categorías", FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false,
                ShowInTaskbar = false, ClientSize = new Size(684, 461), KeyPreview = true
            };
            var tablaCategorias = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White,
                MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            tablaCategorias.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "No.", Name = "Numero", ReadOnly = true, Width = 90, AutoSizeMode = DataGridViewAutoSizeColumnMode.None });
            tablaCategorias.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Categoría", Name = "Categoria", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            var pie = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 38, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(3, 4, 0, 0) };
            Button BotonCatalogo(string texto, int ancho) => new() { Text = texto.ToUpperInvariant(), Size = new Size(ancho, 25), UseVisualStyleBackColor = true, Margin = new Padding(3, 3, 3, 3) };
            var agregar = BotonCatalogo("Agregar", 78);
            var modificar = BotonCatalogo("Modificar", 88);
            var eliminarCategoria = BotonCatalogo("Eliminar", 78);
            pie.Controls.AddRange(new Control[] { agregar, modificar, eliminarCategoria });
            catalogo.Controls.Add(tablaCategorias);
            catalogo.Controls.Add(pie);

            void MostrarCategorias(string? seleccionar = null)
            {
                tablaCategorias.Rows.Clear();
                for (int i = 0; i < categorias.Count; i++) tablaCategorias.Rows.Add((i + 1).ToString(), categorias[i]);
                int indice = categorias.FindIndex(x => string.Equals(x, seleccionar, StringComparison.CurrentCultureIgnoreCase));
                if (indice < 0 && tablaCategorias.Rows.Count > 0) indice = 0;
                if (indice >= 0) tablaCategorias.CurrentCell = tablaCategorias.Rows[indice].Cells[1];
            }
            string? seleccion = categoria.SelectedItem?.ToString();
            MostrarCategorias(seleccion);
            string? ObtenerSeleccion() => tablaCategorias.CurrentRow?.Cells[1].Value?.ToString();
            void GuardarCategorias(string? seleccionar)
            {
                try { GuardarCatalogoCostos(categorias); MostrarCategorias(seleccionar); }
                catch (Exception ex) { MessageBox.Show(catalogo, "No se pudo guardar el catálogo: " + ex.Message, "Catálogo de categorías", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
            agregar.Click += (_, _) =>
            {
                string? nuevo = SolicitarCategoria("Agregar categoría", propietario: catalogo);
                if (nuevo == null) return;
                if (nuevo.Length == 0) { MessageBox.Show(catalogo, "Escriba el nombre de la categoría.", "Catálogo de categorías", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                if (categorias.Any(x => string.Equals(x, nuevo, StringComparison.CurrentCultureIgnoreCase)))
                { MessageBox.Show(catalogo, "Esa categoría ya existe.", "Catálogo de categorías", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                categorias.Add(nuevo); GuardarCategorias(nuevo);
            };
            modificar.Click += (_, _) =>
            {
                string? actual = ObtenerSeleccion();
                if (actual == null) return;
                string? nuevo = SolicitarCategoria("Modificar categoría", actual, catalogo);
                if (nuevo == null) return;
                if (nuevo.Length == 0) { MessageBox.Show(catalogo, "Escriba el nombre de la categoría.", "Catálogo de categorías", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                if (categorias.Any(x => !string.Equals(x, actual, StringComparison.CurrentCultureIgnoreCase) && string.Equals(x, nuevo, StringComparison.CurrentCultureIgnoreCase)))
                { MessageBox.Show(catalogo, "Esa categoría ya existe.", "Catálogo de categorías", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                int indice = categorias.FindIndex(x => string.Equals(x, actual, StringComparison.CurrentCultureIgnoreCase));
                categorias[indice] = nuevo; GuardarCategorias(nuevo);
            };
            eliminarCategoria.Click += (_, _) =>
            {
                string? actual = ObtenerSeleccion();
                if (actual == null) return;
                if (categorias.Count <= 1) { MessageBox.Show(catalogo, "Debe quedar al menos una categoría en el catálogo.", "Catálogo de categorías", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                if (MessageBox.Show(catalogo, $"¿Eliminar la categoría ‘{actual}’ del catálogo? Los costos ya registrados no se modificarán.", "Eliminar categoría", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                int indice = categorias.FindIndex(x => string.Equals(x, actual, StringComparison.CurrentCultureIgnoreCase));
                categorias.RemoveAt(indice);
                GuardarCategorias(categorias[Math.Min(indice, categorias.Count - 1)]);
            };
            tablaCategorias.CellMouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                    tablaCategorias.CurrentCell = tablaCategorias.Rows[e.RowIndex].Cells[1];
            };
            tablaCategorias.CellDoubleClick += (_, _) => catalogo.DialogResult = DialogResult.OK;
            catalogo.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Escape) { catalogo.DialogResult = DialogResult.Cancel; e.Handled = true; }
                else if (e.KeyCode == Keys.Enter && tablaCategorias.CurrentRow != null) { catalogo.DialogResult = DialogResult.OK; e.Handled = true; }
            };
            catalogo.Shown += (_, _) => tablaCategorias.Focus();
            if (catalogo.ShowDialog(this) == DialogResult.OK || tablaCategorias.CurrentRow != null)
            {
                string? elegida = ObtenerSeleccion();
                categoria.BeginUpdate();
                categoria.Items.Clear();
                categoria.Items.AddRange(categorias.Cast<object>().ToArray());
                if (elegida != null) categoria.SelectedItem = elegida;
                else if (categoria.Items.Count > 0) categoria.SelectedIndex = 0;
                categoria.EndUpdate();
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (NavegacionTeclado.IntentarMover(this, keyData, navegarCaptura: true)) return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void ConfigurarComportamiento()
        {

        var p=this;var fecha=this.fecha;var categoria=this.categoria;var descripcion=this.descripcion;var proveedor=this.proveedor;var monto=this.monto;bool guardado=false;

        // Buscador compacto encima de la tabla, con los mismos tonos del formulario.
        var barraBusqueda = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.FromArgb(245, 242, 238), Padding = new Padding(8, 5, 8, 5) };
        var etiquetaBusqueda = new Label { Text = "Buscar:", AutoSize = true, Font = Font, ForeColor = Color.FromArgb(0, 0, 0), Location = new Point(8, 10) };
        buscador.BorderStyle = BorderStyle.FixedSingle;
        buscador.BackColor = Color.White;
        buscador.ForeColor = Color.FromArgb(0, 0, 0);
        buscador.Font = Font;
        buscador.Location = new Point(72, 6);
        buscador.Size = new Size(300, 25);
        buscador.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        buscador.PlaceholderText = "Descripción o categoría";
        barraBusqueda.Controls.Add(etiquetaBusqueda);
        barraBusqueda.Controls.Add(buscador);
        Controls.Add(barraBusqueda);
        // Orden de acoplamiento: formulario, botones, buscador y finalmente tabla.
        Controls.SetChildIndex(barraBusqueda, 2);

        Action actualizarDatos = () =>
        {
            var costos = repo.Datos.Gastos.OrderByDescending(x => x.Numero).ToList();
            string consulta = buscador.Text.Trim();
            var visibles = string.IsNullOrEmpty(consulta) ? costos : costos.Where(x =>
                x.Descripcion.Contains(consulta, StringComparison.CurrentCultureIgnoreCase) ||
                x.Categoria.Contains(consulta, StringComparison.CurrentCultureIgnoreCase)).ToList();
            p.Datos(visibles.Select(x => new { x.Numero, Fecha = x.Fecha.ToShortDateString(), x.Categoria, x.Descripcion, x.Proveedor, x.Monto }).ToList());
        };
        buscador.TextChanged += (_, _) => actualizarDatos();

        categoria.MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Right && categoria.Enabled)
                AbrirCatalogoCategorias();
        };
        
        var guardar=p.Accion("GUARDAR",()=>{if(guardado)return;repo.RegistrarGasto(fecha.Value,categoria.Text,descripcion.Text,proveedor.Text,string.Empty,monto.Value);guardado=true;p.Refrescar();Estilo.Mostrar("Gasto guardado. Los pesos de Entrada no registran costos; registre la compra aquí una sola vez.");});
        p.Accion("NUEVO / LIMPIAR",()=>{ if (!CambiosPendientes.Confirmar(this, "limpiar el formulario")) return;guardado=false;fecha.Value=DateTime.Today;categoria.SelectedIndex=-1;descripcion.Clear();proveedor.Clear();monto.Value=0;p.Refrescar();});p.Accion("EXPORTAR CSV",p.Exportar);
        EliminacionRegistros.Enlazar(this, repo, eliminar, Tabla, "Numero", "el gasto",
            id => repo.EliminarGasto(Convert.ToInt32(id)), () => Refrescar());
        p.Refrescar=()=>{guardar.Enabled=!guardado;Bloquear(new Control[]{fecha,categoria,descripcion,proveedor,monto},guardado);actualizarDatos();};
    

        CambiosPendientes.Registrar(this, () => !guardado && (descripcion.TextLength > 0 || proveedor.TextLength > 0 || monto.Value != 0 || fecha.Value.Date != DateTime.Today));

        }
    }
}
