using System;
using System.Drawing;
using System.Windows.Forms;
namespace Tostaduria;
internal static class TablaCaptura
{
    private sealed class EstadoTabla { public string? Seleccion; }
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<DataGridView, EstadoTabla> estados = new();
    private static string Clave(DataGridViewRow fila)
    {
        string Valor(string nombre) => fila.DataGridView!.Columns.Contains(nombre) ? Convert.ToString(fila.Cells[nombre].Value) ?? "" : "";
        return Valor("Documento") + "|" + Valor("Estado") + "|" + Valor("Tanda") + "|" + Valor("No");
    }
    internal static string? ClaveSeleccionada(DataGridView tabla)
        => tabla.SelectedRows.Count == 1 ? Clave(tabla.SelectedRows[0]) : null;
    internal static void Aplicar(DataGridView tabla, string? seleccion)
    {
        if (!estados.TryGetValue(tabla, out var estado))
        {
            estado = new EstadoTabla();
            estados.Add(tabla, estado);
            var estadoActual = estado;
            tabla.DataBindingComplete += (_, _) => Formatear(tabla, estadoActual.Seleccion);
        }
        estado.Seleccion = seleccion;
        Formatear(tabla, seleccion);
    }
    private static void Formatear(DataGridView tabla, string? seleccion)
    {
        tabla.ReadOnly = true;
        tabla.MultiSelect = false;
        tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        tabla.ScrollBars = ScrollBars.Both;
        tabla.ColumnHeadersHeight = 48;
        tabla.RowTemplate.Height = 30;
        tabla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(72, 99, 122);
        tabla.DefaultCellStyle.SelectionForeColor = Color.White;
        tabla.AlternatingRowsDefaultCellStyle.SelectionBackColor = tabla.DefaultCellStyle.SelectionBackColor;
        tabla.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
        foreach (DataGridViewColumn c in tabla.Columns)
        {
            c.MinimumWidth = c.Name switch {
                "Lote" => 170, "Presentacion" => 170, "Fecha" => 96,
                "Estado" => 108, "Documento" => 88, "Tiempo_min_seg" => 100,
                "Libra_por_bolsa" => 106, "Tanda" or "No" or "Bolsas" => 60, _ => 88
            };
            c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            c.FillWeight = c.Name is "Lote" or "Presentacion" ? 180 : 100;
            c.HeaderText = c.Name switch {
                "Documento" => "Documento", "Tanda" => "Tanda", "No" => "Detalle",
                "Oro_lb" => "Oro (lb)", "Tostado_lb" => "Tostado (lb)",
                "Inicio_C" => "Inicio (°C)", "Final_C" => "Final (°C)",
                "Tiempo_min_seg" => "Tiempo (mm:ss)", "Merma_lb" => "Merma (lb)",
                "Merma_porcentaje" => "Merma %", "Libra_por_bolsa" => "lb por bolsa",
                "Total_lb" => "Total (lb)", "Presentacion" => "Presentación", _ => c.HeaderText
            };
            c.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
            c.DefaultCellStyle.Alignment = c.Name is "Lote" or "Presentacion" ? DataGridViewContentAlignment.MiddleLeft : DataGridViewContentAlignment.MiddleCenter;
        }
        tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tabla.ClearSelection();
        tabla.CurrentCell = null;
        if (!tabla.Columns.Contains("Estado")) return;
        foreach (DataGridViewRow fila in tabla.Rows)
        {
            bool pendiente = Convert.ToString(fila.Cells["Estado"].Value) == "Sin guardar";
            fila.Height = 30;
            fila.DefaultCellStyle.BackColor = pendiente ? Color.FromArgb(255, 243, 205) : (fila.Index % 2 == 0 ? Color.White : Color.FromArgb(246, 242, 237));
            fila.DefaultCellStyle.SelectionBackColor = tabla.DefaultCellStyle.SelectionBackColor;
            fila.DefaultCellStyle.SelectionForeColor = Color.White;
            fila.Cells["Estado"].Style.ForeColor = pendiente ? Color.FromArgb(115, 75, 0) : Color.FromArgb(55, 85, 55);
            fila.Cells["Estado"].ToolTipText = pendiente ? "Pendiente de guardar. QUITAR actúa sobre esta fila al seleccionarla." : "Registro guardado. QUITAR no lo modifica.";
            if (seleccion != null && Clave(fila) == seleccion)
            {
                tabla.CurrentCell = fila.Cells[0];
                fila.Selected = true;
            }
        }
    }
}
