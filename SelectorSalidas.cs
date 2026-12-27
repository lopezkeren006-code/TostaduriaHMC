using System.Drawing;
using System.Windows.Forms;
namespace Tostaduria;
internal static class SelectorSalidas
{
    internal static void Enlazar(Form propietario, ComboBox campo)
    {
        var menu = new ContextMenuStrip();
        bool abriendo = false;
        menu.Items.Add("Seleccionar salida");
        campo.ContextMenuStrip = menu;
        menu.Opening += (_, e) => {
            e.Cancel = true;
            if (!campo.Enabled || abriendo || propietario.IsDisposed) return;
            abriendo = true;
            propietario.BeginInvoke(new Action(() => {
                try {
                    if (!campo.Enabled || propietario.IsDisposed) return;
                    campo.DroppedDown = false;
                    using var ventana = Crear(campo.Items.Cast<object>().Select(x => x.ToString() ?? "").ToArray(), campo.Text);
                    if (ventana.ShowDialog(propietario) == DialogResult.OK && ventana.Tag is string valor && campo.Enabled) {
                        campo.SelectedItem = valor;
                        campo.Focus();
                    }
                } finally { abriendo = false; }
            }));
        };
        propietario.Disposed += (_, _) => menu.Dispose();
    }
    internal static Form Crear(string[] opciones, string actual)
    {
        var ventana = new Form { Text = "Salidas — Enter o clic derecho: elegir · Esc: salir",
            StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(400, 155),
            FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false,
            Font = new Font("Segoe UI", 9), Padding = new Padding(3) };
        var tabla = new DataGridView { Name = "TablaSalidas", Dock = DockStyle.Fill, ReadOnly = true,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
            MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = SystemColors.Window,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing, ColumnHeadersHeight = 22 };
        tabla.RowTemplate.Height = 22;
        tabla.Columns.Add("Salida", "Salida");
        foreach (string opcion in opciones) tabla.Rows.Add(opcion);
        void Escoger() {
            if (tabla.CurrentRow == null) return;
            ventana.Tag = Convert.ToString(tabla.CurrentRow.Cells[0].Value);
            ventana.DialogResult = DialogResult.OK;
        }
        tabla.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Escoger(); };
        tabla.CellMouseClick += (_, e) => { if (e.RowIndex >= 0 && e.Button == MouseButtons.Right) {
            tabla.CurrentCell = tabla.Rows[e.RowIndex].Cells[0]; Escoger(); } };
        tabla.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.Handled = e.SuppressKeyPress = true; Escoger(); } };
        ventana.KeyPreview = true;
        ventana.KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) {
            e.Handled = e.SuppressKeyPress = true; ventana.DialogResult = DialogResult.Cancel; ventana.Close(); } };
        ventana.Controls.Add(tabla);
        ventana.Shown += (_, _) => {
            foreach (DataGridViewRow fila in tabla.Rows)
                if (Convert.ToString(fila.Cells[0].Value) == actual) { tabla.CurrentCell = fila.Cells[0]; break; }
            tabla.Focus();
        };
        return ventana;
    }
}
