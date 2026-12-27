using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Tostaduria
{
    public partial class FrmInicio : Form
    {
        private Repositorio repo = null!;
        private readonly Label resumenHoyTostado = new();
        private readonly Label resumenHoyEmpacado = new();
        private readonly Label resumenHoyBolsas = new();
        private readonly Label resumenHoyTostadoStock = new();
        private readonly Label resumenHoyEmpacadoStock = new();
        private readonly Label resumenHoyBolsasStock = new();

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

        private void ConstruirInterfaz()
        {
            SuspendLayout();
            Controls.Clear();
            var fondo = new FondoInicio { Dock = DockStyle.Fill, BackColor = Estilo.Fondo };
            var tarjetas = new TableLayoutPanel
            {
                Name = "tarjetasInicio", ColumnCount = 3, RowCount = 1,
                BackColor = Color.Transparent, Margin = new Padding(0), Padding = new Padding(0)
            };
            for (int i = 0; i < 3; i++) tarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            tarjetas.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var oro = new TarjetaInicio { Name = "tarjetaOro", Text = "Café oro disponible", Icono = 0 };
            var tostadoDisponible = new TarjetaInicio { Name = "tarjetaTostado", Text = "Café tostado sin empacar", Icono = 1 };
            var dia = new TarjetaInicio { Name = "tarjetaDia", Text = "Resumen del día", Icono = 2 };
            oro.Controls.Add(ContenidoSaldos(("HG", hg), ("Stock", stock)));
            tostadoDisponible.Controls.Add(ContenidoSaldos(("Tostado", tostado), ("Bolsas empacadas", bolsas)));

            var diaLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 4,
                BackColor = Color.Transparent, Padding = new Padding(0)
            };
            diaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            diaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            diaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            for (int i = 0; i < 4; i++) diaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            var tituloHg = Etiqueta("HG"); tituloHg.TextAlign = ContentAlignment.MiddleCenter;
            var tituloStock = Etiqueta("Stock"); tituloStock.TextAlign = ContentAlignment.MiddleCenter;
            diaLayout.Controls.Add(tituloHg, 1, 0); diaLayout.Controls.Add(tituloStock, 2, 0);
            AgregarLineaDia(diaLayout, "Tostado", resumenHoyTostado, resumenHoyTostadoStock, 1);
            AgregarLineaDia(diaLayout, "Empacado", resumenHoyEmpacado, resumenHoyEmpacadoStock, 2);
            AgregarLineaDia(diaLayout, "Bolsas", resumenHoyBolsas, resumenHoyBolsasStock, 3);
            dia.Controls.Add(diaLayout);
            tarjetas.Controls.Add(oro, 0, 0); tarjetas.Controls.Add(tostadoDisponible, 1, 0); tarjetas.Controls.Add(dia, 2, 0);
            fondo.Controls.Add(tarjetas);
            void Distribuir()
            {
                int ancho = Math.Max(0, Math.Min(1540, fondo.ClientSize.Width - 28));
                int alto = Math.Min(330, Math.Max(260, (int)(fondo.ClientSize.Height * .37)));
                int arriba = Math.Max(24, (int)(fondo.ClientSize.Height * .15));
                tarjetas.SetBounds((fondo.ClientSize.Width - ancho) / 2, arriba, ancho, alto);
                float tamano = ancho < 1120 ? 12f : 17f;
                foreach (var dato in new[] { hg, stock, tostado, bolsas }) dato.Font = new Font("Segoe UI", tamano, FontStyle.Bold);
                foreach (var etiqueta in diaLayout.Controls.OfType<Label>()) etiqueta.Font = new Font("Segoe UI", ancho < 1120 ? 9f : 12f, FontStyle.Bold);
            }
            fondo.Resize += (_, _) => Distribuir();
            Controls.Add(fondo);
            Distribuir();
            ResumeLayout(true);
        }

        private static Label Etiqueta(string texto) => new()
        {
            Text = texto, Dock = DockStyle.Fill, AutoSize = false,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Estilo.Oscuro,
            TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(2)
        };

        private static TableLayoutPanel ContenidoSaldos(params (string Nombre, TextBox Valor)[] datos)
        {
            var contenido = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = datos.Length,
                BackColor = Color.Transparent, Padding = new Padding(0)
            };
            bool bolsasEmpacadas = datos.Any(d => d.Nombre == "Bolsas empacadas");
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, bolsasEmpacadas ? 54 : 40));
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, bolsasEmpacadas ? 46 : 60));
            for (int i = 0; i < datos.Length; i++)
            {
                contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / datos.Length));
                var etiqueta = Etiqueta(datos[i].Nombre + ":");
                etiqueta.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
                contenido.Controls.Add(etiqueta, 0, i);
                var valor = datos[i].Valor;
                valor.ReadOnly = true; valor.BorderStyle = BorderStyle.None;
                valor.BackColor = CampoValor.Beige; valor.ForeColor = Estilo.Oscuro;
                valor.TextAlign = HorizontalAlignment.Center; valor.TabStop = false;
                var campo = new CampoValor(valor) { Dock = DockStyle.Fill, Margin = new Padding(4, 12, 0, 12) };
                contenido.Controls.Add(campo, 1, i);
            }
            return contenido;
        }
        private static void AgregarLineaDia(TableLayoutPanel tabla, string nombre, Label valor, Label valorStock, int fila)
        {
            tabla.Controls.Add(Etiqueta(nombre), 0, fila);
            foreach (var (dato, columna) in new[] { (valor, 1), (valorStock, 2) })
            {
                dato.Text = "0"; dato.Dock = DockStyle.Fill; dato.AutoSize = false;
                dato.TextAlign = ContentAlignment.MiddleCenter; dato.Margin = new Padding(2);
                dato.Font = new Font("Segoe UI", 10F, FontStyle.Bold); dato.ForeColor = Estilo.Oscuro;
                tabla.Controls.Add(dato, columna, fila);
            }
        }

        private static GraphicsPath Redondeado(RectangleF rect, float radio)
        {
            var camino = new GraphicsPath();
            float d = Math.Min(radio * 2, Math.Min(rect.Width, rect.Height));
            if (d <= 0) { camino.AddRectangle(rect); return camino; }
            camino.AddArc(rect.Left, rect.Top, d, d, 180, 90);
            camino.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
            camino.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            camino.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
            camino.CloseFigure(); return camino;
        }

        private sealed class TarjetaInicio : Panel
        {
            internal int Icono { get; set; }
            internal TarjetaInicio()
            {
                DoubleBuffered = true; Dock = DockStyle.Fill; Margin = new Padding(6);
                Padding = new Padding(23, 76, 23, 23); BackColor = Color.Transparent;
                SetStyle(ControlStyles.ResizeRedraw, true);
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new RectangleF(1, 1, Math.Max(1, Width - 8), Math.Max(1, Height - 9));
                for (int i = 6; i >= 1; i--)
                {
                    using var sombra = new SolidBrush(Color.FromArgb(5, 75, 40, 18));
                    using var caminoSombra = Redondeado(new RectangleF(rect.X + i / 2f, rect.Y + i, rect.Width, rect.Height), 22);
                    g.FillPath(sombra, caminoSombra);
                }
                using var contorno = Redondeado(rect, 22);
                using var cuerpo = new LinearGradientBrush(rect, Color.FromArgb(255, 250, 242), Color.FromArgb(249, 239, 223), 90f);
                g.FillPath(cuerpo, contorno);
                var estado = g.Save(); g.SetClip(contorno);
                using var encabezado = new LinearGradientBrush(new Rectangle(0, 0, Width, 64), Color.FromArgb(109, 48, 13), Color.FromArgb(90, 36, 7), 0f);
                g.FillRectangle(encabezado, 0, 0, Width, 64);
                DibujarIcono(g, Icono, new RectangleF(20, 16, 32, 32));
                using var fuente = new Font("Segoe UI", Width < 360 ? 10f : 13f, FontStyle.Bold);
                TextRenderer.DrawText(g, Text, fuente, new Rectangle(64, 1, Math.Max(1, Width - 84), 61), Color.FromArgb(255, 249, 234),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                g.Restore(estado);
                using var borde = new Pen(Color.FromArgb(173, 124, 80), 1);
                g.DrawPath(borde, contorno);
            }
            private static void DibujarIcono(Graphics g, int icono, RectangleF rect)
            {
                var estado = g.Save(); g.TranslateTransform(rect.X, rect.Y);
                using var crema = new SolidBrush(Color.FromArgb(255, 240, 210));
                if (icono == 0)
                {
                    g.TranslateTransform(16, 16); g.RotateTransform(34);
                    g.FillEllipse(crema, -12, -18, 24, 36);
                    using var surco = new Pen(Color.FromArgb(110, 54, 22), 2);
                    g.DrawBezier(surco, 0, -15, -10, -4, 10, 4, 0, 15);
                }
                else if (icono == 1)
                {
                    using var llama = new GraphicsPath();
                    llama.AddBezier(16, 0, 6, 9, 18, 11, 6, 15);
                    llama.AddBezier(6, 15, -5, 29, 11, 39, 17, 33);
                    llama.AddBezier(17, 33, 32, 38, 37, 23, 27, 12);
                    llama.AddBezier(27, 12, 29, 25, 18, 22, 21, 11);
                    llama.AddBezier(21, 11, 18, 7, 15, 5, 16, 0);
                    llama.CloseFigure(); g.FillPath(crema, llama);
                }
                else
                {
                    g.FillRectangle(crema, 1, 20, 7, 14);
                    g.FillRectangle(crema, 13, 10, 7, 24);
                    g.FillRectangle(crema, 25, 0, 7, 34);
                }
                g.Restore(estado);
            }
        }

        private sealed class CampoValor : Panel
        {
            internal static readonly Color Beige = Color.FromArgb(239, 213, 181);
            private readonly TextBox valor;
            internal CampoValor(TextBox valor)
            {
                DoubleBuffered = true; BackColor = Color.Transparent; this.valor = valor;
                Controls.Add(valor); valor.FontChanged += (_, _) => Centrar();
                Resize += (_, _) => Centrar(); SetStyle(ControlStyles.ResizeRedraw, true);
            }
            private void Centrar() => valor.SetBounds(8, Math.Max(0, (Height - valor.PreferredHeight) / 2), Math.Max(0, Width - 16), valor.PreferredHeight);
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e); e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var forma = Redondeado(new RectangleF(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1)), 14);
                using var color = new SolidBrush(Beige); e.Graphics.FillPath(color, forma);
            }
        }

        private sealed class FondoInicio : Panel
        {
            private readonly Image? decoracion;
            internal FondoInicio()
            {
                DoubleBuffered = true; SetStyle(ControlStyles.ResizeRedraw, true);
                string ruta = Path.Combine(AppContext.BaseDirectory, "Assets", "inicio-fondo-cafe.png");
                if (File.Exists(ruta))
                {
                    using var imagen = Image.FromFile(ruta);
                    decoracion = new Bitmap(imagen);
                }
            }
            protected override void OnPaintBackground(PaintEventArgs e)
            {
                if (decoracion != null) e.Graphics.DrawImage(decoracion, ClientRectangle);
                else
                {
                    using var fondo = new LinearGradientBrush(ClientRectangle, Color.FromArgb(250, 244, 234), Color.FromArgb(242, 228, 209), 90f);
                    e.Graphics.FillRectangle(fondo, ClientRectangle);
                }
            }
            protected override void Dispose(bool disposing)
            {
                if (disposing) decoracion?.Dispose();
                base.Dispose(disposing);
            }
        }
        private void ConfigurarComportamiento()
        {
            Refrescar = RefrescarPantalla;
            Refrescar();
        }

        private void RefrescarPantalla()
        {
            var saldos = repo.Inventario();
            hg.Text = Estilo.Lb(saldos.Where(x => x.Tipo == "HG").Sum(x => x.Oro));
            stock.Text = Estilo.Lb(saldos.Where(x => x.Tipo == "Stock").Sum(x => x.Oro));
            tostado.Text = Estilo.Lb(saldos.Sum(x => x.Tostado));
            bolsas.Text = saldos.Sum(x => x.Bolsas).ToString("N0");
            var hoy = DateTime.Today;
            var empaquesHoy = repo.Datos.Empaques.Where(x => x.Fecha.Date == hoy).ToList();
            var tiposProduccion = repo.Datos.Producciones.ToDictionary(p => p.Numero, p => p.Tipo);
            foreach (var (tipo, valorTostado, valorEmpacado, valorBolsas) in new[]
                {
                    ("HG", resumenHoyTostado, resumenHoyEmpacado, resumenHoyBolsas),
                    ("Stock", resumenHoyTostadoStock, resumenHoyEmpacadoStock, resumenHoyBolsasStock)
                })
            {
                valorTostado.Text = Estilo.Lb(repo.Datos.Producciones
                    .Where(p => p.Fecha.Date == hoy && p.Tipo == tipo).Sum(p => p.Tostado));
                decimal librasDia = 0;
                int bolsasDia = 0;
                foreach (var empaque in empaquesHoy)
                {
                    // Los registros anteriores sin tipo se separan por sus consumos de producción.
                    if (empaque.Detalles.Any(d => string.IsNullOrWhiteSpace(d.TipoCafe)))
                    {
                        var consumos = Repositorio.ConsumosDe(empaque)
                            .Where(c => tiposProduccion.GetValueOrDefault(c.Produccion) == tipo).ToList();
                        librasDia += consumos.Sum(c => c.Libras);
                        bolsasDia += consumos.Sum(c => c.Bolsas);
                    }
                    else
                    {
                        var detalles = empaque.Detalles.Where(d => d.TipoCafe == tipo).ToList();
                        librasDia += detalles.Sum(d => d.Total);
                        bolsasDia += detalles.Sum(d => d.Bolsas);
                    }
                }
                valorEmpacado.Text = librasDia.ToString("#,##0.00#") + " lb";
                valorBolsas.Text = bolsasDia.ToString("N0");
            }
        }
    }
}