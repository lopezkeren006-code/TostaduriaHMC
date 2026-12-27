
using System;
using System.Data;
using System.Windows.Forms;

namespace Tostaduria
{
    public partial class FrmBuscarProducto : Form
    {
        private Func<bool> puedeAdministrar = () => false;
        public string CodigoSeleccionado { get; private set; } = "";
        public string NombreSeleccionado { get; private set; } = "";

        public FrmBuscarProducto()
        {
            InitializeComponent();
            btnAgregar.Click += (_, _) => Administrar(AgregarProducto);
            btnModificar.Click += (_, _) => Administrar(ModificarProducto);
            btnEliminar.Click += (_, _) => Administrar(EliminarProducto);
            dgv.SelectionChanged += (_, _) => ActualizarBotones();
            ActualizarBotones();
        }

        public FrmBuscarProducto(DataTable productos) : this(productos, () => false) { }

        public FrmBuscarProducto(DataTable productos, Func<bool> permisoAdministrador) : this()
        {
            puedeAdministrar = permisoAdministrador;
            dgv.DataSource = productos;
            ActualizarBotones();

            dgv.CellMouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    dgv.CurrentCell = dgv.Rows[e.RowIndex].Cells[0];
                    Seleccionar();
                }
            };

            dgv.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    Seleccionar();
            };

            dgv.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    Seleccionar();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    DialogResult = DialogResult.Cancel;
            };
        }

        private void ActualizarBotones()
        {
            bool administrador = puedeAdministrar();
            btnAgregar.Enabled = administrador;
            btnModificar.Enabled = administrador && dgv.SelectedRows.Count == 1;
            btnEliminar.Enabled = administrador && dgv.SelectedRows.Count == 1;
        }

        private void Administrar(Action accion)
        {
            try
            {
                ExigirAdministrador();
                accion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Productos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ExigirAdministrador()
        {
            if (!puedeAdministrar())
                throw new InvalidOperationException("Solo un administrador puede administrar productos.");
        }

        private (string Codigo, string Nombre) ProductoActual()
        {
            if (dgv.SelectedRows.Count != 1)
                throw new InvalidOperationException("Seleccione un producto en la tabla.");
            var fila = dgv.SelectedRows[0];
            return (Convert.ToString(fila.Cells["Codigo"].Value) ?? "",
                Convert.ToString(fila.Cells["Nombre"].Value) ?? "");
        }

        private void AgregarProducto()
        {
            using var editor = new FrmEditarProducto();
            if (editor.ShowDialog(this) != DialogResult.OK) return;
            ExigirAdministrador();
            CatalogoProductos.Agregar(editor.CodigoProducto, editor.NombreProducto);
            RefrescarProductos(editor.CodigoProducto);
        }

        private void ModificarProducto()
        {
            var producto = ProductoActual();
            using var editor = new FrmEditarProducto(producto.Codigo, producto.Nombre);
            if (editor.ShowDialog(this) != DialogResult.OK) return;
            ExigirAdministrador();
            CatalogoProductos.Modificar(producto.Codigo, editor.NombreProducto);
            RefrescarProductos(producto.Codigo);
        }

        private void EliminarProducto()
        {
            var producto = ProductoActual();
            if (MessageBox.Show(this,
                $"¿Desactivar el producto {producto.Codigo}: {producto.Nombre}?\n\nDejará de aparecer en las búsquedas. Los empaques guardados se conservarán.",
                "Eliminar producto", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            ExigirAdministrador();
            CatalogoProductos.Desactivar(producto.Codigo);
            RefrescarProductos();
        }

        private void RefrescarProductos(string codigo = "")
        {
            try
            {
                dgv.DataSource = CatalogoProductos.Listar();
                dgv.ClearSelection();
                dgv.CurrentCell = null;
                foreach (DataGridViewRow fila in dgv.Rows)
                {
                    if (Convert.ToString(fila.Cells["Codigo"].Value) != codigo) continue;
                    dgv.CurrentCell = fila.Cells["Codigo"];
                    fila.Selected = true;
                    break;
                }
                ActualizarBotones();
            }
            catch (Exception ex)
            {
                // No permita seleccionar productos de una lista que ya no está actualizada.
                dgv.DataSource = null;
                ActualizarBotones();
                MessageBox.Show(this,
                    "El cambio se guardó, pero no se pudo actualizar la lista. Cierre y vuelva a abrir la búsqueda.\n\n" + ex.Message,
                    "Productos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Seleccionar()
        {
            if (dgv.CurrentRow == null)
                return;

            CodigoSeleccionado =
                dgv.CurrentRow.Cells["Codigo"].Value?.ToString() ?? "";

            NombreSeleccionado =
                dgv.CurrentRow.Cells["Nombre"].Value?.ToString() ?? "";

            DialogResult = DialogResult.OK;
        }
    }
}
