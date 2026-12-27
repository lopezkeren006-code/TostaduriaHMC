using System.Data;
using System.Drawing;
using System.Drawing.Printing;

namespace Tostaduria;

internal sealed class FrmCotizaciones : Form
{
    private sealed record Linea(string Producto, int Cantidad, decimal Precio)
    {
        public decimal Importe => Cantidad * Precio;
    }

    private readonly List<Linea> lineas = new();
    private readonly TextBox cliente = new() { MaxLength = 150 };
    private readonly TextBox rtnCliente = new() { MaxLength = 24 };
    private const string TelefonoEmisor = "+504 9550-0011";
    private const string CorreoEmisor = "agarcia@grupomontecristo.hn";
    private const string DireccionEmisor = "Veracruz, Copán, Carretera Internacional CA4, km 132";
    private readonly TextBox descripcion = new() { MaxLength = 400 };
    private readonly TextBox entrega = new() { MaxLength = 240 };
    private readonly TextBox producto = new() { MaxLength = 180 };
    private readonly NumericUpDown cantidad = Estilo.Numero(0, 100000);
    private readonly NumericUpDown precio = Estilo.Numero();
    private readonly NumericUpDown descuento = Estilo.Numero();
    private readonly NumericUpDown envio = Estilo.Numero();
    private readonly DataGridView tabla = Estilo.Tabla();
    private readonly Label totales = new() { AutoSize = true, Anchor = AnchorStyles.Left };
    private string referencia = NuevaReferencia();

