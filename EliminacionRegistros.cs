using System.Drawing;
using System.Windows.Forms;

namespace Tostaduria;

internal static class EliminacionRegistros
{
    public static void Enlazar(Form propietario, Repositorio repo, Button boton, DataGridView tabla,
        string columna, string entidad, Action<string> eliminar, Action refrescar)
    {
        tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tabla.MultiSelect = false;
        void Habilitar() => boton.Enabled = repo.EsAdministrador && tabla.SelectedRows.Count == 1;
        tabla.SelectionChanged += (_, _) => Habilitar();
        tabla.DataBindingComplete += (_, _) =>
        {
            tabla.ClearSelection(); tabla.CurrentCell = null; Habilitar();
        };
        boton.Enabled = false;
        boton.Click += (_, _) => Estilo.Intentar(() =>
        {
            if (tabla.SelectedRows.Count != 1) throw new Exception("Seleccione un registro en la tabla.");
            string id = Convert.ToString(tabla.SelectedRows[0].Cells[columna].Value) ?? "";
            string etiqueta = int.TryParse(id, out int numero) ? Repositorio.Numero(numero) : id;
            if (MessageBox.Show(propietario, $"¿Eliminar {entidad} {etiqueta}? Esta acción actualizará los registros y los saldos correspondientes.",
                "Eliminar registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            eliminar(id); refrescar();
            Estilo.Mostrar("Registro eliminado.");
        });
    }

    public static void Mostrar(Form propietario, Repositorio repo, string titulo, string entidad,
        Func<object> listar, Action<string> eliminar)
    {
        using var ventana = new Form
        {
            Text = titulo, StartPosition = FormStartPosition.CenterParent, Size = new Size(900, 480),
            MinimumSize = new Size(760, 360), BackColor = Estilo.Fondo, Font = new Font("Segoe UI", 10F),
            ShowInTaskbar = false, MinimizeBox = false
        };
        var tabla = Estilo.Tabla(); tabla.Name = "RegistrosGuardados";
        var instrucciones = new Label { Text = "Seleccione el registro guardado y pulse ELIMINAR.", Dock = DockStyle.Top, Height = 36, Padding = new Padding(8) };
        var acciones = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50 };
        var borrar = Estilo.Boton("ELIMINAR", (_, _) => { }); borrar.Name = "eliminar";
        var cerrar = Estilo.Boton("CERRAR", (_, _) => ventana.Close());
        acciones.Controls.Add(borrar); acciones.Controls.Add(cerrar);
        ventana.Controls.Add(tabla); ventana.Controls.Add(instrucciones); ventana.Controls.Add(acciones);
        void Refrescar()
        {
            tabla.DataSource = null; tabla.Columns.Clear(); tabla.DataSource = listar();
            foreach (DataGridViewColumn c in tabla.Columns)
            {
                c.HeaderText = c.Name.Replace("_", " ");
                if (c.ValueType == typeof(decimal)) c.DefaultCellStyle.Format = Estilo.FormatoDecimal(c.Name);
                if (c.Name == "Numero") c.DefaultCellStyle.Format = "D3";
            }
            tabla.ClearSelection(); tabla.CurrentCell = null; borrar.Enabled = false;
        }
        Enlazar(ventana, repo, borrar, tabla, "Numero", entidad, eliminar, Refrescar);
        Refrescar(); ventana.ShowDialog(propietario);
    }
}
