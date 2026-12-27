using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;

namespace Tostaduria;

// Recrea la hoja impresa de Hacienda Montecristo con los datos del período.
internal sealed class ReporteHoja
{
    private static readonly string[] Tamanos = { "12 ONZ", "14 ONZ", "16 ONZ" };
    private readonly List<ProductoReporte> productos = new();
    private readonly DateTime desde, hasta;
    private readonly string generadoPor;
    private readonly string tipoReporte;
    private readonly int? numeroEmpaque;
    private readonly int? numeroDetalle;
    private int siguienteProducto;
    private const float AltoFirmas = 54;
    private readonly decimal oro, tostado, minutos;
    private readonly decimal tandas;
    private readonly int tiempoEmpacadoMinutos;
    private readonly int? cantidadEmpleados;
    private readonly decimal[] onzasPorTamano = new decimal[3];

    private sealed class ProductoReporte(string codigo, string nombre)
    {
        internal string Codigo { get; } = codigo;
        internal string Nombre { get; } = nombre;
        internal int[] Bolsas { get; } = new int[3];
        internal decimal[] Onzas { get; } = new decimal[3];
    }

    internal ReporteHoja(IEnumerable<Produccion> producciones, IEnumerable<Empaque> empaques,
        DateTime desde, DateTime hasta, string generadoPor, string tipoCafe, int? tiempoEmpacadoManualMinutos = null,
        int? tiempoTostadoManualMinutos = null, int? cantidadEmpleados = null, int? numeroEmpaque = null,
        int? numeroDetalle = null)
    {
        this.generadoPor = generadoPor;
        this.numeroEmpaque = numeroEmpaque;
        this.numeroDetalle = numeroDetalle;
        tipoReporte = Calidad(tipoCafe);
        if (tipoReporte is not ("HG" or "STOLOCK"))
            throw new ArgumentException("Seleccione HG o STOLOCK para el reporte.", nameof(tipoCafe));
        this.desde = desde.Date;
        this.hasta = hasta.Date;
        this.cantidadEmpleados = cantidadEmpleados;
        if (this.desde > this.hasta)
            throw new Exception("La fecha inicial no puede superar la final.");

        var todasProducciones = producciones.ToList();
        var tiposPorProduccion = todasProducciones.ToDictionary(p => p.Numero, p => Calidad(p.Tipo));
        var produccionesDelTipo = todasProducciones.Where(p => tiposPorProduccion[p.Numero] == tipoReporte)
            .OrderBy(p => p.Numero).ToList();
        var ps = produccionesDelTipo.Where(p => !numeroEmpaque.HasValue &&
            p.Fecha.Date >= this.desde && p.Fecha.Date <= this.hasta).ToList();
        string TipoDetalle(Empaque empaque, DetalleEmpaque detalle)
        {
            if (!string.IsNullOrWhiteSpace(detalle.TipoCafe)) return Calidad(detalle.TipoCafe);
            var tipos = Repositorio.ConsumosDe(empaque)
                .Select(c => tiposPorProduccion.GetValueOrDefault(c.Produccion, ""))
                .Where(t => t.Length > 0).Distinct().ToList();
            if (tipos.Count == 1) return tipos[0];
            throw new Exception($"No se puede identificar el tipo de café del empaque {Repositorio.Numero(empaque.Numero)} para separar HG y STOLOCK.");
        }
        var es = empaques.Where(e => e.Fecha.Date >= this.desde && e.Fecha.Date <= this.hasta &&
                (!numeroEmpaque.HasValue || e.Numero == numeroEmpaque.Value))
            .Select(e => new Empaque
            {
                Numero = e.Numero, Fecha = e.Fecha, Produccion = e.Produccion,
                TiempoEmpacadoMinutos = numeroDetalle.HasValue ? null : e.TiempoEmpacadoMinutos,
                Consumos = e.Consumos,
                Detalles = e.Detalles.Where((d, indice) =>
                    (!numeroDetalle.HasValue || indice + 1 == numeroDetalle.Value) &&
                    d.Bolsas > 0 && TipoDetalle(e, d) == tipoReporte).ToList()
            }).Where(e => e.Detalles.Count > 0).ToList();
        tiempoEmpacadoMinutos = tiempoEmpacadoManualMinutos ?? es.Sum(e => e.TiempoEmpacadoMinutos ?? 0);
        if (numeroEmpaque is int numero && es.Count == 0)
            throw new Exception($"El empaque {Repositorio.Numero(numero)}{DetalleTexto} no tiene bolsas de {tipoReporte}.");
        if (ps.Count == 0 && es.Count == 0)
            throw new Exception($"No hay producción ni empaque de {tipoReporte} en este período para generar el reporte.");

        if (ps.Count == 0 && !numeroEmpaque.HasValue)
        {
            // El empaque del período puede consumir café tostado en fechas anteriores.
            var origenes = es.SelectMany(Repositorio.ConsumosDe).Select(c => c.Produccion).ToHashSet();
            ps = produccionesDelTipo.Where(p => origenes.Contains(p.Numero)).ToList();
        }

        minutos = tiempoTostadoManualMinutos ?? ps.Sum(p => p.Tandas.Sum(t => t.Minutos));
        var catalogo = ReporteCatalogo.Productos.ToDictionary(p => p.Codigo, p => p.Nombre);
        var detallesOrdenados = es.OrderBy(e => e.Fecha.Date).ThenBy(e => e.Numero)
            .SelectMany(e => e.Detalles.Select(d => (Detalle: d, Producto: SepararProducto(d.Presentacion)))
                .OrderBy(d => d.Producto.Codigo, StringComparer.Ordinal));
        foreach (var (detalle, (codigo, nombre)) in detallesOrdenados)
        {
            if (codigo.Length == 0 || detalle.Bolsas <= 0) continue;
            var fila = new ProductoReporte(codigo, catalogo.GetValueOrDefault(codigo, nombre.Length == 0 ? codigo : nombre));
            decimal onzas = detalle.OnzasPorBolsa is 12m or 14m or 16m
                ? detalle.OnzasPorBolsa : detalle.LibrasPorBolsa * 16m;
            int tamano = Tamano(onzas);
            int cantidadBolsas = detalle.Bolsas;
            decimal totalOnzas = detalle.OnzasPorBolsa is 12m or 14m or 16m
                ? cantidadBolsas * Math.Max(1, detalle.BolsasPorPresentacion) * onzas : detalle.Total * 16m;
            fila.Bolsas[tamano] = cantidadBolsas;
            fila.Onzas[tamano] = totalOnzas;
            onzasPorTamano[tamano] += totalOnzas;
            productos.Add(fila);
        }

        decimal factorOro = tipoReporte == "STOLOCK" ? 1.27m : 1.20m;
        const decimal librasOroPorTostada = 20m;
        tostado = onzasPorTamano.Sum() / 16m;
        oro = tostado * factorOro;
        tandas = oro / librasOroPorTostada;

    }