    internal FrmCotizaciones(Repositorio repo)
    {
        BackColor = Estilo.Fondo;
        Font = new Font("Segoe UI", 10);
        cantidad.Value = 1;
        void BuscarProducto()
        {
            using var catalogo = repo.UsaSqlServer ? CatalogoProductos.Listar() : CatalogoLocal();
            using var selector = new FrmBuscarProducto(catalogo, () => repo.UsaSqlServer && repo.EsAdministrador);
            if (selector.ShowDialog(this) != DialogResult.OK) return;
            producto.Text = $"{selector.CodigoSeleccionado} - {selector.NombreSeleccionado}";
            cantidad.Focus();
        }
        var buscar = new Button { Text = "Buscar…", Dock = DockStyle.Fill, Margin = new Padding(4, 0, 0, 0) };
        buscar.Click += (_, _) => Estilo.Intentar(BuscarProducto);
        producto.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.F2) return;
            e.SuppressKeyPress = true;
            Estilo.Intentar(BuscarProducto);
        };
        var selectorProducto = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Height = 28, Margin = Padding.Empty };
        selectorProducto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        selectorProducto.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88));
        producto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        selectorProducto.Controls.Add(producto, 0, 0);
        selectorProducto.Controls.Add(buscar, 1, 0);

        var diseño = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14), ColumnCount = 2, RowCount = 4 };
        diseño.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        diseño.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        diseño.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
        diseño.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        diseño.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        diseño.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        Controls.Add(diseño);
        diseño.Controls.Add(Grupo("Datos de la cotización", ("Cliente", cliente), ("RTN del cliente", rtnCliente),
            ("Descripción", descripcion),
            ("Entrega", entrega)), 0, 0);
        diseño.Controls.Add(Grupo("Producto y precios", ("Producto", selectorProducto), ("Cantidad", cantidad),
            ("Precio unitario (L)", precio), ("Descuento (L)", descuento), ("Envío (L)", envio)), 1, 0);
        var acciones = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        diseño.Controls.Add(acciones, 0, 1);
        diseño.SetColumnSpan(acciones, 2);
        acciones.Controls.Add(Estilo.Boton("AGREGAR", (_, _) => Estilo.Intentar(Agregar)));
        acciones.Controls.Add(Estilo.Boton("QUITAR", (_, _) =>
        {
            if (tabla.CurrentRow?.DataBoundItem is not Linea linea) return;
            lineas.RemoveAt(tabla.CurrentRow.Index);
            ActualizarTabla();
        }));
        acciones.Controls.Add(Estilo.Boton("VISTA PREVIA", (_, _) => Estilo.Intentar(() => MostrarPdf(false))));
        acciones.Controls.Add(Estilo.Boton("GUARDAR PDF", (_, _) => Estilo.Intentar(() => MostrarPdf(true))));
        acciones.Controls.Add(Estilo.Boton("NUEVA / LIMPIAR", (_, _) => Limpiar()));
        diseño.Controls.Add(tabla, 0, 2);
        diseño.SetColumnSpan(tabla, 2);
        diseño.Controls.Add(totales, 0, 3);
        diseño.SetColumnSpan(totales, 2);

        descuento.ValueChanged += (_, _) => ActualizarTotales();
        envio.ValueChanged += (_, _) => ActualizarTotales();
        CambiosPendientes.Registrar(this, () => lineas.Count > 0 || cliente.TextLength > 0
            || rtnCliente.TextLength > 0 || descripcion.TextLength > 0 || entrega.TextLength > 0
            || producto.Text.Length > 0
            || descuento.Value > 0 || envio.Value > 0 || precio.Value > 0 || cantidad.Value != 1);
        ActualizarTabla();
    }


    private static DataTable CatalogoLocal()
    {
        var catalogo = new DataTable();
        catalogo.Columns.Add("Codigo", typeof(string));
        catalogo.Columns.Add("Nombre", typeof(string));
        foreach (var item in ReporteCatalogo.Productos)
            catalogo.Rows.Add(item.Codigo, item.Nombre);
        return catalogo;
    }

    private static GroupBox Grupo(string titulo, params (string Etiqueta, Control Campo)[] campos)
    {
        var grupo = new GroupBox { Text = titulo, Dock = DockStyle.Fill, Padding = new Padding(8) };
        var formulario = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = campos.Length };
        formulario.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
        formulario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < campos.Length; i++)
        {
            formulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            formulario.Controls.Add(new Label { Text = campos[i].Etiqueta, AutoSize = true, Anchor = AnchorStyles.Left }, 0, i);
            campos[i].Campo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            formulario.Controls.Add(campos[i].Campo, 1, i);
        }
        grupo.Controls.Add(formulario);
        return grupo;
    }

    private void Agregar()
    {
        string nombre = producto.Text.Trim();
        if (nombre.Length == 0 || nombre.Length > 180 || cantidad.Value <= 0 || precio.Value <= 0)
            throw new InvalidOperationException("Ingrese un producto de hasta 180 caracteres, una cantidad y un precio mayores que cero.");
        lineas.Add(new Linea(nombre, (int)cantidad.Value, precio.Value));
        producto.Clear();
        cantidad.Value = 1;
        precio.Value = 0;
        ActualizarTabla();
        producto.Focus();
    }

    private decimal Subtotal => lineas.Sum(x => x.Importe);
    private decimal Total => Subtotal - descuento.Value + envio.Value;

    private void ActualizarTabla()
    {
        tabla.DataSource = lineas.ToList();
        tabla.Columns[nameof(Linea.Producto)].FillWeight = 250;
        tabla.Columns[nameof(Linea.Precio)].HeaderText = "Precio unitario (L)";
        tabla.Columns[nameof(Linea.Importe)].HeaderText = "Importe (L)";
        tabla.Columns[nameof(Linea.Precio)].DefaultCellStyle.Format = "N2";
        tabla.Columns[nameof(Linea.Importe)].DefaultCellStyle.Format = "N2";
        ActualizarTotales();
    }

    private void ActualizarTotales() =>
        totales.Text = $"Subtotal {Estilo.Dinero(Subtotal)}   |   Descuento {Estilo.Dinero(descuento.Value)}   |   Envío {Estilo.Dinero(envio.Value)}   |   Total {Estilo.Dinero(Total)}";

    private void Limpiar()
    {
        if (!CambiosPendientes.Confirmar(this, "crear otra cotización")) return;
        lineas.Clear();
        cliente.Clear();
        rtnCliente.Clear();
        descripcion.Clear();
        entrega.Clear();
        producto.Clear();
        cantidad.Value = 1;
        precio.Value = descuento.Value = envio.Value = 0;
        referencia = NuevaReferencia();
        ActualizarTabla();
        cliente.Focus();
    }

    private static string NuevaReferencia() => $"COT-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}";

    private void MostrarPdf(bool guardar)
    {
        string destinatario = cliente.Text.Trim();
        if (destinatario.Length == 0 || lineas.Count == 0)
            throw new InvalidOperationException("Ingrese el cliente y agregue al menos un producto.");
        if (descuento.Value > Subtotal)
            throw new InvalidOperationException("El descuento no puede superar el subtotal.");

        int siguiente = 0, pagina = 0;
        var reporte = new VistaPreviaReporte($"Cotización {referencia}", new Margins(50, 50, 48, 48),
                () => { siguiente = 0; pagina = 0; },
                (lienzo, limites) => Dibujar(lienzo, limites, destinatario, ++pagina, ref siguiente));

        if (guardar) reporte.GuardarPdf(this, referencia + ".pdf");
        else reporte.Mostrar(this, referencia + ".pdf");
    }

    private bool Dibujar(Graphics g, Rectangle area, string destinatario, int pagina, ref int siguiente)
    {
        using var titulo = new Font("Segoe UI", 22, FontStyle.Bold);
        using var texto = new Font("Segoe UI", 10);
        using var negrita = new Font("Segoe UI", 10, FontStyle.Bold);
        using var cafe = new SolidBrush(Estilo.Cafe);
        using var papel = new SolidBrush(Color.FromArgb(249, 246, 242));
        using var tinta = new SolidBrush(Color.FromArgb(49, 37, 29));
        using var borde = new Pen(Color.FromArgb(174, 150, 131));
        using var cuadricula = new Pen(Estilo.Oscuro);
        using var marco = new System.Drawing.Drawing2D.GraphicsPath();
        const float diametro = 56;
        marco.AddArc(area.Left, area.Top, diametro, diametro, 180, 90);
        marco.AddArc(area.Right - diametro, area.Top, diametro, diametro, 270, 90);
        marco.AddArc(area.Right - diametro, area.Bottom - diametro, diametro, diametro, 0, 90);
        marco.AddArc(area.Left, area.Bottom - diametro, diametro, diametro, 90, 90);
        marco.CloseFigure();

        float x = area.Left + area.Width * .09f, ancho = area.Width * .82f;
        float datosX = x + ancho * .55f, anchoCliente = x + ancho - datosX;
        string clienteTexto = "Cliente: " + destinatario;
        if (!string.IsNullOrWhiteSpace(rtnCliente.Text))
            clienteTexto += "\nRTN: " + rtnCliente.Text.Trim();
        float altoCliente = g.MeasureString(clienteTexto, texto, (int)anchoCliente).Height + 8;
        float altoCabecera = Math.Max(area.Height * .21f, 125 + altoCliente);
        var estado = g.Save();
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.FillPath(papel, marco);
        g.SetClip(marco, System.Drawing.Drawing2D.CombineMode.Intersect);
        g.FillRectangle(cafe, area.Left, area.Top, area.Width, altoCabecera);
        g.Restore(estado);
        g.DrawPath(borde, marco);

        float logoY = area.Top + 46;
        string logo = Path.Combine(AppContext.BaseDirectory, "Assets", "LogoMontecristoReporte.jpeg");
        if (File.Exists(logo))
        {
            using var imagen = Image.FromFile(logo);
            float escala = Math.Min(183f / imagen.Width, 83f / imagen.Height);
            float logoAncho = imagen.Width * escala, logoAlto = imagen.Height * escala;
            g.FillRectangle(Brushes.White, x, logoY, logoAncho + 16, logoAlto + 16);
            g.DrawImage(imagen, x + 8, logoY + 8, logoAncho, logoAlto);
        }
        else
        {
            g.DrawString("Hacienda Montecristo", negrita, Brushes.White, x, logoY);
        }
        g.DrawString("COTIZACIÓN", titulo, Brushes.White, datosX, area.Top + 49);
        g.DrawString(referencia, negrita, Brushes.White, datosX, area.Top + 92);
        g.DrawString(clienteTexto, texto, Brushes.White,
            new RectangleF(datosX, area.Top + 118, anchoCliente, altoCliente));

        float y = area.Top + altoCabecera + 18;
        g.DrawLine(cuadricula, x, y, x + ancho, y);
        g.DrawString("DESCRIPCIÓN DE LA COTIZACIÓN", negrita, cafe, x + 8, y + 15);
        string detalle = descripcion.Text.Trim();
        if (!string.IsNullOrWhiteSpace(entrega.Text))
            detalle += (detalle.Length == 0 ? "" : "\n") + "Entrega: " + entrega.Text.Trim();
        float altoDetalle = g.MeasureString(detalle, texto, (int)ancho - 16).Height + 8;
        g.DrawString(detalle, texto, tinta, new RectangleF(x + 8, y + 39, ancho - 16, altoDetalle));
        y = Math.Max(y + 52 + altoDetalle, area.Top + area.Height * .39f);

        float[] columnas = { x, x + ancho * .49f, x + ancho * .68f, x + ancho * .84f, x + ancho };
        using var izquierda = new StringFormat { LineAlignment = StringAlignment.Center };
        using var derecha = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        void Celda(int columna, string valor, float alto, Font fuente, Brush color, Brush? fondo = null)
        {
            float cx = columnas[columna], anchoCelda = columnas[columna + 1] - cx;
            if (fondo != null) g.FillRectangle(fondo, cx, y, anchoCelda, alto);
            g.DrawRectangle(cuadricula, cx, y, anchoCelda, alto);
            g.DrawString(valor, fuente, color, new RectangleF(cx + 8, y + 2, anchoCelda - 16, alto - 4),
                columna == 0 ? izquierda : derecha);
        }

        const float altoFila = 29;
        Celda(0, "PRODUCTO", 34, negrita, Brushes.White, cafe);
        Celda(1, "CANTIDAD", 34, negrita, Brushes.White, cafe);
        Celda(2, "PRECIO (L)", 34, negrita, Brushes.White, cafe);
        Celda(3, "TOTAL (L)", 34, negrita, Brushes.White, cafe);
        y += 34;
        float inicioDetalle = y;
        const float altoRenglonContacto = 24, margenContacto = 8;
        const float altoContacto = altoRenglonContacto * 2 + margenContacto * 2;
        float pie = area.Bottom - 27 - altoContacto;
        float firmaY = pie - 43;
        bool hayAjustes = descuento.Value > 0 || envio.Value > 0;
        int ajustes = (hayAjustes ? 1 : 0) + (descuento.Value > 0 ? 1 : 0) + (envio.Value > 0 ? 1 : 0);
        float altoResumen = ajustes * altoFila + 36;
        while (siguiente < lineas.Count)
        {
            var linea = lineas[siguiente];
            float alto = Math.Max(altoFila, g.MeasureString(linea.Producto, texto, (int)(columnas[1] - x - 16)).Height + 8);
            if (y + alto + altoResumen > firmaY - 24 && y > inicioDetalle) return true;
            Celda(0, linea.Producto, alto, texto, tinta, papel);
            Celda(1, linea.Cantidad.ToString("N0"), alto, texto, tinta, papel);
            Celda(2, linea.Precio.ToString("N2"), alto, texto, tinta, papel);
            Celda(3, linea.Importe.ToString("N2"), alto, texto, tinta, papel);
            y += alto;
            siguiente++;
        }

        float finDetalle = Math.Min(area.Top + area.Height * .74f, firmaY - 24) - altoResumen;
        while (y < finDetalle)
        {
            float alto = Math.Min(altoFila, finDetalle - y);
            for (int columna = 0; columna < 4; columna++)
                Celda(columna, "", alto, texto, tinta, papel);
            y += alto;
        }
        void Resumen(string etiqueta, string importe, bool total = false)
        {
            float alto = total ? 36 : altoFila;
            Brush color = total ? Brushes.White : tinta;
            Brush? fondo = total ? cafe : null;
            Celda(0, "", alto, texto, tinta);
            Celda(1, "", alto, texto, tinta);
            Celda(2, etiqueta, alto, negrita, color, fondo);
            Celda(3, importe, alto, negrita, color, fondo);
            y += alto;
        }
        if (hayAjustes) Resumen("Subtotal", Subtotal.ToString("N2"));
        if (descuento.Value > 0) Resumen("Descuento", (-descuento.Value).ToString("N2"));
        if (envio.Value > 0) Resumen("Envío", envio.Value.ToString("N2"));
        Resumen("Total", Estilo.Dinero(Total), total: true);
        float anchoFirma = ancho * .38f, firmaVendedor = x + ancho - anchoFirma;
        g.DrawLine(cuadricula, x, firmaY, x + anchoFirma, firmaY);
        g.DrawLine(cuadricula, firmaVendedor, firmaY, x + ancho, firmaY);
        g.DrawString("Firma del cliente", texto, tinta, x, firmaY + 6);
        g.DrawString("Firma del vendedor", texto, tinta, firmaVendedor, firmaY + 6);
        using var iconos = new Font("Segoe MDL2 Assets", 10);
        using var contactoAlineado = new StringFormat { LineAlignment = StringAlignment.Center };
        const float anchoIcono = 24, espacioEntreDatos = 32;
        float AnchoContacto(string valor) => anchoIcono + g.MeasureString(valor, texto).Width;
        void DibujarContacto(string icono, string valor, float cx, float cy)
        {
            g.DrawString(icono, iconos, Brushes.White,
                new RectangleF(cx, cy, anchoIcono, altoRenglonContacto), contactoAlineado);
            g.DrawString(valor, texto, Brushes.White,
                new RectangleF(cx + anchoIcono, cy, AnchoContacto(valor) - anchoIcono + 2, altoRenglonContacto),
                contactoAlineado);
        }
        g.FillRectangle(cafe, x, pie, ancho, altoContacto);
        float anchoPrimeraLinea = AnchoContacto(TelefonoEmisor) + espacioEntreDatos + AnchoContacto(CorreoEmisor);
        float primeraX = x + (ancho - anchoPrimeraLinea) / 2;
        float primeraY = pie + margenContacto;
        DibujarContacto("\uE717", TelefonoEmisor, primeraX, primeraY);
        DibujarContacto("\uE715", CorreoEmisor, primeraX + AnchoContacto(TelefonoEmisor) + espacioEntreDatos, primeraY);
        DibujarContacto("\uE707", DireccionEmisor, x + (ancho - AnchoContacto(DireccionEmisor)) / 2,
            primeraY + altoRenglonContacto);
        if (pagina > 1)
            g.DrawString($"Página {pagina}", texto, tinta, x, area.Bottom - 27);
        return false;
    }
}
