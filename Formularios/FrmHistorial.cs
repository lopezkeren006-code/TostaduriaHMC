using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Tostaduria;

public sealed class FrmHistorial : Form
{
    private readonly Repositorio repo;
    private readonly DateTimePicker desde = Estilo.Fecha();
    private readonly DateTimePicker hasta = Estilo.Fecha();
    private readonly ComboBox seccion = Estilo.Lista(new[] { "Entradas", "Producción", "Empaque" });
    private readonly DataGridView tabla = Estilo.Tabla();
    private readonly Label resumen = new() { Dock = DockStyle.Fill, AutoSize = true, TextAlign = ContentAlignment.MiddleLeft };
    private bool verTodos;

    public FrmHistorial(Repositorio repositorio)
    {
        repo = repositorio;
        Text = "Historial";
        BackColor = Estilo.Fondo;
        Font = new Font("Segoe UI", 10F);
        Padding = new Padding(14);
        desde.Name = "desde";
        hasta.Name = "hasta";
        seccion.Name = "seccion";
        tabla.Name = "Tabla";
        desde.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        desde.Width = hasta.Width = 145;
        seccion.Width = 165;

        var filtros = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        void Campo(string texto, Control control)
        {
            var grupo = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = new Padding(0, 0, 18, 8) };
            grupo.Controls.Add(new Label { Text = texto, AutoSize = true });
            grupo.Controls.Add(control);
            filtros.Controls.Add(grupo);
        }
        Campo("Sección", seccion);
        Campo("Desde", desde);
        Campo("Hasta", hasta);