    private static string Calidad(string tipo) => tipo.Trim().ToUpperInvariant() switch
    {
        "STOCK" or "STOLOCK" => "STOLOCK",
        "HG" => "HG",
        "SHG" => "SHG",
        "RESECA" => "RESECA",
        var otra => otra
    };

    private static int Tamano(decimal onzas) => onzas switch
    {
        12m => 0,
        14m => 1,
        _ => 2
    };

    private static (string Codigo, string Nombre) SepararProducto(string presentacion)
    {
        int separador = presentacion.IndexOf(" - ", StringComparison.Ordinal);
        if (separador <= 0) return ("", presentacion.Trim());
        return (presentacion[..separador].Trim(), presentacion[(separador + 3)..].Trim());
    }

    private static string N(decimal valor, int decimales = 2) =>
        valor.ToString("N" + decimales, CultureInfo.CurrentCulture);

    private string DetalleTexto => numeroDetalle is int detalle ? $" · DETALLE {detalle}" : "";
    private string DetalleNombrePdf => numeroDetalle is int detalle ? $"-detalle-{detalle}" : "";

    private string NombrePdf => numeroEmpaque is int numero
        ? $"Reporte-empaque-{Repositorio.Numero(numero)}{DetalleNombrePdf}-{tipoReporte}.pdf"
        : $"Reporte-produccion-{tipoReporte}-{desde:yyyyMMdd}-{hasta:yyyyMMdd}.pdf";

