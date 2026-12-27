using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
namespace Tostaduria
{
    public partial class FrmEntradaCafe : Form
    {
        public FrmEntradaCafe() { InitializeComponent(); }
        public FrmEntradaCafe(Repositorio repositorio) : this()
        {
            repo = repositorio;
            ConfigurarComportamiento();
            ValidacionFormulario.Inicializar(this);
            SelectorLotes.Enlazar(this, lote, repo);

            SelectorProveedores.Enlazar(this, proveedor, repo);
            SelectorProveedores.Enlazar(this, entradaDestino, repo, destinosEntrada: true);
            entradaDestino.Text = DestinoInicial();
            var refrescarPantalla = Refrescar;
            Refrescar = () => { repo.ActualizarDesdeServidor(); refrescarPantalla(); };
        }
        private Repositorio repo = null!;
        private string DestinoInicial() => repo.Datos.DestinosEntrada.Contains("Tostaduría")
            ? "Tostaduría" : repo.DestinosEntradaDisponibles.FirstOrDefault() ?? "";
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
            c.Items.AddRange(repo.LotesDisponibles.Cast<object>().ToArray());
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

        var p=this;var numero=this.numero;var fecha=this.fecha;var tipo=this.tipo;var lote=this.lote;var proveedor=this.proveedor;var lbs=this.lbs;var nota=this.nota;
        
        Control[] controles={fecha,tipo,lote,proveedor,lbs,nota,entradaDestino};bool guardado=false;
        var buscar = new TextBox
        {
            Name = "buscarEntrada",
            Width = 330,
            Height = 32,
            Margin = new Padding(8, 6, 3, 3),
            Font = Tabla.Font,
            PlaceholderText = "Buscar documento, fecha, tipo, lote o proveedor..."
        };
        acciones.Controls.Add(buscar);
        void CargarTabla()
        {
            string consulta = buscar.Text.Trim();
            var entradas = repo.Datos.Entradas.OrderByDescending(x => x.Numero)
                .Where(x => consulta.Length == 0
                    || Repositorio.Numero(x.Numero).Contains(consulta, StringComparison.OrdinalIgnoreCase)
                    || x.Fecha.ToShortDateString().Contains(consulta, StringComparison.OrdinalIgnoreCase)
                    || x.Fecha.ToString("yyyy-MM-dd").Contains(consulta, StringComparison.OrdinalIgnoreCase)
                    || x.Tipo.Contains(consulta, StringComparison.OrdinalIgnoreCase)
                    || x.Lote.Contains(consulta, StringComparison.OrdinalIgnoreCase)
                    || x.Proveedor.Contains(consulta, StringComparison.OrdinalIgnoreCase))
                .Select(x => new { Documento = Repositorio.Numero(x.Numero), Fecha = x.Fecha.ToShortDateString(), x.Tipo, x.Lote, Entrada = x.EntradaDestino, x.Proveedor, Libras = x.Libras })
                .ToList();
            p.Datos(entradas);
            p.Tabla.ClearSelection();
            p.Tabla.CurrentCell = null;
            eliminar.Enabled = false;
        }
        buscar.TextChanged += (_, _) => CargarTabla();
        var guardar=p.Accion("GUARDAR",()=>{if(guardado)return;var e=repo.RegistrarEntrada(fecha.Value,tipo.Text,Lote(lote),proveedor.Text,lbs.Value,nota.Text,"",entradaDestino.Text);numero.Text=Repositorio.Numero(e.Numero);guardado=true;Bloquear(controles,true);p.Refrescar();Estilo.Mostrar("Entrada guardada. Pulsa Nuevo / Limpiar para otra entrada.");});
        p.Accion("NUEVO / LIMPIAR",()=>{ if (!CambiosPendientes.Confirmar(this, "limpiar el formulario")) return;guardado=false;Bloquear(controles,false);fecha.Value=DateTime.Today;lote.Text=proveedor.Text=nota.Text="";entradaDestino.Text=DestinoInicial();lbs.Value=0;numero.Text=Repositorio.Numero(repo.ProximaEntrada);guardar.Enabled=true;});
        p.Accion("ELIMINAR", () =>
        {
            if (Tabla.SelectedRows.Count != 1) throw new Exception("Seleccione la entrada que desea eliminar en la tabla.");
            int documento = Convert.ToInt32(Tabla.SelectedRows[0].Cells["Documento"].Value);
            if (MessageBox.Show(this, $"¿Eliminar la entrada {Repositorio.Numero(documento)}? Se actualizará el inventario de café oro.",
                "Eliminar entrada", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            repo.EliminarEntrada(documento);
            if (guardado && numero.Text == Repositorio.Numero(documento)) button2.PerformClick();
            p.Refrescar();
            Estilo.Mostrar("Entrada eliminada. El inventario se actualizó.");
        });
        Tabla.SelectionChanged += (_, _) => eliminar.Enabled = repo.EsAdministrador && Tabla.SelectedRows.Count == 1;
        p.Refrescar=()=>{ActualizarLotes(lote);if(!guardado)numero.Text=Repositorio.Numero(repo.ProximaEntrada);guardar.Enabled=!guardado;CargarTabla();p.Resumen.Text="";};
    

        CambiosPendientes.Registrar(this, () => !guardado && (lbs.Value != 0 || proveedor.TextLength > 0 || nota.TextLength > 0 || lote.Text.Length > 0 || fecha.Value.Date != DateTime.Today));

        }
    }
}
