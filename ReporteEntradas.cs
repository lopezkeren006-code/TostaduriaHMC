using System.Drawing.Printing;

namespace Tostaduria;

internal sealed class ReporteEntradas
{
    internal sealed record Fila(string Documento, string Fecha, string Tipo, string Lote,
        string Entrada, string Proveedor, decimal Libras);

    private readonly List<Fila> filas;
    private readonly DateTime desde;
    private readonly DateTime hasta;

    internal static List<Fila> Seleccionar(IEnumerable<Entrada> entradas, DateTime desde, DateTime hasta) =>
        entradas.Where(x => x.Fecha.Date >= desde.Date && x.Fecha.Date <= hasta.Date)
            .OrderByDescending(x => x.Numero)
            .Select(x => new Fila(Repositorio.Numero(x.Numero), x.Fecha.ToShortDateString(),
                x.Tipo, x.Lote, x.EntradaDestino, x.Proveedor, x.Libras))
            .ToList();

    internal ReporteEntradas(IEnumerable<Entrada> entradas, DateTime desde, DateTime hasta)
    {
        if (desde.Date > hasta.Date)
            throw new Exception("La fecha inicial no puede superar la final.");

        this.desde = desde.Date;
        this.hasta = hasta.Date;
        filas = Seleccionar(entradas, desde, hasta);
        if (filas.Count == 0)
            throw new Exception("No hay entradas de café en este período para generar el reporte.");
    }

    private string NombrePdf => $"Reporte-entradas-{desde:yyyyMMdd}-{hasta:yyyyMMdd}.pdf";
    internal void Mostrar(IWin32Window propietario) => CrearReporte().Mostrar(propietario, NombrePdf);
    internal void GuardarPdf(IWin32Window propietario) => CrearReporte().GuardarPdf(propietario, NombrePdf);

    private VistaPreviaReporte CrearReporte()
    {
        int siguiente = 0;
        return new VistaPreviaReporte("Reporte de entradas de café", new Margins(28, 28, 28, 28),
            () => siguiente = 0, (g, limites) => Dibujar(g, limites, ref siguiente));
    }

    private bool Dibujar(Graphics g, Rectangle limites, ref int siguiente)
    {
        using var titulo = new Font("Arial", 12, FontStyle.Bold);
        using var subtitulo = new Font("Arial", 9.5f, FontStyle.Bold);
        using var periodo = new Font("Arial", 7.4f, FontStyle.Bold);
        using var negrita = new Font("Arial", 8, FontStyle.Bold);
        using var normal = new Font("Arial", 8);
        using var centro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        float y = limites.Top;
        try
        {
            string rutaLogo = Path.Combine(AppContext.BaseDirectory, "Assets", "LogoMontecristoReporte.jpeg");
            if (File.Exists(rutaLogo))
            {
                using var logo = Image.FromFile(rutaLogo);
                g.DrawImage(logo, new RectangleF(limites.Right - 92, y + 2, 88, 36));
            }
        }
        catch (IOException) { /* El reporte sigue disponible si falta el logotipo. */ }
        catch (ArgumentException) { /* El reporte sigue disponible si la imagen no es válida. */ }

        void DibujarLinea(string texto, Font fuente, float alto)
        {
            g.DrawString(texto, fuente, Brushes.Black,
                new RectangleF(limites.Left, y, limites.Width, alto), centro);
            y += alto;
        }

        DibujarLinea("HACIENDA MONTECRISTO", titulo, 24);
        DibujarLinea("REPORTE DE ENTRADAS TOSTADURÍA DE CAFÉ", subtitulo, 22);
        DibujarLinea($"ORDEN DE TRABAJO DEL {desde:dd/MM/yyyy}     AL     {hasta:dd/MM/yyyy}", periodo, 24);

        float[] proporciones = { .12f, .13f, .09f, .19f, .14f, .20f, .13f };
        float[] anchos = proporciones.Select(p => p * limites.Width).ToArray();
        void DibujarFila(string[] valores, float alto, bool encabezado)
        {
            float x = limites.Left;
            for (int i = 0; i < valores.Length; i++)
            {
                var celda = new RectangleF(x, y, anchos[i], alto);
                if (encabezado) g.FillRectangle(Brushes.Gainsboro, celda);
                g.DrawRectangle(Pens.Black, celda.X, celda.Y, celda.Width, celda.Height);
                celda.Inflate(-3, -3);
                g.DrawString(valores[i], encabezado ? negrita : normal, Brushes.Black, celda, centro);
                x += anchos[i];
            }
            y += alto;
        }

        DibujarFila(new[] { "Documento", "Fecha", "Tipo", "Lote", "Entrada", "Proveedor", "Libras" }, 26, true);
        int primera = siguiente;
        while (siguiente < filas.Count)
        {
            var fila = filas[siguiente];
            string[] valores = { fila.Documento, fila.Fecha, fila.Tipo, fila.Lote, fila.Entrada,
                fila.Proveedor, fila.Libras.ToString(Estilo.FormatoDecimal(nameof(Fila.Libras))) };
            float alto = 24;
            for (int i = 0; i < valores.Length; i++)
                alto = Math.Max(alto, (float)Math.Ceiling(g.MeasureString(valores[i], normal,
                    new SizeF(anchos[i] - 6, limites.Height), centro).Height) + 6);
            if (y + alto > limites.Bottom && siguiente > primera) break;
            DibujarFila(valores, Math.Min(alto, limites.Bottom - y), false);
            siguiente++;
        }
        return siguiente < filas.Count;
    }
}