    internal void Mostrar(IWin32Window propietario) =>
        CrearReporte().Mostrar(propietario, NombrePdf);

    internal void GuardarPdf(IWin32Window propietario) =>
        CrearReporte().GuardarPdf(propietario, NombrePdf);

    private VistaPreviaReporte CrearReporte() =>
        new VistaPreviaReporte("Reporte de producción - Hacienda Montecristo",
            new Margins(28, 28, 28, 28),
            () => siguienteProducto = 0,
            Dibujar);

    private bool Dibujar(Graphics g, Rectangle limites)
    {
        using var normal = new Font("Arial", 7.4f);
        using var pequeno = new Font("Arial", 6.6f);
        using var negrita = new Font("Arial", 7.4f, FontStyle.Bold);
        using var negritaPequena = new Font("Arial", 6.6f, FontStyle.Bold);
        using var titulo = new Font("Arial", 12, FontStyle.Bold);
        using var subtitulo = new Font("Arial", 9.5f, FontStyle.Bold);
        using var centro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var izquierda = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };

        float x = limites.Left, y = limites.Top, ancho = limites.Width;
        void Texto(string texto, float alto, Font fuente)
        {
            g.DrawString(texto, fuente, Brushes.Black, new RectangleF(x, y, ancho, alto), centro);
            y += alto;
        }
        void Celda(string texto, float cx, float cy, float w, float h, Font fuente,
            StringFormat? formato = null, bool sombreada = false)
        {
            var rect = new RectangleF(cx, cy, w, h);
            if (sombreada) g.FillRectangle(Brushes.Gainsboro, rect);
            g.DrawRectangle(Pens.Black, rect.X, rect.Y, rect.Width, rect.Height);
            g.DrawString(texto, fuente, Brushes.Black,
                new RectangleF(cx + 2, cy + 1, w - 4, h - 2), formato ?? centro);
        }
        // Encabezado y logotipo de la hoja impresa.
        try
        {
            string logoRuta = Path.Combine(AppContext.BaseDirectory, "Assets", "LogoMontecristoReporte.jpeg");
            if (File.Exists(logoRuta))
            {
                using var logo = Image.FromFile(logoRuta);
                g.DrawImage(logo, new RectangleF(x + ancho - 92, y + 2, 88, 36));
            }
        }
        catch { /* La impresión continúa aunque falte el archivo del logotipo. */ }
        Texto("HACIENDA MONTECRISTO", 24, titulo);
        Texto("REPORTE DE PRODUCCIÓN TOSTADURÍA DE CAFÉ", 22, subtitulo);
        Texto(numeroEmpaque is int numero
            ? $"EMPAQUE No. {Repositorio.Numero(numero)}{DetalleTexto}     {desde:dd/MM/yyyy}     {tipoReporte}"
            : $"ORDEN DE TRABAJO DEL {desde:dd/MM/yyyy}     AL     {hasta:dd/MM/yyyy}", 24, negrita);

        // Distribución superior siguiendo las celdas y combinaciones de la imagen 2.
        float izquierdaResumen = x + ancho * .10f;
        float x2 = izquierdaResumen, x3 = x2 + ancho * .20f;
        float w1 = ancho * .20f, w2 = ancho * .20f, w4 = ancho * .20f;
        float w3 = ancho - w1 - w2 - w4;
        float x4 = x3 + w3;
        const float altoCabecera = 24, altoValor = 22;
        Celda("CANTIDAD TOSTADAS", x2, y, w2, altoCabecera, negrita);
        Celda("ONZAS EN ORO", x3, y, w3, altoCabecera, negrita);
        Celda(N(tandas, 3), x2, y + altoCabecera, w2, altoValor, normal);
        Celda(N(oro * 16m), x3, y + altoCabecera, w3, altoValor, normal);
        Celda("Cant. de empleados", x4, y, w4, altoCabecera, negrita);
        Celda(cantidadEmpleados?.ToString() ?? "", x4, y + altoCabecera, w4, altoValor, normal);
        y += altoCabecera + altoValor + 3;

