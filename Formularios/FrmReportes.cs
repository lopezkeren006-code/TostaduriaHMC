using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
namespace Tostaduria
{
    public partial class FrmReportes : Form
    {
        public FrmReportes() { InitializeComponent(); }
        public FrmReportes(Repositorio repositorio) : this()
        {
            repo = repositorio;
            ConfigurarComportamiento();
            var generar = new Button { Name = "btnReporteHoja", Text = "GENERAR REPORTE", Width = 175, Height = 36, Margin = new Padding(6), BackColor = System.Drawing.Color.FromArgb(112, 57, 35), ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat };
            generar.Click += (_, _) => Estilo.Intentar(() => GenerarReporte(false));
            acciones.Controls.Add(generar);
            var descargar = Estilo.Boton("DESCARGAR PDF", (_, _) => Estilo.Intentar(() => GenerarReporte(true)));
            descargar.Name = "btnDescargarPdf";
            descargar.Size = generar.Size;
            acciones.Controls.Add(descargar);
            var refrescarPantalla = Refrescar;
            Refrescar = () => { repo.ActualizarDesdeServidor(); refrescarPantalla(); };
        }
        private Repositorio repo = null!;
        private void GenerarReporte(bool guardarPdf)
        {
            if (modulo.Text == "Entradas")
            {
                repo.ActualizarDesdeServidor();
                var reporte = new ReporteEntradas(repo.Datos.Entradas, desde.Value, hasta.Value);
                if (guardarPdf) reporte.GuardarPdf(this);
                else reporte.Mostrar(this);
                return;
            }
            if (modulo.Text == "Pagos")
            {
                repo.ActualizarDesdeServidor();
                var reporte = new ReportePagos(repo.Datos.Pagos, desde.Value, hasta.Value, repo.Autor);
                if (guardarPdf) reporte.GuardarPdf(this);
                else reporte.Mostrar(this);
                return;
            }
            if (modulo.Text == "Costos")
            {
                repo.ActualizarDesdeServidor();
                var reporte = new ReporteCostos(repo.Datos.Gastos, desde.Value, hasta.Value, repo.Autor);
                if (guardarPdf) reporte.GuardarPdf(this);
                else reporte.Mostrar(this);
                return;
            }
            var opciones = SeleccionarOpcionesReporte();
            if (opciones is not { } seleccion) return;
            var existente = CrearReporte(seleccion.Tipo, seleccion.TiempoEmpacado, seleccion.NumeroEmpaque, seleccion.Detalle);
            if (guardarPdf) existente.GuardarPdf(this);
            else existente.Mostrar(this);
        }
        private (string Tipo, int? TiempoEmpacado, int? NumeroEmpaque, int? Detalle)? SeleccionarOpcionesReporte()
        {
            using var ventana = new Form
            {
                Text = "Opciones del reporte", FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false,
                ShowInTaskbar = false, ClientSize = new System.Drawing.Size(320, 285)
            };
            var etiqueta = new Label { Text = "Seleccione el tipo de café:", AutoSize = true, Left = 16, Top = 14 };
            var tipo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Left = 16, Top = 36, Width = 268 };
            tipo.Items.AddRange(new object[] { "HG", "STOLOCK" });
            tipo.SelectedIndex = 0;
            var etiquetaTiempo = new Label { Text = "Tiempo de empacado (hh:mm, opcional)", AutoSize = true, Left = 16, Top = 68 };
            var tiempo = new TextBox { Left = 16, Top = 89, Width = 268, MaxLength = 6, PlaceholderText = "Ej. 01:25" };
            var etiquetaEmpaque = new Label { Text = "No. de empaque (opcional)", AutoSize = true, Left = 16, Top = 122 };
            var empaque = new TextBox { Left = 16, Top = 144, Width = 268, PlaceholderText = "Ej. 010 · vacío para todo el período" };
            var etiquetaDetalle = new Label { Text = "No. de detalle (opcional)", AutoSize = true, Left = 16, Top = 175 };
            var detalle = new TextBox { Left = 16, Top = 197, Width = 268, PlaceholderText = "Ej. 1 · vacío para todo el empaque" };
            var aceptar = new Button { Text = "ACEPTAR", Left = 106, Top = 240, Width = 90 };
            var cancelar = new Button { Text = "CANCELAR", DialogResult = DialogResult.Cancel, Left = 204, Top = 240, Width = 90 };
            int? tiempoEmpacado = null;
            int? numeroEmpaque = null;
            int? numeroDetalle = null;
            aceptar.Click += (_, _) => Estilo.Intentar(() =>
            {
                numeroEmpaque = null;
                if (!string.IsNullOrWhiteSpace(empaque.Text))
                {
                    if (!int.TryParse(empaque.Text, out int numero) || numero <= 0)
                        throw new Exception("Escriba un número de empaque válido.");
                    numeroEmpaque = numero;
                }
                numeroDetalle = null;
                if (!string.IsNullOrWhiteSpace(detalle.Text))
                {
                    if (!numeroEmpaque.HasValue)
                        throw new Exception("Indique el número de empaque para elegir un detalle.");
                    if (!int.TryParse(detalle.Text, out int linea) || linea <= 0)
                        throw new Exception("Escriba un número de detalle válido.");
                    numeroDetalle = linea;
                }
                tiempoEmpacado = TiempoEmpaque.DesdeTexto(tiempo.Text);
                ventana.DialogResult = DialogResult.OK;
            });
            ventana.Controls.AddRange(new Control[] { etiqueta, tipo, etiquetaTiempo, tiempo, etiquetaEmpaque, empaque, etiquetaDetalle, detalle, aceptar, cancelar });
            ventana.AcceptButton = aceptar;
            ventana.CancelButton = cancelar;
            return ventana.ShowDialog(this) == DialogResult.OK ? (tipo.Text, tiempoEmpacado, numeroEmpaque, numeroDetalle) : null;
        }
        private ReporteHoja CrearReporte(string tipoCafe, int? tiempoEmpacado, int? numeroEmpaque, int? numeroDetalle)
        {
            repo.ActualizarDesdeServidor();
            if (numeroEmpaque is int numero)
            {
                var empaque = repo.Datos.Empaques.SingleOrDefault(e => e.Numero == numero)
                    ?? throw new Exception($"No se encontró el empaque {Repositorio.Numero(numero)}.");
                if (numeroDetalle > empaque.Detalles.Count)
                    throw new Exception($"El empaque {Repositorio.Numero(numero)} no tiene el detalle {numeroDetalle}.");
                return new ReporteHoja(repo.Datos.Producciones, new[] { empaque }, empaque.Fecha, empaque.Fecha,
                    repo.Autor, tipoCafe, tiempoEmpacado, numeroEmpaque: numero, numeroDetalle: numeroDetalle);
            }
            var tiempoTostado = repo.TiempoTostadoReporte(desde.Value, hasta.Value);
            var cantidadEmpleados = repo.EmpleadosReporte(desde.Value, hasta.Value);
            return new ReporteHoja(repo.Datos.Producciones, repo.Datos.Empaques, desde.Value, hasta.Value, repo.Autor, tipoCafe,
                tiempoEmpacado, tiempoTostado, cantidadEmpleados);
        }
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Action Refrescar { get; private set; } = () => { };
        private Button Accion(string texto, Action evento)
        {
            Button boton = Descendientes(this).OfType<Button>().Single(b => b.Text == texto);
            boton.Click += (_, _) => Estilo.Intentar(evento);
            return boton;
        }
        private static IEnumerable<Control> Descendientes(Control padre)
        {
            foreach (Control c in padre.Controls)
            {
                yield return c;
                foreach (Control hijo in Descendientes(c)) yield return hijo;
            }
        }
        private void Datos(object datos)
        {
            Tabla.DataSource = null; Tabla.Columns.Clear(); Tabla.DataSource = datos;
            Tabla.ColumnHeadersHeight = 42;
            foreach (DataGridViewColumn c in Tabla.Columns)
            {
                c.HeaderText = c.Name.Replace("_", " ").Replace("Merma porcentaje", "Merma %").Replace("Numero", "No.");
                c.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                if (c.ValueType == typeof(decimal)) c.DefaultCellStyle.Format = Estilo.FormatoDecimal(c.Name);
                if (c.Name == "Numero") c.DefaultCellStyle.Format = "000";
                if (c.Name is "Trabajador" or "Presentacion" or "Descripcion") c.FillWeight = 160;
            }
        }
        private void Exportar() { Refrescar(); Exportacion.Guardar(Tabla); }
        private void ActualizarLotes(ComboBox c)
        {
            if (!c.Enabled) return;
            string texto = c.Text; c.Items.Clear();
            c.Items.AddRange(repo.Datos.Entradas.Select(x => x.Lote).Distinct().OrderBy(x => x).Cast<object>().ToArray());
            c.Text = texto;
        }
        private static string Lote(ComboBox c) => c.Text.Trim().ToUpperInvariant();
        private static void Bloquear(IEnumerable<Control> controles, bool bloqueado)
        {
            foreach (Control c in controles) c.Enabled = !bloqueado;
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (NavegacionTeclado.IntentarMover(this, keyData)) return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void ConfigurarComportamiento()
        {

        var p=this;var desde=this.desde;desde.Value=new DateTime(DateTime.Today.Year,DateTime.Today.Month,1);var hasta=this.hasta;var modulo=this.modulo;

        izquierda.RowCount = 4;
        izquierda.RowStyles.Clear();
        for (int i = 0; i < 4; i++) izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        var etiquetaTiempoTostado = new Label
        {
            Name = "labelTiempoTostadoReporte", Text = "Tiempo de tostado:", AutoSize = true,
            Anchor = AnchorStyles.Left, BackColor = label5.BackColor, ForeColor = label5.ForeColor,
            Font = label5.Font, Margin = label5.Margin
        };
        var entradaTiempoTostado = new TextBox
        {
            Name = "tiempoTostadoReporte", Width = 210, MaxLength = 6, PlaceholderText = "Automático o hh:mm",
            Anchor = AnchorStyles.Left, Font = hasta.Font, Margin = new Padding(3, 5, 3, 5)
        };
        var guardarTiempoTostado = new Button
        {
            Name = "btnGuardarTiempoTostado", Text = "GUARDAR", Width = 96, Height = 30,
            Margin = new Padding(3, 4, 3, 4), BackColor = System.Drawing.Color.FromArgb(112, 57, 35),
            ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false
        };
        guardarTiempoTostado.FlatAppearance.BorderSize = 0;
        var panelTiempoTostado = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = Padding.Empty,
            WrapContents = false, FlowDirection = FlowDirection.LeftToRight, BackColor = groupbox3.BackColor
        };
        panelTiempoTostado.Controls.AddRange(new Control[] { entradaTiempoTostado, guardarTiempoTostado });
        izquierda.Controls.Add(etiquetaTiempoTostado, 0, 2);
        izquierda.Controls.Add(panelTiempoTostado, 1, 2);
        var etiquetaEmpleados = new Label
        {
            Name = "labelEmpleadosReporte", Text = "Empleados:", AutoSize = true,
            Anchor = AnchorStyles.Left, BackColor = label5.BackColor, ForeColor = label5.ForeColor,
            Font = label5.Font, Margin = label5.Margin
        };
        var entradaEmpleados = new TextBox
        {
            Name = "empleadosReporte", Width = 210, MaxLength = 500, PlaceholderText = "Cantidad o nombres separados por coma",
            Anchor = AnchorStyles.Left, Font = hasta.Font, Margin = new Padding(3, 5, 3, 5)
        };
        var guardarEmpleados = new Button
        {
            Name = "btnGuardarEmpleadosReporte", Text = "GUARDAR", Width = 96, Height = 30,
            Margin = new Padding(3, 4, 3, 4), BackColor = System.Drawing.Color.FromArgb(112, 57, 35),
            ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false
        };
        guardarEmpleados.FlatAppearance.BorderSize = 0;
        var panelEmpleados = new FlowLayoutPanel
        {
            Name = "panelEmpleadosReporte", Dock = DockStyle.Fill, Margin = Padding.Empty,
            Padding = Padding.Empty, WrapContents = false, FlowDirection = FlowDirection.LeftToRight,
            BackColor = groupbox3.BackColor
        };
        panelEmpleados.Controls.Add(entradaEmpleados);
        panelEmpleados.Controls.Add(guardarEmpleados);
        izquierda.Controls.Add(etiquetaEmpleados, 0, 3);
        izquierda.Controls.Add(panelEmpleados, 1, 3);

        void CargarDatosPeriodo()
        {
            if (desde.Value.Date > hasta.Value.Date)
            {
                entradaEmpleados.Clear();
                entradaTiempoTostado.Clear();
                return;
            }
            repo.ActualizarDesdeServidor();
            var tiempoGuardado = repo.TiempoTostadoReporte(desde.Value, hasta.Value);
            entradaTiempoTostado.Text = tiempoGuardado is int minutos
                ? $"{minutos / 60:00}:{minutos % 60:00}" : "";
            entradaEmpleados.Text = repo.NombresEmpleadosReporte(desde.Value, hasta.Value)
                ?? repo.EmpleadosReporte(desde.Value, hasta.Value)?.ToString() ?? "";
        }
        guardarTiempoTostado.Click += (_, _) => Estilo.Intentar(() =>
        {
            int? minutos = TiempoEmpaque.DesdeTexto(entradaTiempoTostado.Text, "tostado");
            repo.GuardarTiempoTostadoReporte(desde.Value, hasta.Value, minutos);
            Estilo.Mostrar(minutos.HasValue
                ? "Tiempo de tostado guardado para este rango de fechas."
                : "Se usará el tiempo de tostado de las tandas para este rango de fechas.");
        });
        guardarEmpleados.Click += (_, _) => Estilo.Intentar(() =>
        {
            if (desde.Value.Date > hasta.Value.Date) throw new Exception("La fecha inicial no puede superar la final.");
            string texto = entradaEmpleados.Text.Trim();
            string? nombres = null;
            if (!int.TryParse(texto, out int cantidad))
            {
                var lista = texto.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                if (lista.Length == 0 || lista.Any(nombre => !nombre.Any(char.IsLetter)))
                    throw new Exception("Escriba una cantidad válida o los nombres separados por coma.");
                cantidad = lista.Length;
                nombres = string.Join(", ", lista);
            }
            repo.GuardarEmpleadosReporte(desde.Value, hasta.Value, cantidad, nombres);
            entradaEmpleados.Text = nombres ?? cantidad.ToString();
            Estilo.Mostrar("Empleados guardados para este rango de fechas.");
        });
        desde.ValueChanged += (_, _) => CargarDatosPeriodo();
        hasta.ValueChanged += (_, _) => CargarDatosPeriodo();
        CargarDatosPeriodo();

        p.Refrescar=()=>{if(desde.Value.Date>hasta.Value.Date)throw new Exception("La fecha inicial no puede superar la final.");bool En(DateTime f)=>f.Date>=desde.Value.Date&&f.Date<=hasta.Value.Date;object lista=modulo.Text switch
        {
            "Producción"=>repo.Datos.Producciones.Where(x=>En(x.Fecha)).Select(x=>new{x.Numero,Fecha=x.Fecha.ToShortDateString(),x.Tipo,x.Lote,Oro_lb=x.Oro,Tostado_lb=x.Tostado,x.Autor}).ToList(),
            "Empaque"=>repo.Datos.Empaques.Where(x=>En(x.Fecha)).Select(x=>new{x.Numero,Produccion=string.Join(", ", Repositorio.ConsumosDe(x).Select(c=>Repositorio.Numero(c.Produccion))),Fecha=x.Fecha.ToShortDateString(),x.Bolsas,Libras=x.Libras,x.Autor}).ToList(),
            "Pagos"=>repo.Datos.Pagos.Where(x=>En(x.Inicio)).Select(x=>new{x.Numero,x.Trabajador,Inicio=x.Inicio.ToShortDateString(),Fin=x.Fin.ToShortDateString(),x.Dias,Pago_diario=x.Tarifa,x.Total,Estado=x.Pagado?"Pagado":"Pendiente",Fecha_pago=x.FechaPago?.ToShortDateString()??""}).ToList(),
            "Costos"=>repo.Datos.Gastos.Where(x=>En(x.Fecha)).Select(x=>new{x.Numero,Fecha=x.Fecha.ToShortDateString(),x.Categoria,x.Descripcion,x.Monto,x.Autor}).ToList(),
            _=>ReporteEntradas.Seleccionar(repo.Datos.Entradas, desde.Value, hasta.Value)
        };p.Datos(lista);p.Resumen.Text="Registros: "+p.Tabla.Rows.Count+(modulo.Text == "Entradas" ? "" : " · Pagos se filtran por fecha de inicio del período.");};p.Accion("CONSULTAR",()=>p.Refrescar());p.Accion("EXPORTAR CSV",p.Exportar);
    
        }
    }
}
