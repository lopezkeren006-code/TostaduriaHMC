using System.Diagnostics;
using System.Drawing.Imaging;
using System.Drawing.Printing;

namespace Tostaduria;

internal sealed class VistaPreviaReporte(
    string titulo, Margins margenes, Action reiniciar, Func<Graphics, Rectangle, bool> dibujar)
{
    private const int AnchoCarta = 850;
    private const int AltoCarta = 1100;
    private const int Dpi = 200;
    private const int AnchoImagen = AnchoCarta * Dpi / 100;
    private const int AltoImagen = AltoCarta * Dpi / 100;

    private PrintDocument CrearDocumento(PrinterSettings? impresora = null)
    {
        var documento = new PrintDocument { DocumentName = titulo };
        if (impresora != null) documento.PrinterSettings = impresora;
        documento.DefaultPageSettings.PaperSize = new PaperSize("Carta", AnchoCarta, AltoCarta);
        documento.DefaultPageSettings.Margins = margenes;
        documento.BeginPrint += (_, _) => reiniciar();
        documento.PrintPage += (_, e) => e.HasMorePages = dibujar(e.Graphics!, e.MarginBounds);
        return documento;
    }

    private IEnumerable<byte[]> GenerarPaginas()
    {
        var limites = new Rectangle(margenes.Left, margenes.Top,
            AnchoCarta - margenes.Left - margenes.Right, AltoCarta - margenes.Top - margenes.Bottom);
        reiniciar();
        bool hayMas;
        do
        {
            using var pagina = new Bitmap(AnchoImagen, AltoImagen, PixelFormat.Format24bppRgb);
            pagina.SetResolution(Dpi, Dpi);
            using (var lienzo = Graphics.FromImage(pagina))
            {
                lienzo.Clear(Color.White);
                lienzo.PageUnit = GraphicsUnit.Inch;
                lienzo.PageScale = 0.01f;
                lienzo.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                hayMas = dibujar(lienzo, limites);
            }

            using var imagen = new MemoryStream();
            pagina.Save(imagen, ImageFormat.Png);
            yield return imagen.ToArray();
        } while (hayMas);
    }

    internal void Mostrar(IWin32Window propietario, string archivo)
    {
        var paginas = GenerarPaginas().ToList();
        using var ventana = new Form
        {
            Text = $"{titulo} — vista previa",
            Width = 1000,
            Height = 850,
            StartPosition = FormStartPosition.CenterParent,
            MinimizeBox = false
        };
        var vista = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.DarkGray };
        var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(5) };
        var imprimir = new Button { Text = "IMPRIMIR", AutoSize = true, Height = 30 };
        imprimir.Click += (_, _) => Estilo.Intentar(() =>
        {
            using var copia = CrearDocumento();
            using var dialogo = new PrintDialog { Document = copia, UseEXDialog = true, AllowSomePages = false };
            if (dialogo.ShowDialog(ventana) == DialogResult.OK) copia.Print();
        });
        var guardar = new Button { Text = "GUARDAR PDF", AutoSize = true, Height = 30 };
        guardar.Click += (_, _) => Estilo.Intentar(() => GuardarPdf(ventana, archivo));
        var cerrar = new Button { Text = "CERRAR", AutoSize = true, Height = 30 };
        cerrar.Click += (_, _) => ventana.Close();
        barra.Controls.Add(guardar);
        barra.Controls.Add(imprimir);
        barra.Controls.Add(cerrar);

        using var selector = new NumericUpDown { Minimum = 1, Maximum = paginas.Count, Width = 62 };
        void MostrarPagina()
        {
            using var contenido = new MemoryStream(paginas[(int)selector.Value - 1]);
            using var imagen = Image.FromStream(contenido);
            var anterior = vista.Image;
            vista.Image = new Bitmap(imagen);
            anterior?.Dispose();
        }

        if (paginas.Count > 1)
        {
            barra.Controls.Add(new Label { Text = $"Página (de {paginas.Count})", AutoSize = true, Margin = new Padding(8, 8, 3, 0) });
            barra.Controls.Add(selector);
            selector.ValueChanged += (_, _) => Estilo.Intentar(MostrarPagina);
        }
        ventana.Controls.Add(vista);
        ventana.Controls.Add(barra);
        MostrarPagina();
        try
        {
            ventana.ShowDialog(propietario);
        }
        finally
        {
            vista.Image?.Dispose();
        }
    }

    internal void GuardarPdf(IWin32Window propietario, string archivo)
    {
        var impresora = new PrinterSettings { PrinterName = "Microsoft Print to PDF" };
        if (!impresora.IsValid)
            throw new InvalidOperationException("Active Microsoft Print to PDF en las características de Windows para guardar el reporte.");

        using var dialogo = new SaveFileDialog
        {
            Title = "Guardar reporte en PDF",
            Filter = "Documento PDF (*.pdf)|*.pdf",
            DefaultExt = "pdf",
            AddExtension = true,
            FileName = archivo,
            OverwritePrompt = true
        };
        dialogo.FileOk += (_, e) =>
        {
            if (string.Equals(Path.GetExtension(dialogo.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
                return;

            e.Cancel = true;
            MessageBox.Show(propietario, "El nombre del archivo debe terminar en .pdf.",
                "Guardar reporte en PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        };
        if (dialogo.ShowDialog(propietario) != DialogResult.OK) return;

        string temporal = Path.Combine(Path.GetDirectoryName(dialogo.FileName)!, $"{Guid.NewGuid():N}.pdf");
        try
        {
            impresora.PrintToFile = true;
            impresora.PrintFileName = temporal;
            using var documento = CrearDocumento(impresora);
            documento.PrintController = new StandardPrintController();
            documento.Print();
            using (var contenido = File.OpenRead(temporal))
            {
                Span<byte> encabezado = stackalloc byte[5];
                if (contenido.ReadAtLeast(encabezado, encabezado.Length, throwOnEndOfStream: false) != encabezado.Length
                    || !encabezado.SequenceEqual("%PDF-"u8))
                    throw new IOException("Windows no generó un archivo PDF válido.");
            }

            File.Move(temporal, dialogo.FileName, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporal)) File.Delete(temporal);
        }

        string edge = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            "Microsoft", "Edge", "Application", "msedge.exe");
        string mensaje = $"PDF guardado en:\n{dialogo.FileName}";
        if (!File.Exists(edge))
        {
            MessageBox.Show(propietario, mensaje, "Reporte guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show(propietario, $"{mensaje}\n\n¿Abrir el PDF en Microsoft Edge?",
                "Reporte guardado", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
        {
            var inicio = new ProcessStartInfo(edge);
            inicio.ArgumentList.Add(new Uri(dialogo.FileName).AbsoluteUri);
            using var navegador = Process.Start(inicio);
        }
    }
}