        float q2 = izquierdaResumen, q3 = q2 + ancho * .20f;
        float q4 = q3 + ancho * .14f, q5 = q4 + ancho * .26f;
        float qw2 = ancho * .20f, qw3 = ancho * .14f;
        float qw4 = ancho * .26f, qw5 = ancho * .20f;
        const float altoCalidadCabecera = 24, altoCalidad = 27;
        Celda("LIBRAS CAFE ORO", q2, y, qw2, altoCalidadCabecera + altoCalidad * 4, negrita);
        Celda("CALIDADES", q3, y, qw3, altoCalidadCabecera, negrita);
        Celda("", q4, y, qw4, altoCalidadCabecera, normal);
        void CampoTiempo(string etiqueta, string valor, float cy, float alto)
        {
            float anchoEtiqueta = qw5 * .64f;
            Celda(etiqueta, q5, cy, anchoEtiqueta, alto, pequeno);
            Celda(valor, q5 + anchoEtiqueta, cy, qw5 - anchoEtiqueta, alto, pequeno);
        }
        long segundosTotales = decimal.ToInt64(decimal.Round(minutos * 60m, 0, MidpointRounding.AwayFromZero));
        string tiempoTexto = numeroEmpaque.HasValue ? "________"
            : $"{segundosTotales / 3600}H {(segundosTotales % 3600) / 60:00}M\n{segundosTotales % 60:00}S";
        CampoTiempo("TIEMPO DE\nTOSTADO", tiempoTexto, y, altoCalidadCabecera);
        y += altoCalidadCabecera;
        foreach (string calidad in new[] { "SHG", "HG", "STOLOCK", "RESECA" })
        {
            Celda(calidad + ":", q3, y, qw3, altoCalidad, normal);
            Celda(calidad == tipoReporte ? N(oro, 3) : "", q4, y, qw4, altoCalidad, normal);
            if (calidad == "SHG") CampoTiempo("TIEMPO DE\nEMPACADO",
                tiempoEmpacadoMinutos > 0 ? TiempoEmpaque.Formatear(tiempoEmpacadoMinutos) : "________", y, altoCalidad);
            else Celda("", q5, y, qw5, altoCalidad, normal);
            y += altoCalidad;
        }

        const float altoTotal = 19;
        Celda("LIBRAS TOSTADO", q2, y, qw2 + qw3, altoTotal, negrita);
        Celda(N(tostado, 3), q4, y, qw4, altoTotal, normal);
        Celda("", q5, y, qw5, altoTotal, normal);
        y += altoTotal;
        Celda("UNIDADES", q2, y, qw2 + qw3, altoTotal, negrita);
        Celda("", q4, y, qw4, altoTotal, normal);
        Celda("", q5, y, qw5, altoTotal, normal);
        y += altoTotal + 3;

