using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace Tostaduria;
internal static class SelectorLotes
{
    internal static void Enlazar(Form propietario, ComboBox campo, Repositorio repo)
    {
        var menu = new ContextMenuStrip();
        bool abriendo = false;
        campo.ContextMenuStrip = menu;
        // El menú del ComboBox sustituye también el menú de edición de su cuadro de texto.
        menu.Items.Add("Seleccionar lote");
        menu.Opening += (_, e) => {
            e.Cancel = true;
            if (!campo.Enabled || abriendo || propietario.IsDisposed) return;
            abriendo = true;
            propietario.BeginInvoke(new Action(() => {
                try {
                    if (!campo.Enabled || propietario.IsDisposed) return;
                    using var ventana = Crear(campo.Text, repo);
                    if (ventana.ShowDialog(propietario) == DialogResult.OK && ventana.Tag is string lote && campo.Enabled) {
                        campo.Text = lote;
                        campo.Focus();
                    }
                } finally { abriendo = false; }
            }));
        };
        propietario.Disposed += (_, _) => menu.Dispose();
    }
    internal static Form Crear(string actual, Repositorio repo)
    {
        var ventana = new Form {
            Text = "Lotes — Enter o clic derecho: elegir · Esc: salir", StartPosition = FormStartPosition.CenterParent,
            ClientSize = new Size(475, 350), MinimumSize = new Size(380, 260),
            BackColor = SystemColors.Control, Font = new Font("Segoe UI", 9F), MinimizeBox = false, MaximizeBox = false
        };
        var tabla = Estilo.Tabla(); tabla.Name = "TablaLotes";
        tabla.EnableHeadersVisualStyles = true;
        tabla.BackgroundColor = SystemColors.Window;
        tabla.BorderStyle = BorderStyle.FixedSingle;
        tabla.GridColor = SystemColors.ControlDark;
        tabla.ColumnHeadersHeight = 22;
        tabla.RowTemplate.Height = 20;
        tabla.DefaultCellStyle = new DataGridViewCellStyle {
            BackColor = SystemColors.Window, ForeColor = SystemColors.WindowText,
            SelectionBackColor = SystemColors.Highlight, SelectionForeColor = SystemColors.HighlightText,
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };
        tabla.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = SystemColors.Window };
        tabla.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        void Cargar() { tabla.DataSource = repo.LotesDisponibles.Select(lote => {
            int separador = lote.IndexOf(" - ", StringComparison.Ordinal);
            return new { Codigo = separador < 0 ? "" : lote[..separador], Nombre = separador < 0 ? lote : lote[(separador + 3)..], Lote = lote };
        }).ToList(); }
        Cargar();
        void Configurar() {
            if (!tabla.Columns.Contains("Lote")) return;
            tabla.Columns["Lote"].Visible = false;
            tabla.Columns["Codigo"].HeaderText = "Código";
            tabla.Columns["Codigo"].FillWeight = 20;
            tabla.Columns["Nombre"].FillWeight = 80;
            foreach (DataGridViewRow fila in tabla.Rows) fila.Height = 20;
            foreach (DataGridViewRow fila in tabla.Rows)
                if (Convert.ToString(fila.Cells["Lote"].Value) == actual) { tabla.CurrentCell = fila.Cells[0]; fila.Selected = true; break; }
        }
        tabla.DataBindingComplete += (_, _) => Configurar();
        void Escoger() {
            if (tabla.CurrentRow == null) return;
            ventana.Tag = Convert.ToString(tabla.CurrentRow.Cells["Lote"].Value);
            ventana.DialogResult = DialogResult.OK;
        }
        tabla.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Escoger(); };
        tabla.CellMouseClick += (_, e) => { if (e.RowIndex >= 0 && e.Button == MouseButtons.Right) { tabla.CurrentCell = tabla.Rows[e.RowIndex].Cells[0]; Escoger(); } };
        tabla.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.Handled = e.SuppressKeyPress = true; Escoger(); } };
        ventana.Padding = new Padding(3);
        ventana.Controls.Add(tabla);
        if (repo.EsAdministrador)
        {
            var pie = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 34 };
            var agregar = new Button { Text = "AGREGAR", AutoSize = true };
            string Seleccionado() => Convert.ToString(tabla.CurrentRow?.Cells["Lote"].Value)
                ?? throw new Exception("Seleccione un lote.");
            void Editar(bool modificando) { Estilo.Intentar(() => {
                string anterior = modificando ? Seleccionado() : "";
                using var d = new Form { Text = modificando ? "Modificar" : "Agregar", ClientSize = new Size(350, 145),
                    StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false, MinimizeBox = false };
                var codigo = new TextBox { Left = 95, Top = 12, Width = 235, MaxLength = 30 };
                var nombre = new TextBox { Left = 95, Top = 45, Width = 235, MaxLength = 165 };
                if (modificando) {
                    int separador = anterior.IndexOf(" - ", StringComparison.Ordinal);
                    codigo.Text = separador < 0 ? "" : anterior[..separador];
                    nombre.Text = separador < 0 ? anterior : anterior[(separador + 3)..];
                }
                var guardar = new Button { Text = "GUARDAR", Left = 95, Top = 90, Width = 110 };
                var cancelar = new Button { Text = "CANCELAR", Left = 215, Top = 90, Width = 115, DialogResult = DialogResult.Cancel };
                d.Controls.AddRange(new Control[] { new Label { Text = "Código:", AutoSize = true, Left = 10, Top = 15 },
                    new Label { Text = "Nombre:", AutoSize = true, Left = 10, Top = 48 }, codigo, nombre, guardar, cancelar });
                d.AcceptButton = guardar; d.CancelButton = cancelar;
                guardar.Click += (_, _) => Estilo.Intentar(() => {
                    actual = modificando ? repo.ModificarLote(anterior, codigo.Text, nombre.Text) : repo.AgregarLote(codigo.Text, nombre.Text);
                    d.DialogResult = DialogResult.OK;
                });
                if (d.ShowDialog(ventana) == DialogResult.OK) { Cargar(); Configurar(); }
            });
            }
            agregar.Click += (_, _) => Editar(false);
            var modificar = new Button { Text = "MODIFICAR", AutoSize = true };
            modificar.Click += (_, _) => Editar(true);
            var eliminar = new Button { Text = "ELIMINAR", AutoSize = true };
            eliminar.Click += (_, _) => Estilo.Intentar(() => {
                string lote = Seleccionado();
                if (MessageBox.Show(ventana, "¿Eliminar " + lote + "?", "Eliminar lote",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                repo.EliminarLote(lote); actual = ""; Cargar(); Configurar();
            });
            pie.Controls.AddRange(new Control[] { agregar, modificar, eliminar }); ventana.Controls.Add(pie);
        }
        ventana.KeyPreview = true;
        ventana.KeyDown += (_, e) => {
            if (e.KeyCode == Keys.Escape) { e.Handled = e.SuppressKeyPress = true; ventana.DialogResult = DialogResult.Cancel; ventana.Close(); }
            else if (e.KeyCode == Keys.Enter) { e.Handled = e.SuppressKeyPress = true; Escoger(); }
        };
        ventana.Shown += (_, _) => { Configurar(); tabla.Focus(); };
        return ventana;
    }
}
