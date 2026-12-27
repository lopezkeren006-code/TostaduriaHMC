using System;
using System.Windows.Forms;

namespace Tostaduria
{
    internal static class ListadoGuardados
    {
        public static Action Agregar(Form formulario, DataGridView detalle, Func<object> cargar)
        {
            var tabla = Estilo.Tabla();
            tabla.Name = "TablaGuardados";
            tabla.Dock = DockStyle.Fill;
            tabla.ReadOnly = true;
            tabla.AllowUserToAddRows = false;
            tabla.AllowUserToDeleteRows = false;
            var panel = new TableLayoutPanel
            {
                Name = "PanelRegistros", Dock = DockStyle.Fill,
                ColumnCount = 1, RowCount = 4, Margin = Padding.Empty
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            formulario.Controls.Remove(detalle);
            panel.Controls.Add(new Label { Text = "Detalle del registro actual", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 0);
            panel.Controls.Add(detalle, 0, 1);
            panel.Controls.Add(new Label { Text = "Registros guardados", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 2);
            panel.Controls.Add(tabla, 0, 3);
            formulario.Controls.Add(panel);
            panel.BringToFront();
            return () =>
            {
                tabla.DataSource = cargar();
                tabla.ColumnHeadersHeight = 42;
                foreach (DataGridViewColumn columna in tabla.Columns)
                {
                    columna.HeaderText = columna.Name.Replace("_", " ");
                    if (columna.ValueType == typeof(decimal)) columna.DefaultCellStyle.Format = Estilo.FormatoDecimal(columna.Name);
                }
                tabla.ClearSelection();
                tabla.CurrentCell = null;
            };
        }
    }
}