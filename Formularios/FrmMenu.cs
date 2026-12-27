using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Tostaduria
{
    public partial class FrmMenu : Form
    {
        private Repositorio repo = null!;
        private readonly Dictionary<string, Form> paginas = new();
        private readonly Button btnSiguiente = new();
        private readonly Button btnAtras = new();
        private Button[] pasos = Array.Empty<Button>();
        private string paginaActual = "Inicio";

        public bool VolverAlAcceso { get; private set; }

        public FrmMenu()
        {
            InitializeComponent();
        }

        public FrmMenu(Repositorio repositorio) : this()
        {
            repo = repositorio;

            MinimumSize = new System.Drawing.Size(1100, 780);

            lblUsuario.Text = repo.Autor + "\n" +
                (repo.EsAdministrador ? "Administrador" : "Operador");

            btnInicio.Click += (_, _) =>
                Abrir("Inicio", () => new FrmInicio(repo));

            btnEntrada.Click += (_, _) =>
                Abrir("Entrada de Café", () => new FrmEntradaCafe(repo));

            btnProduccion.Click += (_, _) =>
                Abrir("Producción de Café", () => new FrmProduccionCafe(repo));

            btnEmpaque.Click += (_, _) =>
                Abrir("Empaque de Café", () => new FrmEmpaque(repo));

            btnInventario.Click += (_, _) =>
                Abrir("Inventario", () => new FrmInventario(repo));

            btnPagos.Click += (_, _) =>
                Abrir("Pagos a trabajadores", () => new FrmPagos(repo));

            btnGastos.Click += (_, _) =>
                Abrir("Gastos", () => new FrmGastos(repo));

            btnReportes.Click += (_, _) =>
                Abrir("Reportes", () => new FrmReportes(repo));

            var btnCotizaciones = Estilo.Boton("Cotizaciones", (_, _) =>
                Abrir("Cotizaciones", () => new FrmCotizaciones(repo)));
            btnCotizaciones.BackColor = btnReportes.BackColor;
            btnCotizaciones.Size = btnReportes.Size;
            panelMenu.Controls.Add(btnCotizaciones);
            panelMenu.Controls.SetChildIndex(btnCotizaciones, panelMenu.Controls.GetChildIndex(btnReportes) + 1);
            var btnCosteo = Estilo.Boton("Costeo", (_, _) => Abrir("Costeo", () => new FrmCosteo(repo)));
            btnCosteo.BackColor = btnReportes.BackColor;
            btnCosteo.Size = btnReportes.Size;
            panelMenu.Controls.Add(btnCosteo);
            panelMenu.Controls.SetChildIndex(btnCosteo, panelMenu.Controls.GetChildIndex(btnCotizaciones) + 1);

            var btnFacturas = Estilo.Boton("Facturas", (_, _) => Abrir("Facturas", () => new FrmFacturas(repo)));
            btnFacturas.BackColor = btnReportes.BackColor;
            btnFacturas.Size = btnReportes.Size;
            panelMenu.Controls.Add(btnFacturas);
            panelMenu.Controls.SetChildIndex(btnFacturas, panelMenu.Controls.GetChildIndex(btnCotizaciones) + 1);

            btnHistorial.Click += (_, _) => Abrir("Historial", () => new FrmHistorial(repo));

            btnUsuarios.Click += (_, _) =>
                Abrir("Usuarios y respaldos", () => new FrmUsuarios(repo));

            // Las opciones financieras y de administración solo son visibles para el administrador.
            btnPagos.Visible = repo.EsAdministrador;
            btnGastos.Visible = repo.EsAdministrador;
            btnReportes.Visible = true;
            btnUsuarios.Visible = repo.EsAdministrador;

            btnCerrarSesion.Click += (_, _) =>
            {
                DialogResult respuesta = MessageBox.Show(
                    "¿Cerrar la sesión? Revisa que tus formularios estén guardados.",
                    "Cerrar sesión",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    VolverAlAcceso = true;
                    Close();
                }
            };

            ConfigurarSiguiente(btnCotizaciones, btnFacturas, btnCosteo);
            Abrir("Inicio", () => new FrmInicio(repo));
        }

        private void ConfigurarSiguiente(Button btnCotizaciones, Button btnFacturas, Button btnCosteo)
        {
            pasos = new[] { btnInicio, btnEntrada, btnProduccion, btnEmpaque,
                btnInventario, btnPagos, btnGastos, btnReportes, btnCotizaciones, btnFacturas, btnCosteo, btnUsuarios, btnHistorial };
            var pie = new Panel { Name = "pieNavegacion", Dock = DockStyle.Bottom, Height = 48,
                BackColor = panel1.BackColor };
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Text = "Siguiente →";
            btnSiguiente.Size = new System.Drawing.Size(142, 36);
            btnSiguiente.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            btnSiguiente.BackColor = System.Drawing.Color.FromArgb(112, 57, 25);
            btnSiguiente.ForeColor = System.Drawing.Color.White;
            btnSiguiente.FlatStyle = FlatStyle.Flat;
            btnSiguiente.FlatAppearance.BorderSize = 0;
            btnAtras.Name = "btnAtras";
            btnAtras.Text = "← Atrás";
            btnAtras.Size = btnSiguiente.Size;
            btnAtras.Anchor = btnSiguiente.Anchor;
            btnAtras.BackColor = btnSiguiente.BackColor;
            btnAtras.ForeColor = btnSiguiente.ForeColor;
            btnAtras.FlatStyle = FlatStyle.Flat;
            btnAtras.FlatAppearance.BorderSize = 0;
            void Posicionar()
            {
                btnSiguiente.Location = new System.Drawing.Point(
                    Math.Max(0, pie.ClientSize.Width - btnSiguiente.Width - 14), 6);
                btnAtras.Location = new System.Drawing.Point(
                    Math.Max(0, btnSiguiente.Left - btnAtras.Width - 8), 6);
            }
            pie.Resize += (_, _) => Posicionar();
            pie.Controls.Add(btnSiguiente);
            pie.Controls.Add(btnAtras);
            panel1.Controls.Add(pie);
            // El área de formularios ocupa el espacio restante, sin cubrir el botón.
            panel1.Controls.SetChildIndex(area, 0);
            Posicionar();
            btnSiguiente.Click += (_, _) => PasoSiguiente()?.PerformClick();
            btnAtras.Click += (_, _) => PasoAnterior()?.PerformClick();
        }

        private Button? PasoSiguiente()
        {
            int actual = Array.FindIndex(pasos, b => b.Text == paginaActual);
            return pasos.Skip(actual + 1).FirstOrDefault(b => repo.EsAdministrador ||
                (b != btnPagos && b != btnGastos && b != btnUsuarios));
        }

        private Button? PasoAnterior()
        {
            int actual = Array.FindIndex(pasos, b => b.Text == paginaActual);
            return pasos.Take(Math.Max(0, actual)).Reverse().FirstOrDefault(b => repo.EsAdministrador ||
                (b != btnPagos && b != btnGastos && b != btnUsuarios));
        }

        private void Abrir(string nombre, Func<Form> crear)
        {
            try { repo.ActualizarDesdeServidor(); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Actualizar datos", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            // Comprueba el permiso antes de abrir una sección administrativa.
            bool requiereAdministrador =
                nombre == "Pagos a trabajadores" ||
                nombre == "Gastos" ||
                nombre == "Usuarios y respaldos";

            if (requiereAdministrador && !repo.EsAdministrador)
            {
                MessageBox.Show(
                    "Solo el administrador puede acceder a esta sección.",
                    "Acceso restringido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Estilo.Intentar(() =>
            {
                if (!paginas.TryGetValue(nombre, out Form? formulario))
                {
                    formulario = crear();
                    formulario.TopLevel = false;
                    formulario.FormBorderStyle = FormBorderStyle.None;
                    formulario.Dock = DockStyle.Fill;

                    paginas.Add(nombre, formulario);
                }

                if (formulario is FrmProduccionCafe produccion &&
                    area.Controls.Count > 0 &&
                    area.Controls[0] is FrmEntradaCafe entradaVisible)
                {
                    var tabla = entradaVisible.Controls
                        .Find("Tabla", true)
                        .OfType<DataGridView>()
                        .FirstOrDefault();

                    if (tabla?.CurrentRow != null &&
                        tabla.Columns.Contains("Documento") &&
                        int.TryParse(
                            Convert.ToString(
                                tabla.CurrentRow.Cells["Documento"].Value),
                            out int documento))
                    {
                        produccion.UsarEntrada(documento);
                    }
                }

                // Prepara los datos antes de mostrar la página y repintar sus tablas.
                switch (formulario)
                {
                    case FrmHistorial historial:
                        historial.Refrescar();
                        break;

                    case FrmInicio f:
                        f.Refrescar();
                        break;

                    case FrmEntradaCafe f:
                        f.Refrescar();
                        break;

                    case FrmProduccionCafe f:
                        f.Refrescar();
                        break;

                    case FrmEmpaque f:
                        f.Refrescar();
                        break;

                    case FrmFacturas f:
                        f.Actualizar();
                        break;
                    case FrmInventario f:
                        f.Refrescar();
                        break;

                    case FrmPagos f:
                        f.Refrescar();
                        break;

                    case FrmGastos f:
                        f.Refrescar();
                        break;

                    case FrmReportes f:
                        f.Refrescar();
                        break;

                    case FrmUsuarios f:
                        f.Refrescar();
                        break;
                }

                if (formulario.Parent == area) return;

                var anterior = area.Controls.Count > 0 ? area.Controls[0] : null;
                panel1.SuspendLayout();
                area.SuspendLayout();
                try
                {
                    formulario.Hide();
                    formulario.Bounds = area.DisplayRectangle;
                    area.Controls.Add(formulario);
                    formulario.BringToFront();
                    formulario.Show();
                    if (anterior != null)
                    {
                        anterior.Hide();
                        area.Controls.Remove(anterior);
                    }

                    titulo.Text = nombre == "Gastos" ? "Costos" : nombre == "Facturas" ? "Facturas / Salida de bolsas" : nombre;
                    paginaActual = nombre;
                    btnSiguiente.Visible = formulario is not FrmInicio && PasoSiguiente() != null;
                    btnAtras.Visible = PasoAnterior() != null;
                }
                finally
                {
                    area.ResumeLayout(true);
                    panel1.ResumeLayout(true);
                }
            });
        }

        internal bool TieneDatosPendientes => paginas.Values.Any(CambiosPendientes.HayCambios);

        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_EX_COMPOSITED = 0x02000000;
                var parametros = base.CreateParams;
                // Compone el menú y los controles hijos en el mismo repintado.
                parametros.ExStyle |= WS_EX_COMPOSITED;
                return parametros;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // Las tarjetas transparentes de Inicio necesitan repintarse junto con su fondo.
            if (WindowState != FormWindowState.Minimized)
                Invalidate(invalidateChildren: true);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel && !CambiosPendientes.ConfirmarCierre(this, paginas.Values))
            {
                e.Cancel = true;
                VolverAlAcceso = false;
            }
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            foreach (Form formulario in paginas.Values)
            {
                formulario.Dispose();
            }

            base.OnFormClosed(e);
        }

        protected override bool ProcessCmdKey(
            ref Message msg,
            Keys keyData)
        {
            if (NavegacionTeclado.IntentarMover(this, keyData))
            {
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