        var acciones = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        var buscar = Estilo.Boton("BUSCAR", (_, _) => Estilo.Intentar(() => { verTodos = false; Refrescar(); }));
        buscar.Name = "btnBuscar";
        acciones.Controls.Add(buscar);
        acciones.Controls.Add(Estilo.Boton("VER TODOS", (_, _) => Estilo.Intentar(() => { verTodos = true; Refrescar(); })));
        acciones.Controls.Add(Estilo.Boton("EXPORTAR CSV", (_, _) => Estilo.Intentar(() => { Refrescar(); Exportacion.Guardar(tabla); })));
        var detalle = Estilo.Boton("VER DETALLE", (_, _) => Estilo.Intentar(MostrarDetalleEmpaque));
        detalle.Visible = false;
        acciones.Controls.Add(detalle);
        var contenido = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        resumen.Visible = false;
        resumen.Padding = new Padding(0, 10, 0, 4);
        contenido.Controls.Add(filtros, 0, 0);
        contenido.Controls.Add(acciones, 0, 1);
        contenido.Controls.Add(tabla, 0, 2);
        contenido.Controls.Add(resumen, 0, 3);
        Controls.Add(contenido);
        seccion.SelectedIndexChanged += (_, _) =>
        {
            detalle.Visible = seccion.Text == "Empaque";
            Estilo.Intentar(Refrescar);
        };
        tabla.SelectionChanged += (_, _) => detalle.Enabled = tabla.CurrentRow != null;
        tabla.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && seccion.Text == "Empaque")
                Estilo.Intentar(MostrarDetalleEmpaque);
        };
        AcceptButton = buscar;
    }

    private void MostrarDetalleEmpaque()
    {
        if (!tabla.Columns.Contains("Presentaciones") || tabla.CurrentRow?.Cells["Numero"].Value is not int numero)
            throw new InvalidOperationException("Seleccione un empaque en el historial.");

        var empaque = repo.Datos.Empaques.Single(e => e.Numero == numero);
        var producciones = repo.Datos.Producciones.ToDictionary(p => p.Numero);
        var origenes = Repositorio.ConsumosDe(empaque).Select(consumo =>
        {
            producciones.TryGetValue(consumo.Produccion, out var origen);
            return new
            {
                Producción = consumo.Produccion > 0 ? Repositorio.Numero(consumo.Produccion) : "—",
                Fecha_de_tostado = origen?.Fecha.ToString("dd/MM/yyyy") ?? "—",
                Tipo_de_café = origen?.Tipo ?? "—",
                Lote = origen?.Lote ?? "—",
                Libras_utilizadas = consumo.Libras
            };
        }).ToList();

        using var ventana = new Form
        {
            Text = $"Detalle del empaque {Repositorio.Numero(numero)}",
            StartPosition = FormStartPosition.CenterParent, Size = new Size(920, 475),
            MinimumSize = new Size(660, 340), BackColor = Estilo.Fondo, Font = Font,
            Padding = new Padding(12), ShowInTaskbar = false
        };
        var pestañas = new TabControl { Dock = DockStyle.Fill };
        void AgregarPestaña(string nombre, object datos)
        {
            var pagina = new TabPage(nombre);
            var lista = Estilo.Tabla();
            pagina.Controls.Add(lista);
            pestañas.TabPages.Add(pagina);
            lista.BindingContext = new BindingContext();
            lista.DataSource = datos;
            foreach (DataGridViewColumn columna in lista.Columns)
            {
                columna.HeaderText = columna.Name.Replace('_', ' ');
                if (columna.ValueType == typeof(decimal)) columna.DefaultCellStyle.Format = "N3";
                if (columna.Name == "Presentación") columna.FillWeight = 280;
            }
        }
        AgregarPestaña("Producciones utilizadas", origenes);
        AgregarPestaña("Presentaciones empacadas", empaque.Detalles.Select(d => new
        {
            Presentación = d.Presentacion,
            Bolsas = d.Bolsas,
            Libras_por_presentación = d.LibrasPorBolsa,
            Libras_empacadas = d.Total
        }).ToList());
        ventana.Controls.Add(pestañas);
        ventana.Controls.Add(new Label
        {
            Dock = DockStyle.Top, Height = 38,
            Text = $"Empaque {Repositorio.Numero(numero)}  |  {empaque.Fecha:dd/MM/yyyy}  |  {empaque.Bolsas:N0} bolsas  |  {Estilo.Lb(empaque.Libras)}"
        });
        ventana.ShowDialog(this);
    }

    public void Refrescar()
    {
        repo.ActualizarDesdeServidor();
        if (!verTodos && desde.Value.Date > hasta.Value.Date)
            throw new InvalidOperationException("La fecha inicial no puede superar la fecha final.");
        bool En(DateTime fecha) => verTodos || (fecha.Date >= desde.Value.Date && fecha.Date <= hasta.Value.Date);
        object registros = seccion.Text switch
        {
            "Producción" => repo.Datos.Producciones.Where(x => En(x.Fecha))
                .OrderByDescending(x => x.Fecha).ThenByDescending(x => x.Numero)
                .Select(x => new { x.Numero, x.Fecha, x.Tipo, x.Lote, Oro_lb = x.Oro, Tostado_lb = x.Tostado,
                    Merma_lb = x.Oro - x.Tostado, Merma_porcentaje = x.Oro == 0 ? 0 : (x.Oro - x.Tostado) / x.Oro * 100, x.Autor }).ToList(),
            "Empaque" => repo.Datos.Empaques.Where(x => En(x.Fecha))
                .OrderByDescending(x => x.Fecha).ThenByDescending(x => x.Numero)
                .Select(x => new { x.Numero, x.Fecha,
                    Produccion = string.Join(", ", Repositorio.ConsumosDe(x).Select(c => Repositorio.Numero(c.Produccion))),
                    x.Bolsas, Libras = x.Libras,
                    Presentaciones = string.Join(", ", x.Detalles.Select(d => d.Presentacion)), x.Autor }).ToList(),
            _ => repo.Datos.Entradas.Where(x => En(x.Fecha))
                .OrderByDescending(x => x.Fecha).ThenByDescending(x => x.Numero)
                .Select(x => new { x.Numero, x.Fecha, x.Tipo, x.Lote, x.Salida,
                    Entrada = x.EntradaDestino, x.Proveedor, x.Libras, x.Autor }).ToList()
        };
        tabla.DataSource = null;
        tabla.Columns.Clear();
        tabla.DataSource = registros;
        tabla.ColumnHeadersHeight = 46;
        foreach (DataGridViewColumn columna in tabla.Columns)
        {
            columna.HeaderText = columna.Name.Replace("_", " ").Replace("porcentaje", "%").Replace("Numero", "No.");
            columna.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
            if (columna.ValueType == typeof(decimal)) columna.DefaultCellStyle.Format = Estilo.FormatoDecimal(columna.Name);
            if (columna.ValueType == typeof(DateTime)) columna.DefaultCellStyle.Format = "dd/MM/yyyy";
            if (columna.Name == "Numero") columna.DefaultCellStyle.Format = "000";
            if (columna.Name is "Lote" or "Presentaciones") columna.FillWeight = 180;
        }
        resumen.Text = $"{seccion.Text}: {tabla.Rows.Count} registros | " +
            (verTodos ? "Todas las fechas" : $"Del {desde.Value:dd/MM/yyyy} al {hasta.Value:dd/MM/yyyy}") +
            (tabla.Rows.Count == 0 ? " | No hay registros para esta consulta." : "");
    }
}
