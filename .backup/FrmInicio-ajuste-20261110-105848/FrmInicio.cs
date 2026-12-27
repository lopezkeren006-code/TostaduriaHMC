using System.IO.Compression;
using System.Text;
using System.Xml;
using System.Windows.Forms;

namespace Tostaduria
{
    public partial class FrmInicio : Form
    {
        private Repositorio repo = null!;
        private readonly TextBox buscar = new();
        private readonly ComboBox filtrarTipo = new();
        private readonly ComboBox ordenar = new();
        private readonly Label resumenHoyTostado = new();
        private readonly Label resumenHoyEmpacado = new();
        private readonly Label resumenHoyBolsas = new();
        private readonly Label totalOro = new();
        private readonly Label totalTostado = new();
        private readonly Label totalEmpacado = new();
        private readonly Label totalBolsas = new();
        private List<FilaInicio> filas = new();

        private sealed record FilaInicio(string Lote, string Tipo, decimal Oro_lb, decimal Tostado_lb, decimal Empacado_lb, int Bolsas);

        public FrmInicio() { InitializeComponent(); ConstruirInterfaz(); }

        public FrmInicio(Repositorio repositorio) : this()
        {
            repo = repositorio;
            ConfigurarComportamiento();
            var refrescarPantalla = Refrescar;
            Refrescar = () => { repo.ActualizarDesdeServidor(); refrescarPantalla(); };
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

        private void ConstruirInterfaz()
        {
            SuspendLayout();
            Controls.Clear();
            var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Estilo.Fondo, ColumnCount = 1, RowCount = 4, Padding = new Padding(2) };
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 144));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));

            var superiores = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Estilo.Fondo, Padding = new Padding(0, 0, 0, 8) };
            superiores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            superiores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            superiores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            PrepararTarjeta(groupbox2); PrepararTarjeta(groupbox5);
            groupbox2.Margin = new Padding(0, 0, 6, 0); groupbox5.Margin = new Padding(6, 0, 6, 0);
            superiores.Controls.Add(groupbox2, 0, 0); superiores.Controls.Add(groupbox5, 1, 0);
            var dia = new GroupBox { Text = "Resumen del día", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Estilo.Oscuro, BackColor = Color.White, Margin = new Padding(6, 0, 0, 0), Padding = new Padding(10, 8, 10, 6) };
            var diaLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Padding = new Padding(2, 5, 2, 0) };
            diaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66)); diaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            diaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3f)); diaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3f)); diaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.4f));
            AgregarLineaDia(diaLayout, "Tostado:", resumenHoyTostado, 0); AgregarLineaDia(diaLayout, "Empacado:", resumenHoyEmpacado, 1); AgregarLineaDia(diaLayout, "Bolsas:", resumenHoyBolsas, 2);
            dia.Controls.Add(diaLayout); superiores.Controls.Add(dia, 2, 0);

            acciones.Dock = DockStyle.Fill; acciones.Margin = new Padding(0); acciones.Padding = new Padding(0); acciones.BackColor = Estilo.Fondo; acciones.WrapContents = false;
            button1.Margin = new Padding(0, 7, 8, 4); button1.Size = new Size(112, 36); button1.Text = "↻  ACTUALIZAR"; button1.AutoSize = false; button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buscar.Name = "buscarLote"; buscar.PlaceholderText = "⌕  Buscar lote, tipo o café..."; buscar.Width = 225; buscar.Margin = new Padding(8, 7, 8, 4); buscar.Font = new Font("Segoe UI", 9F);
            filtrarTipo.Name = "filtrarTipo"; filtrarTipo.DropDownStyle = ComboBoxStyle.DropDownList; filtrarTipo.Items.AddRange(new object[] { "Todos", "HG", "Stock" }); filtrarTipo.SelectedIndex = 0; filtrarTipo.Width = 90; filtrarTipo.Margin = new Padding(4, 8, 6, 4);
            ordenar.Name = "ordenarPor"; ordenar.DropDownStyle = ComboBoxStyle.DropDownList; ordenar.Items.AddRange(new object[] { "Lote", "Cantidad de café oro", "Tostado", "Empacado" }); ordenar.SelectedIndex = 0; ordenar.Width = 150; ordenar.Margin = new Padding(4, 8, 8, 4);
            var lblTipo = Etiqueta("Tipo:"); lblTipo.Margin = new Padding(4, 13, 0, 0); var lblOrdenar = Etiqueta("Ordenar:"); lblOrdenar.Margin = new Padding(4, 13, 0, 0);
            var excel = Estilo.Boton("▣  Exportar a Excel", (_, _) => Estilo.Intentar(ExportarExcel)); excel.Width = 140; excel.Margin = new Padding(4, 7, 5, 4); excel.Font = new Font("Segoe UI", 9F);
            var pdf = Estilo.Boton("▣  Exportar a PDF", (_, _) => Estilo.Intentar(ExportarPdf)); pdf.Width = 130; pdf.Margin = new Padding(4, 7, 0, 4); pdf.Font = new Font("Segoe UI", 9F);
            acciones.Controls.AddRange(new Control[] { button1, buscar, lblTipo, filtrarTipo, lblOrdenar, ordenar, excel, pdf });

            Tabla.Dock = DockStyle.Fill; Tabla.Margin = new Padding(0); Tabla.AutoGenerateColumns = false;
            Tabla.Columns.Clear();
            ConfigurarColumna(columna8, "Lote", "Lote", 21); ConfigurarColumna(columna9, "Tipo", "Tipo", 17);
            ConfigurarColumna(columna10, "Oro lb", "Oro_lb", 17); ConfigurarColumna(columna11, "Tostado lb", "Tostado_lb", 17);
            ConfigurarColumna(columna12, "Empacado lb", "Empacado_lb", 17); ConfigurarColumna(columna13, "Bolsas", "Bolsas", 11);
            Tabla.Columns.AddRange(new DataGridViewColumn[] { columna8, columna9, columna10, columna11, columna12, columna13 });
            Tabla.ColumnHeadersHeight = 40; Tabla.RowTemplate.Height = 30;

            Resumen.Visible = false;
            var pie = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = Estilo.Fondo, Padding = new Padding(0, 8, 0, 0) };
            for (int i = 0; i < 4; i++) pie.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            AgregarTarjetaTotal(pie, "Total Café Oro", totalOro, Color.FromArgb(250, 239, 221), 0);
            AgregarTarjetaTotal(pie, "Total Tostado", totalTostado, Color.FromArgb(255, 234, 203), 1);
            AgregarTarjetaTotal(pie, "Total Empacado", totalEmpacado, Color.FromArgb(232, 244, 226), 2);
            AgregarTarjetaTotal(pie, "Total Bolsas", totalBolsas, Color.FromArgb(224, 240, 251), 3);

            raiz.Controls.Add(superiores, 0, 0); raiz.Controls.Add(acciones, 0, 1); raiz.Controls.Add(Tabla, 0, 2); raiz.Controls.Add(pie, 0, 3);
            Controls.Add(raiz);
            buscar.TextChanged += (_, _) => AplicarVista(); filtrarTipo.SelectedIndexChanged += (_, _) => AplicarVista(); ordenar.SelectedIndexChanged += (_, _) => AplicarVista();
            ResumeLayout(true);
        }

        private static Label Etiqueta(string texto) => new() { Text = texto, AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(45, 40, 36), TextAlign = ContentAlignment.MiddleLeft };
        private static void PrepararTarjeta(GroupBox caja) { caja.Dock = DockStyle.Fill; caja.Font = new Font("Segoe UI", 10F, FontStyle.Bold); caja.ForeColor = Estilo.Oscuro; caja.BackColor = Color.White; caja.Padding = new Padding(10, 8, 10, 6); }
        private static void AgregarLineaDia(TableLayoutPanel tabla, string nombre, Label valor, int fila)
        {
            var etiqueta = Etiqueta(nombre); etiqueta.Anchor = AnchorStyles.Left; valor.Text = "0"; valor.AutoSize = true; valor.Anchor = AnchorStyles.Right; valor.Font = new Font("Segoe UI", 10F, FontStyle.Bold); valor.ForeColor = Estilo.Oscuro;
            tabla.Controls.Add(etiqueta, 0, fila); tabla.Controls.Add(valor, 1, fila);
        }
        private static void ConfigurarColumna(DataGridViewTextBoxColumn columna, string titulo, string propiedad, float ancho)
        {
            columna.Name = propiedad; columna.HeaderText = titulo; columna.DataPropertyName = propiedad; columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; columna.FillWeight = ancho; columna.SortMode = DataGridViewColumnSortMode.NotSortable;
            columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            if (propiedad.EndsWith("_lb")) columna.DefaultCellStyle.Format = "N3";
        }
        private static void AgregarTarjetaTotal(TableLayoutPanel padre, string titulo, Label valor, Color color, int columna)
        {
            var tarjeta = new Panel { Dock = DockStyle.Fill, BackColor = color, Margin = new Padding(columna == 0 ? 0 : 5, 0, columna == 3 ? 0 : 5, 0), Padding = new Padding(8) };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = color };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 48)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
            var encabezado = Etiqueta(titulo); encabezado.Dock = DockStyle.Fill; encabezado.TextAlign = ContentAlignment.MiddleCenter;
            valor.Text = "0"; valor.Dock = DockStyle.Fill; valor.TextAlign = ContentAlignment.MiddleCenter; valor.Font = new Font("Segoe UI", 15F, FontStyle.Bold); valor.ForeColor = Estilo.Oscuro;
            layout.Controls.Add(encabezado, 0, 0); layout.Controls.Add(valor, 0, 1); tarjeta.Controls.Add(layout); padre.Controls.Add(tarjeta, columna, 0);
        }

        private void ConfigurarComportamiento()
        {
            Refrescar = RefrescarPantalla;
            Refrescar();
            Accion("↻  ACTUALIZAR", () => Refrescar());
        }

        private void RefrescarPantalla()
        {
            var saldos = repo.Inventario();
            hg.Text = Estilo.Lb(saldos.Where(x => x.Tipo == "HG").Sum(x => x.Oro));
            stock.Text = Estilo.Lb(saldos.Where(x => x.Tipo == "Stock").Sum(x => x.Oro));
            tostado.Text = Estilo.Lb(saldos.Sum(x => x.Tostado));
            bolsas.Text = saldos.Sum(x => x.Bolsas).ToString("N0");
            filas = saldos.Select(x => new FilaInicio(x.Lote, x.Tipo, x.Oro, x.Tostado, x.Empacado, x.Bolsas)).ToList();
            var hoy = DateTime.Today;
            resumenHoyTostado.Text = Estilo.Lb(repo.Datos.Producciones.Where(x => x.Fecha.Date == hoy).Sum(x => x.Tostado));
            var empaquesHoy = repo.Datos.Empaques.Where(x => x.Fecha.Date == hoy).ToList();
            resumenHoyEmpacado.Text = Estilo.Lb(empaquesHoy.Sum(x => x.Libras));
            resumenHoyBolsas.Text = empaquesHoy.Sum(x => x.Bolsas).ToString("N0");
            totalOro.Text = Estilo.Lb(saldos.Sum(x => x.Oro));
            // Saldo.Tostado ya representa tostado disponible sin empacar; no sumar Empacado otra vez.
            totalTostado.Text = Estilo.Lb(saldos.Sum(x => x.Tostado));
            totalEmpacado.Text = Estilo.Lb(saldos.Sum(x => x.Empacado));
            totalBolsas.Text = saldos.Sum(x => x.Bolsas).ToString("N0");
            AplicarVista();
        }

        private void AplicarVista()
        {
            if (Tabla is null) return;
            IEnumerable<FilaInicio> vista = filas;
            if (filtrarTipo.SelectedItem is string tipo && tipo != "Todos") vista = vista.Where(x => x.Tipo == tipo);
            string consulta = buscar.Text.Trim();
            if (consulta.Length > 0) vista = vista.Where(x => x.Lote.Contains(consulta, StringComparison.CurrentCultureIgnoreCase) || x.Tipo.Contains(consulta, StringComparison.CurrentCultureIgnoreCase));
            vista = ordenar.SelectedIndex switch
            {
                1 => vista.OrderByDescending(x => x.Oro_lb).ThenBy(x => x.Lote),
                2 => vista.OrderByDescending(x => x.Tostado_lb).ThenBy(x => x.Lote),
                3 => vista.OrderByDescending(x => x.Empacado_lb).ThenBy(x => x.Lote),
                _ => vista.OrderBy(x => x.Lote).ThenBy(x => x.Tipo)
            };
            Tabla.DataSource = vista.ToList();
        }

        private List<FilaInicio> FilasVisibles() => Tabla.Rows.Cast<DataGridViewRow>().Where(x => !x.IsNewRow && x.Visible).Select(x => (FilaInicio)x.DataBoundItem).ToList();

        private void ExportarExcel()
        {
            var datos = FilasVisibles(); if (datos.Count == 0) throw new InvalidOperationException("No hay filas para exportar.");
            using var dialogo = new SaveFileDialog { Filter = "Libro de Excel (*.xlsx)|*.xlsx", FileName = "Inicio-" + DateTime.Today.ToString("yyyyMMdd") + ".xlsx" };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;
            using var archivo = ZipFile.Open(dialogo.FileName, ZipArchiveMode.Create);
            EscribirZip(archivo, "[Content_Types].xml", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/><Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/><Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/></Types>");
            EscribirZip(archivo, "_rels/.rels", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
            EscribirZip(archivo, "xl/workbook.xml", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"Inicio\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
            EscribirZip(archivo, "xl/_rels/workbook.xml.rels", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/><Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/></Relationships>");
            EscribirZip(archivo, "xl/styles.xml", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><numFmts count=\"1\"><numFmt numFmtId=\"164\" formatCode=\"#,##0.000\"/></numFmts><fonts count=\"1\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font></fonts><fills count=\"1\"><fill><patternFill patternType=\"none\"/></fill></fills><borders count=\"1\"><border/></borders><cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs><cellXfs count=\"2\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/><xf numFmtId=\"164\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/></cellXfs></styleSheet>");
            string[] titulos = { "Lote", "Tipo", "Oro lb", "Tostado lb", "Empacado lb", "Bolsas" };
            var sb = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\"?><worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetData>");
            sb.Append("<row r=\"1\">"); for (int c = 0; c < titulos.Length; c++) CeldaExcel(sb, c, 1, titulos[c]); sb.Append("</row>");
            for (int r = 0; r < datos.Count; r++) { int n = r + 2; var x = datos[r]; sb.Append($"<row r=\"{n}\">"); CeldaExcel(sb, 0, n, x.Lote); CeldaExcel(sb, 1, n, x.Tipo); CeldaExcel(sb, 2, n, x.Oro_lb); CeldaExcel(sb, 3, n, x.Tostado_lb); CeldaExcel(sb, 4, n, x.Empacado_lb); CeldaExcel(sb, 5, n, x.Bolsas); sb.Append("</row>"); }
            sb.Append("</sheetData></worksheet>"); EscribirZip(archivo, "xl/worksheets/sheet1.xml", sb.ToString());
        }

        private static void EscribirZip(ZipArchive zip, string ruta, string contenido)
        { var entry = zip.CreateEntry(ruta); using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false)); writer.Write(contenido); }
        private static string ColumnaExcel(int index) { string s = ""; for (index++; index > 0; index = (index - 1) / 26) s = (char)('A' + (index - 1) % 26) + s; return s; }
        private static void CeldaExcel(StringBuilder sb, int col, int row, string valor) => sb.Append($"<c r=\"{ColumnaExcel(col)}{row}\" t=\"inlineStr\"><is><t>{SecurityElementEscape(valor)}</t></is></c>");
        private static void CeldaExcel(StringBuilder sb, int col, int row, decimal valor) => sb.Append($"<c r=\"{ColumnaExcel(col)}{row}\" s=\"1\"><v>{valor.ToString(System.Globalization.CultureInfo.InvariantCulture)}</v></c>");
        private static void CeldaExcel(StringBuilder sb, int col, int row, int valor) => sb.Append($"<c r=\"{ColumnaExcel(col)}{row}\"><v>{valor}</v></c>");
        private static string SecurityElementEscape(string s) => System.Security.SecurityElement.Escape(s) ?? "";

        private void ExportarPdf()
        {
            var datos = FilasVisibles(); if (datos.Count == 0) throw new InvalidOperationException("No hay filas para exportar.");
            using var dialogo = new SaveFileDialog { Filter = "Documento PDF (*.pdf)|*.pdf", FileName = "Inicio-" + DateTime.Today.ToString("yyyyMMdd") + ".pdf" };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;
            var lineas = new List<string> { "Sistema de Tostaduria de Cafe - Inicio", "Lote | Tipo | Oro lb | Tostado lb | Empacado lb | Bolsas" };
            lineas.AddRange(datos.Select(x => $"{x.Lote} | {x.Tipo} | {x.Oro_lb:N3} | {x.Tostado_lb:N3} | {x.Empacado_lb:N3} | {x.Bolsas}"));
            EscribirPdf(dialogo.FileName, lineas);
        }
        private static void EscribirPdf(string ruta, List<string> lineas)
        {
            var paginas = lineas.Chunk(56).ToList();
            var objetos = new List<string> { "<< /Type /Catalog /Pages 2 0 R >>", "", "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>" };
            var referencias = new List<int>();
            foreach (var pagina in paginas)
            {
                int numPagina = objetos.Count + 1; int numContenido = numPagina + 1; referencias.Add(numPagina);
                var contenido = new StringBuilder("BT /F1 9 Tf 35 800 Td 13 TL ");
                foreach (string linea in pagina) contenido.Append('(').Append(PdfEscapar(linea)).Append(") Tj T* ");
                contenido.Append("ET"); string stream = contenido.ToString();
                objetos.Add($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 842 842] /Resources << /Font << /F1 3 0 R >> >> /Contents {numContenido} 0 R >>");
                objetos.Add($"<< /Length {Encoding.Latin1.GetByteCount(stream)} >>\nstream\n{stream}\nendstream");
            }
            objetos[1] = $"<< /Type /Pages /Kids [{string.Join(" ", referencias.Select(x => $"{x} 0 R"))}] /Count {referencias.Count} >>";
            using var fs = File.Create(ruta); fs.Write(Encoding.ASCII.GetBytes("%PDF-1.4\n")); var offsets = new List<long> { 0 };
            for (int i = 0; i < objetos.Count; i++) { offsets.Add(fs.Position); var bytes = Encoding.Latin1.GetBytes($"{i + 1} 0 obj\n{objetos[i]}\nendobj\n"); fs.Write(bytes); }
            long xref = fs.Position; var tail = new StringBuilder($"xref\n0 {objetos.Count + 1}\n0000000000 65535 f \n"); foreach (long offset in offsets.Skip(1)) tail.Append(offset.ToString("D10")).Append(" 00000 n \n"); tail.Append($"trailer\n<< /Size {objetos.Count + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF"); fs.Write(Encoding.ASCII.GetBytes(tail.ToString()));
        }
        private static string PdfEscapar(string s) => s.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u").Replace("ñ", "n").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("Ñ", "N");
    }
}
