using System.Drawing;
namespace Tostaduria;
internal static class SelectorProveedores
{
    internal static void Enlazar(Form propietario, TextBox campo, Repositorio repo, bool destinosEntrada = false)
    {
        string catalogo = destinosEntrada ? "Entradas" : "Proveedores";
        string entidad = destinosEntrada ? "entrada" : "proveedor";
        var menu = new ContextMenuStrip();
        menu.Items.Add(catalogo);
        bool abierto = false;
        campo.ContextMenuStrip = menu;
        menu.Opening += (_, e) => {
            e.Cancel = true;
            if (!campo.Enabled || abierto) return;
            abierto = true;
            propietario.BeginInvoke(new Action(() => {
                try {
                    repo.ActualizarDesdeServidor();
                    using var d = new Form { Text = $"{catalogo} — Enter o clic derecho: elegir · Esc: salir", ClientSize = new Size(475, 350),
                        MinimumSize = new Size(380, 260), Padding = new Padding(3), BackColor = SystemColors.Control,
                        Font = new Font("Segoe UI", 9F), StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false };
                    var lista = Estilo.Tabla();
                    lista.Name = destinosEntrada ? "TablaDestinosEntrada" : "TablaProveedores";
                    lista.EnableHeadersVisualStyles = true;
                    lista.BackgroundColor = SystemColors.Window;
                    lista.GridColor = SystemColors.ControlDark;
                    lista.ColumnHeadersHeight = 22;
                    lista.RowTemplate.Height = 20;
                    lista.Paint += DibujarLineasVacias;
                    lista.SizeChanged += (_, _) => lista.Invalidate();
                    lista.DefaultCellStyle = new DataGridViewCellStyle {
                        BackColor = SystemColors.Window, ForeColor = SystemColors.WindowText,
                        SelectionBackColor = SystemColors.Highlight, SelectionForeColor = SystemColors.HighlightText,
                        Alignment = DataGridViewContentAlignment.MiddleLeft
                    };
                    lista.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = SystemColors.Window };
                    lista.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle {
                        Alignment = DataGridViewContentAlignment.MiddleLeft,
                        BackColor = SystemColors.Control, ForeColor = SystemColors.ControlText
                    };
                    string seleccion = campo.Text;
                    string? Seleccionado() => lista.CurrentRow?.Cells["Nombre"].Value as string;
                    lista.DataBindingComplete += (_, _) => {
                        foreach (DataGridViewRow fila in lista.Rows) {
                            fila.Height = 20;
                            if (string.Equals(fila.Cells["Nombre"].Value as string, seleccion, StringComparison.OrdinalIgnoreCase))
                                lista.CurrentCell = fila.Cells["Nombre"];
                        }
                    };
                    void Cargar(string actual) {
                        seleccion = actual;
                        var nombres = destinosEntrada ? repo.DestinosEntradaDisponibles : repo.ProveedoresDisponibles;
                        lista.DataSource = nombres.Select(x => new { Nombre = x }).ToList();
                    }
                    Cargar(campo.Text);
                    void Elegir() { if (Seleccionado() is string nombre) { campo.Text = nombre; d.DialogResult = DialogResult.OK; } }
                    lista.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Elegir(); };
                    lista.CellMouseClick += (_, e) => {
                        if (e.Button == MouseButtons.Right && e.RowIndex >= 0) {
                            lista.CurrentCell = lista.Rows[e.RowIndex].Cells["Nombre"];
                            Elegir();
                        }
                    };
                    lista.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Elegir(); } };
                    d.KeyPreview = true;
                    d.KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) { e.SuppressKeyPress = true; d.Close(); } };
                    d.Controls.Add(lista);
                    if (repo.EsAdministrador) {
                        var pie = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 34 };
                        void Editar(bool modificar) { Estilo.Intentar(() => {
                            string? anterior = modificar ? Seleccionado() : null;
                            if (modificar && anterior == null) throw new Exception("Seleccione un registro.");
                            using var editor = new Form { Text = $"{(modificar ? "Modificar" : "Agregar")} {entidad}", ClientSize = new Size(370, 115),
                                FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, MaximizeBox = false, MinimizeBox = false };
                            var nombre = new TextBox { Left = 80, Top = 15, Width = 275, MaxLength = destinosEntrada ? 30 : 200, Text = anterior ?? "" };
                            var guardar = new Button { Text = "GUARDAR", Left = 80, Top = 65, Width = 120 };
                            var cancelar = new Button { Text = "CANCELAR", Left = 210, Top = 65, Width = 145, DialogResult = DialogResult.Cancel };
                            editor.Controls.AddRange(new Control[] { new Label { Text = "Nombre:", AutoSize = true, Left = 10, Top = 18 }, nombre, guardar, cancelar });
                            editor.AcceptButton = guardar; editor.CancelButton = cancelar;
                            guardar.Click += (_, _) => Estilo.Intentar(() => {
                                string nuevo = destinosEntrada ? repo.GuardarDestinoEntrada(anterior, nombre.Text) : repo.GuardarProveedor(anterior, nombre.Text);
                                if (destinosEntrada && anterior == campo.Text) campo.Text = nuevo;
                                Cargar(nuevo);
                                editor.DialogResult = DialogResult.OK;
                            });
                            editor.ShowDialog(d);
                        }); }
                        var agregar = new Button { Text = "AGREGAR", AutoSize = true };
                        var modificar = new Button { Text = "MODIFICAR", AutoSize = true };
                        agregar.Click += (_, _) => Editar(false); modificar.Click += (_, _) => Editar(true);
                        pie.Controls.AddRange(new Control[] { agregar, modificar }); d.Controls.Add(pie);
                        if (destinosEntrada)
                        {
                            var eliminar = new Button { Text = "ELIMINAR", AutoSize = true };
                            eliminar.Click += (_, _) => Estilo.Intentar(() => {
                                string actual = Seleccionado() ?? throw new Exception("Seleccione una entrada.");
                                if (MessageBox.Show(d, $"¿Eliminar {actual} de la lista de entradas?", "Eliminar entrada",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                                repo.EliminarDestinoEntrada(actual);
                                if (campo.Text == actual) campo.Clear();
                                Cargar(campo.Text);
                            });
                            pie.Controls.Add(eliminar);
                        }
                    }
                    d.ShowDialog(propietario);
                } catch (Exception ex) { Estilo.Intentar(() => throw new Exception(ex.Message, ex)); }
                finally { abierto = false; }
            }));
        };
        propietario.Disposed += (_, _) => menu.Dispose();
    }

    private static void DibujarLineasVacias(object? sender, PaintEventArgs e)
    {
        var tabla = (DataGridView)sender!;
        const int borde = 1;
        int inicio = borde + tabla.ColumnHeadersHeight;
        int ultima = tabla.Rows.GetLastRow(DataGridViewElementStates.Visible);
        if (ultima >= 0)
        {
            var fila = tabla.GetRowDisplayRectangle(ultima, cutOverflow: false);
            if (fila.IsEmpty) return;
            inicio = fila.Bottom;
        }

        int derecha = tabla.ClientSize.Width - borde - 1;
        int abajo = tabla.ClientSize.Height - borde;
        using var linea = new Pen(tabla.GridColor);
        for (int y = inicio + tabla.RowTemplate.Height - 1; y < abajo; y += tabla.RowTemplate.Height)
            e.Graphics.DrawLine(linea, borde, y, derecha, y);
    }
}

