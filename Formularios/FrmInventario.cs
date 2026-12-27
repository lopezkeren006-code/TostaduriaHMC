using System.Drawing;
using System.Drawing.Printing;
using System.Text;

namespace Tostaduria;

public partial class FrmInventario : Form
{
    public FrmInventario() { InitializeComponent(); }
    private Repositorio repo = null!;
    private readonly DataGridView entradas = Estilo.Tabla(), disponible = Estilo.Tabla(), bolsas = Estilo.Tabla();
    private readonly Label total = new() { AutoSize = true, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Estilo.Cafe, Padding = new Padding(10,4,10,4) };
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Action Refrescar { get; private set; } = () => { };

    public FrmInventario(Repositorio repositorio) : this()
    {
        repo = repositorio;
        Controls.Clear();
        BackColor = Estilo.Fondo;
        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14), ColumnCount = 1, RowCount = 4 };
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        for(int i=0;i<3;i++) raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 33.333f));
        var barra = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        barra.Controls.Add(Estilo.Boton("CONSULTAR", (_,_) => Estilo.Intentar(Refrescar)));
        barra.Controls.Add(Estilo.Boton("LIMPIAR FILTROS", (_,_) => Estilo.Intentar(Refrescar)));
        barra.Controls.Add(Estilo.Boton("EXPORTAR CSV", (_,_) => Estilo.Intentar(ExportarTodo)));
        barra.Controls.Add(Estilo.Boton("IMPRIMIR INVENTARIO", (_,_) => Estilo.Intentar(ImprimirTodo)));
        raiz.Controls.Add(barra,0,0);
        raiz.Controls.Add(Seccion("Entradas de café", entradas),0,1);
        raiz.Controls.Add(Seccion("Café disponible", disponible),0,2);
        raiz.Controls.Add(Seccion("Inventario de bolsas", bolsas, total),0,3);
        Controls.Add(raiz);
        Refrescar = () =>
        {
            repo.ActualizarDesdeServidor();
            var grupos = repo.Inventario().GroupBy(x => x.Tipo).OrderBy(g => g.Key).ToList();
            Cargar(entradas, new[]{"Tipo de café","Recibido (lb)"}, grupos.Select(g => new object[]{g.Key, g.Sum(x=>x.Recibido).ToString("N3")}));
            Cargar(disponible, new[]{"Tipo de café","Oro disponible (lb)","Tostado disponible (lb)"}, grupos.Select(g => new object[]{g.Key,g.Sum(x=>x.Oro).ToString("N3"),g.Sum(x=>x.Tostado).ToString("N3")}));
            var saldos = Repositorio.BolsasFacturables(repo.Datos);
            Cargar(bolsas, new[]{"Producto","Presentación","Empacadas","Entregadas","Disponibles"}, saldos.Select(x => new object[]{x.Producto,x.Presentacion,x.Empacadas,x.Entregadas,x.Disponibles}));
            total.Text = "Bolsas disponibles: " + saldos.Sum(x=>x.Disponibles);
            if(saldos.Count == 0) { bolsas.Rows.Add("No hay bolsas disponibles para entregar","","","",""); bolsas.Rows[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; }
        };
    }
    private static Control Seccion(string titulo, DataGridView tabla, Label? indicador = null)
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(10), Margin = new Padding(0,6,0,6) };
        panel.Paint += (_,e) => ControlPaint.DrawBorder(e.Graphics,panel.ClientRectangle,Color.Silver,ButtonBorderStyle.Solid);
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute,38));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        var cab = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        cab.Controls.Add(new Label { Text = titulo, AutoSize = true, Font = new Font("Segoe UI",15,FontStyle.Bold), ForeColor = Color.FromArgb(35,29,25), Padding = new Padding(0,3,12,0) });
        if(indicador != null) cab.Controls.Add(indicador);
        panel.Controls.Add(cab,0,0); panel.Controls.Add(tabla,0,1); return panel;
    }
    private static void Cargar(DataGridView tabla, string[] columnas, IEnumerable<object[]> filas)
    {
        tabla.Rows.Clear(); tabla.Columns.Clear();
        foreach(var nombre in columnas) tabla.Columns.Add(nombre,nombre);
        tabla.ColumnHeadersHeight = 36;
        foreach(var fila in filas) tabla.Rows.Add(fila);
    }
    private void ExportarTodo()
    {
        using var d = new SaveFileDialog { Filter = "Archivo CSV|*.csv", FileName = $"Inventario-{DateTime.Today:yyyyMMdd}.csv" };
        if(d.ShowDialog(this) != DialogResult.OK) return;
        var sb = new StringBuilder();
        foreach(var (nombre, tabla) in Secciones())
        {
            sb.AppendLine(nombre);
            sb.AppendLine(string.Join(";",tabla.Columns.Cast<DataGridViewColumn>().Select(c=>Escapar(c.HeaderText))));
            foreach(DataGridViewRow f in tabla.Rows) sb.AppendLine(string.Join(";",f.Cells.Cast<DataGridViewCell>().Select(c=>Escapar(Convert.ToString(c.Value) ?? ""))));
            sb.AppendLine();
        }
        File.WriteAllText(d.FileName,sb.ToString(),new UTF8Encoding(true));
    }
    private static string Escapar(string s) => "\"" + s.Replace("\"","\"\"") + "\"";
    private (string,DataGridView)[] Secciones() => new[]{("Entradas de café",entradas),("Café disponible",disponible),("Inventario de bolsas",bolsas)};
    private void ImprimirTodo()
    {
        Refrescar();
        var secciones = Secciones().Select(x => (x.Item1,
            x.Item2.Columns.Cast<DataGridViewColumn>().Select(c=>c.HeaderText).ToArray(),
            x.Item2.Rows.Cast<DataGridViewRow>().Select(r=>r.Cells.Cast<DataGridViewCell>().Select(c=>Convert.ToString(c.Value) ?? "").ToArray()).ToList())).ToList();
        new ReporteInventarioSecciones(secciones).Mostrar(this);
    }
}
