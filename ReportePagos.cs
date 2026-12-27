using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;

namespace Tostaduria;

internal sealed class ReportePagos
{
    private readonly List<string[]> filas;
    private readonly DateTime desde, hasta;
    private readonly string autor;
    private readonly decimal total;
    private int siguiente, pagina;
    private List<string[]> impresion = new();

    internal ReportePagos(IEnumerable<Pago> pagos, DateTime desde, DateTime hasta, string autor)
    {
        this.desde = desde.Date;
        this.hasta = hasta.Date;
        this.autor = autor;
        if (this.desde > this.hasta)
            throw new Exception("La fecha inicial no puede superar la final.");
        var seleccion = pagos.Where(x => x.Inicio.Date >= this.desde && x.Inicio.Date <= this.hasta)
            .OrderBy(x => x.Inicio).ThenBy(x => x.Numero).ToList();
        if (seleccion.Count == 0)
            throw new Exception("No hay pagos en este período para generar el reporte.");
        total = seleccion.Sum(x => x.Total);
        filas = seleccion.Select(x => new[] { Repositorio.Numero(x.Numero), x.Trabajador,
            x.Inicio.ToString("dd/MM/yyyy"), x.Fin.ToString("dd/MM/yyyy"), x.Dias.ToString(),
            x.Tarifa.ToString("N2"), x.Total.ToString("N2"), x.Pagado ? "Pagado" : "Pendiente",
            x.FechaPago?.ToString("dd/MM/yyyy") ?? "" }).ToList();
    }
    private string NombrePdf => $"Reporte-pagos-{desde:yyyyMMdd}-{hasta:yyyyMMdd}.pdf";
    internal void Mostrar(IWin32Window propietario) => CrearReporte().Mostrar(propietario, NombrePdf);
    internal void GuardarPdf(IWin32Window propietario) => CrearReporte().GuardarPdf(propietario, NombrePdf);

    private VistaPreviaReporte CrearReporte() =>
        new VistaPreviaReporte("Reporte de pagos - Hacienda Montecristo", new Margins(28, 28, 28, 28),
            () => { siguiente = 0; pagina = 0; impresion = filas.Select(f => (string[])f.Clone()).ToList(); },
            Dibujar);

    private bool Dibujar(Graphics g, Rectangle limites)
    {
        using var normal = new Font("Arial", 8);
        using var negrita = new Font("Arial", 8, FontStyle.Bold);
        using var titulo = new Font("Arial", 12, FontStyle.Bold);
        using var centro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var izquierda = new StringFormat { LineAlignment = StringAlignment.Center };
        using var derecha = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        float x = limites.Left, y = limites.Top, ancho = limites.Width;
        void Linea(string texto, Font fuente, float alto)
        {
            g.DrawString(texto, fuente, Brushes.Black, new RectangleF(x, y, ancho, alto), centro);
            y += alto;
        }
        using var subtitulo = new Font("Arial", 9.5f, FontStyle.Bold);
        try
        {
            string rutaLogo = Path.Combine(AppContext.BaseDirectory, "Assets", "LogoMontecristoReporte.jpeg");
            if (File.Exists(rutaLogo))
            {
                using var logo = Image.FromFile(rutaLogo);
                g.DrawImage(logo, new RectangleF(x + ancho - 92, y + 2, 88, 36));
            }
        }
        catch (IOException) { /* El reporte continúa si el logotipo no está disponible. */ }
        catch (ArgumentException) { /* El reporte continúa si la imagen no es válida. */ }
        Linea("HACIENDA MONTECRISTO", titulo, 24);
        Linea("REPORTE DE PAGOS TOSTADURÍA DE CAFÉ", subtitulo, 22);
        Linea($"ORDEN DE TRABAJO DEL {desde:dd/MM/yyyy}     AL     {hasta:dd/MM/yyyy}", negrita, 24);
        y += 8;
        float[] proporciones = { .05f, .18f, .12f, .12f, .06f, .11f, .12f, .12f, .12f };
        float[] anchos = proporciones.Select(p => ancho * p).ToArray();
        void Fila(string[] valores, float alto, bool encabezado)
        {
            float cx = x;
            for (int i = 0; i < valores.Length; i++)
            {
                var rect = new RectangleF(cx, y, anchos[i], alto);
                if (encabezado) g.FillRectangle(Brushes.Gainsboro, rect);
                g.DrawRectangle(Pens.Black, rect.X, rect.Y, rect.Width, rect.Height);
                g.DrawString(valores[i], encabezado ? negrita : normal, Brushes.Black,
                    new RectangleF(cx + 3, y + 3, anchos[i] - 6, alto - 6),
                    encabezado ? centro : i is 4 or 5 or 6 ? derecha : izquierda);
                cx += anchos[i];
            }
            y += alto;
        }
        Fila(new[] { "No.", "Trabajador", "Inicio", "Fin", "Días", "Pago diario (L)", "Total (L)", "Estado", "Fecha pago" }, 32, true);
        float fin = limites.Bottom - 100;
        int inicio = siguiente;
        while (siguiente < filas.Count)
        {
            var fila = impresion[siguiente];
            float alto = 30;
            for (int i = 0; i < fila.Length; i++)
                alto = Math.Max(alto, (float)Math.Ceiling(g.MeasureString(fila[i], normal,
                    new SizeF(anchos[i] - 6, 100000), izquierda).Height) + 8);
            if (alto > fin - y && siguiente > inicio) break;
            // Una fila excepcionalmente larga continúa en otra página sin perder texto.
            if (alto > fin - y)
            {
                float disponible = fin - y;
                var parte = new string[fila.Length];
                var resto = new string[fila.Length];
                for (int i = 0; i < fila.Length; i++)
                {
                    g.MeasureString(fila[i], normal, new SizeF(anchos[i] - 6, disponible - 8),
                        izquierda, out int caracteres, out _);
                    parte[i] = fila[i][..caracteres];
                    resto[i] = fila[i][caracteres..];
                }
                Fila(parte, disponible, false);
                impresion[siguiente] = resto;
                break;
            }
            Fila(fila, alto, false);
            siguiente++;
        }
        bool hayMas = siguiente < filas.Count;
        if (!hayMas)
            g.DrawString($"TOTAL DE PAGOS: L {total:N2}", negrita, Brushes.Black,
                new RectangleF(x, y + 10, ancho, 26), derecha);
        g.DrawString($"Generado por: {autor}", normal, Brushes.Black,
            new RectangleF(x, limites.Bottom - 44, ancho, 20), izquierda);
        g.DrawString($"Página {++pagina}" + (hayMas ? " — continúa" : ""), normal, Brushes.Black,
            new RectangleF(x, limites.Bottom - 24, ancho, 20), derecha);
        return hayMas;
    }
}


