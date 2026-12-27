using System.Drawing.Printing;

namespace Tostaduria;

internal sealed class ReporteInventario(string tipo, DateTime fecha, string[] encabezados, List<string[]> filas)
{
    internal void Mostrar(IWin32Window propietario)
    {
        int siguiente = 0;
        var vista = new VistaPreviaReporte("Inventario de café - Hacienda Montecristo",
            new Margins(34, 34, 32, 32), () => siguiente = 0,
            (g, limites) => Dibujar(g, limites, ref siguiente));
        vista.Mostrar(propietario, $"Inventario-cafe-{fecha:yyyyMMdd}.pdf");
    }

    private bool Dibujar(Graphics g, Rectangle limites, ref int siguiente)
    {
        using var titulo = new Font("Arial", 12, FontStyle.Bold);
        using var negrita = new Font("Arial", 9, FontStyle.Bold);
        using var normal = new Font("Arial", 8.5f);
        using var centro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        string ruta = Path.Combine(AppContext.BaseDirectory, "Assets", "LogoMontecristoReporte.jpeg");
        try
        {
            if (File.Exists(ruta))
            {
                using var logo = Image.FromFile(ruta);
                g.DrawImage(logo, new RectangleF(limites.Right - 92, limites.Top + 2, 88, 36));
            }
        }
        catch (IOException) { /* El inventario se puede imprimir sin el logo. */ }
        catch (ArgumentException) { /* El inventario se puede imprimir si la imagen es inválida. */ }

        float y = limites.Top;
        void DibujarLinea(string texto, Font fuente, float alto)
        {
            g.DrawString(texto, fuente, Brushes.Black, new RectangleF(limites.Left, y, limites.Width, alto), centro);
            y += alto;
        }

        DibujarLinea("HACIENDA MONTECRISTO", titulo, 24);
        DibujarLinea("INVENTARIO DE CAFÉ", negrita, 22);
        DibujarLinea($"FECHA {fecha:dd/MM/yyyy}     |     TIPO DE CAFÉ: {tipo}", normal, 24);

        float anchoCelda = (float)limites.Width / encabezados.Length;
        void DibujarFila(string[] valores, float alto, bool encabezado)
        {
            for (int i = 0; i < valores.Length; i++)
            {
                var celda = new RectangleF(limites.Left + i * anchoCelda, y, anchoCelda, alto);
                if (encabezado) g.FillRectangle(Brushes.Gainsboro, celda);
                g.DrawRectangle(Pens.Black, celda.X, celda.Y, celda.Width, celda.Height);
                celda.Inflate(-3, -2);
                g.DrawString(valores[i], encabezado ? negrita : normal, Brushes.Black, celda, centro);
            }
            y += alto;
        }

        DibujarFila(encabezados, 34, true);
        const float altoFila = 24;
        while (siguiente < filas.Count && y + altoFila <= limites.Bottom)
        {
            DibujarFila(filas[siguiente], altoFila, false);
            siguiente++;
        }
        return siguiente < filas.Count;
    }
}
