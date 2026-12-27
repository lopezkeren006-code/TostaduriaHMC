using System;
using System.Windows.Forms;

namespace Tostaduria;

internal static class FilaPendiente
{
    internal static int Indice(DataGridView tabla, string columnaOrden, int cantidad, bool guardado)
    {
        if (tabla.SelectedRows.Count != 1)
            throw new Exception("Seleccione la fila sin guardar que desea quitar.");
        var fila = tabla.SelectedRows[0];
        if (guardado || Convert.ToString(fila.Cells["Estado"].Value) != "Sin guardar")
            throw new Exception("QUITAR solo permite quitar filas sin guardar. Para un registro guardado, use ELIMINAR con una cuenta de administrador.");
        if (!int.TryParse(Convert.ToString(fila.Cells[columnaOrden].Value), out int orden)
            || orden < 1 || orden > cantidad)
            throw new Exception("La fila seleccionada ya no está disponible. Vuelva a seleccionarla.");
        return orden - 1;
    }
}