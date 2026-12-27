using System.Text;
using System.Windows.Forms;
namespace Tostaduria;
public sealed record OpcionProduccion(int Numero, string Texto)
{
    public override string ToString() => Texto;
}
internal static class Exportacion
{
    internal static string GenerarCsv(DataGridView tabla)
    {
        var columnas = tabla.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
        var filas = tabla.Rows.Cast<DataGridViewRow>().Where(f => !f.IsNewRow && f.Visible).ToList();
        if (columnas.Count == 0 || filas.Count == 0) throw new InvalidOperationException("No hay registros para exportar. Consulte otro rango de fechas.");
        static string Celda(string s)
        {
            if (s.Length > 0 && "=+-@".Contains(s.TrimStart().FirstOrDefault())) s = "'" + s;
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }
        var csv = new StringBuilder();
        csv.AppendLine(string.Join(";", columnas.Select(c => Celda(c.HeaderText))));
        foreach (var fila in filas)
            csv.AppendLine(string.Join(";", columnas.Select(c => Celda(Convert.ToString(fila.Cells[c.Index].FormattedValue) ?? ""))));
        return csv.ToString();
    }
    internal static void Guardar(DataGridView tabla)
    {
        string csv = GenerarCsv(tabla);
        using var dialogo = new SaveFileDialog { Filter = "Archivo CSV|*.csv", FileName = "Reporte-" + DateTime.Today.ToString("yyyyMMdd") + ".csv" };
        if (dialogo.ShowDialog() != DialogResult.OK) return;
        File.WriteAllText(dialogo.FileName, csv, new UTF8Encoding(true));
        Estilo.Mostrar("Reporte exportado.");
    }
}
