using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;

namespace Tostaduria;

internal sealed class ReporteTandas
{
    private sealed record Fila(string Tipo, Tanda Tanda, string Nota);
    private readonly DateTime fecha;
    private readonly List<Fila> todas;
    private readonly List<IGrouping<string, Fila>> grupos;
    private int pagina;

    internal ReporteTandas(DateTime fecha, IEnumerable<(string Tipo, Tanda Tanda, string Nota)> tandas)
    {
        this.fecha = fecha.Date;
        todas = tandas.Select(x => new Fila(x.Tipo, x.Tanda, x.Nota)).ToList();
        grupos = todas
            .GroupBy(x => x.Tipo, StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (grupos.Count == 0)
            throw new Exception("No hay tandas para imprimir en la fecha seleccionada.");
    }

    internal void Mostrar(IWin32Window propietario) =>
        CrearReporte().Mostrar(propietario, $"Tandas-produccion-{fecha:yyyyMMdd}.pdf");

    private VistaPreviaReporte CrearReporte() =>
        new VistaPreviaReporte("Tandas de producción - Hacienda Montecristo",
            new Margins(34, 34, 32, 32),
            () => pagina = 0,
            (lienzo, limites) =>
            {
                Dibujar(lienzo, limites, grupos[pagina]);
                pagina++;
                return pagina < grupos.Count;
            });

    private void Dibujar(Graphics g, Rectangle limites, IGrouping<string, Fila> grupo)
    {
        using var normal = new Font("Arial", 8.5f);
        using var pequena = new Font("Arial", 7.5f);
        using var negrita = new Font("Arial", 9f, FontStyle.Bold);
        using var titulo = new Font("Arial", 14f, FontStyle.Bold);
        using var centro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var izquierda = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };

        float x = limites.Left, y = limites.Top, ancho = limites.Width;
        try
        {
            string ruta = Path.Combine(AppContext.BaseDirectory, "Assets", "LogoMontecristoReporte.jpeg");
            if (File.Exists(ruta))
            {
                using var logo = Image.FromFile(ruta);
                g.DrawImage(logo, new RectangleF(x + ancho - 100, y, 92, 42));
            }
        }
        catch { /* La hoja se imprime aunque no esté disponible el logotipo. */ }

        g.DrawString("HACIENDA MONTECRISTO", titulo, Brushes.Black,
            new RectangleF(x, y + 2, ancho, 24), centro);
        y += 49;
        g.DrawString("FECHA:", negrita, Brushes.Black, new RectangleF(x + 15, y, 65, 22), izquierda);
        g.DrawString(fecha.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture), normal, Brushes.Black,
            new RectangleF(x + 84, y, ancho * .55f, 22), izquierda);
        g.DrawLine(Pens.Black, x + 84, y + 22, x + ancho * .64f, y + 22);
        y += 31;
        g.DrawString("CALIDAD DE CAFÉ:", negrita, Brushes.Black, new RectangleF(x + 15, y, 140, 22), izquierda);
        g.DrawString(grupo.Key, normal, Brushes.Black, new RectangleF(x + 160, y, ancho * .45f, 22), izquierda);
        g.DrawLine(Pens.Black, x + 160, y + 22, x + ancho * .64f, y + 22);
        y += 39;

        string[] encabezados = { "N°", "Cant. Oro", "Temp. Inicio", "Tiempo", "Temp. Final", "Peso-Tostado", "% Merma", "Observación" };
        float[] pesos = { .055f, .105f, .135f, .105f, .135f, .14f, .105f, .22f };
        float[] anchos = pesos.Select(p => ancho * p).ToArray();
        float tablaX = x + (ancho - anchos.Sum()) / 2f;
        const float altoCabecera = 31, altoFila = 20;

        void Celda(string texto, float cx, float cy, float cw, float ch, Font fuente, StringFormat formato)
        {
            g.DrawRectangle(Pens.Black, cx, cy, cw, ch);
            g.DrawString(texto, fuente, Brushes.Black,
                new RectangleF(cx + 2, cy + 1, cw - 4, ch - 2), formato);
        }

        float colX = tablaX;
        for (int i = 0; i < encabezados.Length; i++)
        {
            Celda(encabezados[i], colX, y, anchos[i], altoCabecera, negrita, centro);
            colX += anchos[i];
        }
        y += altoCabecera;

        int consecutivo = 1;
        foreach (var fila in grupo.Take(40))
        {
            var t = fila.Tanda;
            string[] valores =
            {
                consecutivo.ToString(CultureInfo.CurrentCulture),
                t.Oro.ToString("N3", CultureInfo.CurrentCulture),
                t.TemperaturaInicial.ToString("N3", CultureInfo.CurrentCulture),
                TiempoTostado.Formatear(t.Minutos),
                t.TemperaturaFinal.ToString("N2", CultureInfo.CurrentCulture),
                t.Tostado.ToString("N3", CultureInfo.CurrentCulture),
                t.Porcentaje.ToString("N2", CultureInfo.CurrentCulture),
                fila.Nota
            };
            colX = tablaX;
            for (int i = 0; i < valores.Length; i++)
            {
                Celda(valores[i], colX, y, anchos[i], altoFila, pequena,
                    i == valores.Length - 1 ? izquierda : centro);
                colX += anchos[i];
            }
            y += altoFila;
            consecutivo++;
        }
        for (; consecutivo <= 40; consecutivo++)
        {
            colX = tablaX;
            for (int i = 0; i < encabezados.Length; i++)
            {
                Celda(i == 0 ? consecutivo.ToString(CultureInfo.CurrentCulture) : "",
                    colX, y, anchos[i], altoFila, pequena, centro);
                colX += anchos[i];
            }
            y += altoFila;
        }

        long segundosTotales = decimal.ToInt64(decimal.Round(grupo.Sum(f => f.Tanda.Minutos) * 60m, 0, MidpointRounding.AwayFromZero));
        string tiempoTotal = $"{segundosTotales / 3600} h {(segundosTotales % 3600) / 60:00} min {segundosTotales % 60:00} s";
        y += 10;
        Celda("TOTALES DEL DÍA", tablaX, y, anchos.Sum(), altoFila, negrita, centro);
        y += altoFila;
        string resumen = $"Tandas: {grupo.Count()}   |   Oro: {grupo.Sum(f => f.Tanda.Oro).ToString("N3", CultureInfo.CurrentCulture)} lb   |   " +
            $"Tostado: {grupo.Sum(f => f.Tanda.Tostado).ToString("N3", CultureInfo.CurrentCulture)} lb   |   " +
            $"Merma: {grupo.Sum(f => f.Tanda.Merma).ToString("N3", CultureInfo.CurrentCulture)} lb";
        Celda(resumen, tablaX, y, anchos.Sum(), altoFila + 4, pequena, centro);
        y += altoFila + 4;
        Celda($"Tiempo total: {tiempoTotal}", tablaX, y, anchos.Sum(), altoFila, normal, centro);
    }
}
