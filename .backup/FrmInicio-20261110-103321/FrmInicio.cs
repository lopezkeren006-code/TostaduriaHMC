using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
namespace Tostaduria
{
    public partial class FrmInicio : Form
    {
        public FrmInicio() { InitializeComponent(); }
        public FrmInicio(Repositorio repositorio) : this()
        {
            repo = repositorio;
            ConfigurarComportamiento();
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
            boton.Click += (_, _) => Estilo.Intentar(evento);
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
            if (NavegacionTeclado.IntentarMover(this, keyData)) return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void ConfigurarComportamiento()
        {

        var p=this;
        var hg=this.hg;var stock=this.stock;var tostado=this.tostado;var bolsas=this.bolsas;
        
        p.Refrescar=()=>{var saldos=repo.Inventario();hg.Text=Estilo.Lb(saldos.Where(x=>x.Tipo=="HG").Sum(x=>x.Oro));stock.Text=Estilo.Lb(saldos.Where(x=>x.Tipo=="Stock").Sum(x=>x.Oro));tostado.Text=Estilo.Lb(saldos.Sum(x=>x.Tostado));bolsas.Text=saldos.Sum(x=>x.Bolsas).ToString();p.Datos(saldos.Select(x=>new{x.Lote,x.Tipo,Oro_lb=x.Oro,Tostado_lb=x.Tostado,Empacado_lb=x.Empacado,x.Bolsas}).ToList());};p.Accion("ACTUALIZAR",()=>p.Refrescar());
    
        }
    }
}