        y += 3;
        Texto("INSUMOS", 19, negrita);
        bool hayMas = DibujarTablaProductos(x, ref y, ancho, limites.Bottom - AltoFirmas,
            Celda, centro, izquierda, pequeno, negrita, negritaPequena);
        float pieY = limites.Bottom - AltoFirmas + 8;
        using var firmaDerecha = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        g.DrawString("Elaborado por: ____________________", normal, Brushes.Black,
            new RectangleF(x, pieY, ancho / 2, 20), izquierda);
        g.DrawString("Revisado por: ____________________", normal, Brushes.Black,
            new RectangleF(x + ancho / 2, pieY, ancho / 2, 20), firmaDerecha);
        g.DrawString("Generado por: " + generadoPor, normal, Brushes.Black,
            new RectangleF(x, pieY + 22, ancho, 20), izquierda);
        return hayMas;
    }

    // La grilla conserva las columnas y renglones del formato original.
    private bool DibujarTablaProductos(float x, ref float y, float ancho, float limiteContenido,
        Action<string, float, float, float, float, Font, StringFormat?, bool> celda,
        StringFormat centro, StringFormat izquierda, Font pequeno, Font negrita, Font negritaPequena)
    {
        float secuenciaW = ancho * .045f, codigoW = ancho * .105f, nombreW = ancho * .40f;
        float casillaW = nombreW * .25f;
        float numeroW = (ancho - secuenciaW - codigoW - nombreW) / 6f;
        float hGrupo = 15, hSub = 14;
        float espacioFilas = limiteContenido - y;
        float hFila = Math.Min(25, Math.Max(18,
            (espacioFilas - hGrupo - hSub - 34) / Math.Max(1, productos.Count)));
        float tablaX = x;
        celda("CÓDIGO DE TIPO DE CAFÉ", tablaX, y, secuenciaW + codigoW, hGrupo + hSub, pequeno, centro, true);
        celda("TIPO DE BOLSAS", tablaX + secuenciaW + codigoW, y, nombreW, hGrupo, negrita, centro, true);
        celda("Diferentes tipos de Presentación", tablaX + secuenciaW + codigoW, y + hGrupo, nombreW - casillaW, hSub, pequeno, centro, true);
        using var rotuloProduccion = new Font(pequeno.FontFamily, 5f);
        celda("Reporte de Produccion", tablaX + secuenciaW + codigoW + nombreW - casillaW, y + hGrupo, casillaW, hSub, rotuloProduccion, centro, true);
        celda("PRESENTACIÓN CANTIDAD X BOLSA", tablaX + secuenciaW + codigoW + nombreW, y, numeroW * 3, hGrupo, negritaPequena, centro, true);
        celda("CANTIDAD ONZAS", tablaX + secuenciaW + codigoW + nombreW + numeroW * 3, y, numeroW * 3, hGrupo, negrita, centro, true);
        y += hGrupo;
        for (int j = 0; j < 2; j++)
            for (int i = 0; i < Tamanos.Length; i++)
                celda(Tamanos[i], tablaX + secuenciaW + codigoW + nombreW + numeroW * (j * 3 + i), y, numeroW, hSub, pequeno, centro, true);
        y += hSub;

        int consecutivo = siguienteProducto + 1;
        while (siguienteProducto < productos.Count)
        {
            if (y + hFila + 34 > limiteContenido) return true;
            var producto = productos[siguienteProducto++];
            celda(consecutivo++.ToString(CultureInfo.CurrentCulture), tablaX, y, secuenciaW, hFila, pequeno, centro, false);
            celda(producto.Codigo, tablaX + secuenciaW, y, codigoW, hFila, pequeno, centro, false);
            float nombreX = tablaX + secuenciaW + codigoW;
            celda(producto.Nombre, nombreX, y, nombreW - casillaW, hFila, pequeno, izquierda, false);
            celda("", nombreX + nombreW - casillaW, y, casillaW, hFila, pequeno, centro, false);
            for (int i = 0; i < 3; i++)
            {
                celda(producto.Bolsas[i] == 0 ? "" : producto.Bolsas[i].ToString(CultureInfo.CurrentCulture),
                    tablaX + secuenciaW + codigoW + nombreW + numeroW * i, y, numeroW, hFila, pequeno, centro, false);
                celda(producto.Onzas[i] == 0 ? "" : N(producto.Onzas[i], 0),
                    tablaX + secuenciaW + codigoW + nombreW + numeroW * (3 + i), y, numeroW, hFila, pequeno, centro, false);
            }
            y += hFila;
        }
        float totalX = tablaX + secuenciaW + codigoW + nombreW;
        float tresColumnas = numeroW * 3;
        celda("TOTAL ONZ.", totalX, y, tresColumnas, 17, negrita, centro, true);
        for (int i = 0; i < 3; i++)
            celda(N(onzasPorTamano[i], 0), totalX + tresColumnas + numeroW * i, y, numeroW, 17, negrita, centro, true);
        y += 17;
        celda("TOTAL LBS", totalX, y, tresColumnas, 17, negrita, centro, true);
        for (int i = 0; i < 3; i++)
            celda(N(onzasPorTamano[i] / 16m), totalX + tresColumnas + numeroW * i, y, numeroW, 17, negrita, centro, true);
        y += 17;
        return false;
    }
}
