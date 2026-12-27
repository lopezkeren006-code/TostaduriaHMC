using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
namespace Tostaduria
{
    public partial class FrmPagos : Form
    {
        public FrmPagos() { InitializeComponent(); }
        public FrmPagos(Repositorio repositorio) : this()
        {
            repo = repositorio;
            ConfigurarComportamiento();
            ValidacionFormulario.Inicializar(this);
            var refrescarPantalla = Refrescar;
            Refrescar = () => { repo.ActualizarDesdeServidor(); refrescarPantalla(); };
        }
        private Repositorio repo = null!;
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Action Refrescar { get; private set; } = () => { };
        private Button Accion(string texto, Action evento)
        {
            Button boton = Descendientes(this).OfType<Button>().Single(b => b.Text == texto);
            boton.Click += (_, _) => Estilo.Intentar(() => { if (ValidacionFormulario.Comprobar(this, texto)) evento(); });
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
        private void Datos(object datos)
        {
            Tabla.DataSource = null; Tabla.Columns.Clear(); Tabla.DataSource = datos;
            Tabla.ColumnHeadersHeight = 42;
            foreach (DataGridViewColumn c in Tabla.Columns)
            {
                c.HeaderText = c.Name.Replace("_", " ").Replace("Merma porcentaje", "Merma %").Replace("Numero", "No.");
                c.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                if (c.ValueType == typeof(decimal)) c.DefaultCellStyle.Format = Estilo.FormatoDecimal(c.Name);
                if (c.Name is "Trabajador" or "Presentacion" or "Descripcion") c.FillWeight = 160;
            }
        }
        private void Exportar() => Exportacion.Guardar(Tabla);
        private void ActualizarLotes(ComboBox c)
        {
            if (!c.Enabled) return;
            string texto = c.Text; c.Items.Clear();
            c.Items.AddRange(repo.Datos.Entradas.Select(x => x.Lote).Distinct().OrderBy(x => x).Cast<object>().ToArray());
            c.Text = texto;
        }
        private static string Lote(ComboBox c) => c.Text.Trim().ToUpperInvariant();
        private static void Bloquear(IEnumerable<Control> controles, bool bloqueado)
        {
            foreach (Control c in controles) c.Enabled = !bloqueado;
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (NavegacionTeclado.IntentarMover(this, keyData, navegarCaptura: true)) return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void ConfigurarComportamiento()
        {

        var p=this;var trabajador=this.trabajador;var inicio=this.inicio;var fin=this.fin;var dias=this.dias;var tarifa=this.tarifa;var total=this.total;var nota=this.nota;bool guardado=false;

        var menuTrabajadores = new ContextMenuStrip();
        trabajador.ContextMenuStrip = menuTrabajadores;
        bool buscandoTrabajador = false;
        void AbrirTrabajadores()
        {
            if (!trabajador.Enabled || buscandoTrabajador) return;
            buscandoTrabajador = true;
            try
            {
                using var selector = new FrmBuscarTrabajador(repo, trabajador.Text);
                if (selector.ShowDialog(this) == DialogResult.OK)
                    trabajador.Text = selector.NombreSeleccionado;
            }
            catch (Exception ex) { Estilo.Mostrar(ex.Message); }
            finally { buscandoTrabajador = false; }
        }
        menuTrabajadores.Items.Add("Trabajadores");
        menuTrabajadores.Opening += (_, e) =>
        {
            e.Cancel = true;
            if (trabajador.Enabled && !buscandoTrabajador)
                BeginInvoke(new Action(AbrirTrabajadores));
        };
        trabajador.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.F2) return;
            e.SuppressKeyPress = true;
            AbrirTrabajadores();
        };
        var ayuda = new ToolTip();
        ayuda.SetToolTip(trabajador, "Escriba el nombre o presione F2 para buscar en el catálogo.");
        ayuda.SetToolTip(dias, "Cuenta los días de lunes a sábado del período, incluidas ambas fechas. Ajuste el valor si hubo faltas o descansos.");
        Disposed += (_, _) =>
        {
            menuTrabajadores.Dispose();
            ayuda.Dispose();
        };

        void Calcular(){total.Text=Estilo.Dinero(dias.Value*tarifa.Value);}
        void AjustarPeriodo()
        {
            fin.MinDate = inicio.Value.Date;
            if (fin.Value.Date < inicio.Value.Date) fin.Value = inicio.Value.Date;
            int diasDelPeriodo = (fin.Value.Date - inicio.Value.Date).Days + 1;
            int diasSinDomingos = diasDelPeriodo - diasDelPeriodo / 7;
            int primerDomingo = (7 - (int)inicio.Value.DayOfWeek) % 7;
            if (primerDomingo < diasDelPeriodo % 7)
                diasSinDomingos--;
            dias.Maximum = Math.Min(15, diasSinDomingos);
            if (!guardado && !string.IsNullOrWhiteSpace(trabajador.Text))
                dias.Value = dias.Maximum;
            Calcular();
        }
        fin.Value = inicio.Value.Date.AddDays(14);
        
        inicio.ValueChanged += (_, _) =>
        {
            if (inicio.Value.Date < fin.MinDate) fin.MinDate = inicio.Value.Date;
            fin.Value = inicio.Value.Date.AddDays(Math.Min(14, (fin.MaxDate.Date - inicio.Value.Date).Days));
            AjustarPeriodo();
        };
        fin.ValueChanged += (_, _) => AjustarPeriodo();
        trabajador.TextChanged += (_, _) =>
        {
            if (dias.Value == 0 && !string.IsNullOrWhiteSpace(trabajador.Text))
                AjustarPeriodo();
        };
        dias.ValueChanged += (_, _) => Calcular();
        tarifa.ValueChanged += (_, _) => Calcular();
        AjustarPeriodo();

        bool ConfirmarPago(string nombre, DateTime desde, DateTime hasta, decimal monto)
        {
            string mensaje = $"¿Confirma que este pago ya fue realizado?\n\n" +
                $"Trabajador: {nombre}\nPeríodo: {desde:d} al {hasta:d}\nMonto: {Estilo.Dinero(monto)}";
            return MessageBox.Show(this, mensaje, "Confirmar pago", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        var guardar = p.Accion("GUARDAR", () =>
        {
            if (guardado) return;
            if (!ConfirmarPago(trabajador.Text.Trim(), inicio.Value, fin.Value, dias.Value * tarifa.Value))
                return;
            repo.RegistrarPago(trabajador.Text, inicio.Value, (int)dias.Value, tarifa.Value, pagado: true, nota.Text, fin.Value);
            guardado = true;
            p.Refrescar();
            Estilo.Mostrar("Pago registrado como pagado.");
        });
        p.Accion("NUEVO / LIMPIAR",()=>{ if (!CambiosPendientes.Confirmar(this, "limpiar el formulario")) return;guardado=false;trabajador.Clear();nota.Clear();dias.Value=tarifa.Value=0;inicio.Value=DateTime.Today;fin.Value=inicio.Value.Date.AddDays(14);AjustarPeriodo();p.Refrescar();});
        p.Accion("EXPORTAR CSV", p.Exportar);
        EliminacionRegistros.Enlazar(this, repo, eliminar, Tabla, "Numero", "el pago",
            id => repo.EliminarPago(Convert.ToInt32(id)), () => Refrescar());
        p.Refrescar=()=>{guardar.Enabled=!guardado;Bloquear(new Control[]{trabajador,inicio,fin,dias,tarifa,nota},guardado);p.Datos(repo.Datos.Pagos.OrderByDescending(x=>x.Numero).Select(x=>new{x.Numero,x.Trabajador,Inicio=x.Inicio.ToShortDateString(),Fin=x.Fin.ToShortDateString(),x.Dias,Pago_diario=x.Tarifa,x.Total,Estado=x.Pagado?"Pagado":"Pendiente",Fecha_pago=x.FechaPago?.ToShortDateString()??""}).ToList());p.Resumen.Text="Pendiente: "+Estilo.Dinero(repo.Datos.Pagos.Where(x=>!x.Pagado).Sum(x=>x.Total))+"   |   Pagado: "+Estilo.Dinero(repo.Datos.Pagos.Where(x=>x.Pagado).Sum(x=>x.Total));};
    

        CambiosPendientes.Registrar(this, () => !guardado && (trabajador.TextLength > 0 || nota.TextLength > 0 || dias.Value != 0 || tarifa.Value != 0 || inicio.Value.Date != DateTime.Today || fin.Value.Date != inicio.Value.Date.AddDays(14)));

        }
    }
}
