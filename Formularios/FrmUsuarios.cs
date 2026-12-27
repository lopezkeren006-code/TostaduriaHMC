using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
namespace Tostaduria
{
    public partial class FrmUsuarios : Form
    {
        public FrmUsuarios() { InitializeComponent(); }
        public FrmUsuarios(Repositorio repositorio) : this()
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
            if (NavegacionTeclado.IntentarMover(this, keyData)) return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void ConfigurarComportamiento()
        {

        var p=this;var nombre=this.nombre;var clave=this.clave;clave.UseSystemPasswordChar=true;var rol=this.rol;
        p.Accion("CREAR USUARIO",()=>{repo.CrearUsuario(nombre.Text,clave.Text,rol.Text=="Administrador");nombre.Clear();clave.Clear();p.Refrescar();Estilo.Mostrar("Usuario creado.");});
        p.Accion("CREAR RESPALDO",()=>{using var d=new SaveFileDialog{Filter="Respaldo JSON|*.json",FileName="Respaldo-cafe-"+DateTime.Now.ToString("yyyyMMdd-HHmm")+".json"};if(d.ShowDialog()==DialogResult.OK){repo.Respaldar(d.FileName);Estilo.Mostrar("Respaldo guardado.");}});
        p.Accion("ABRIR DATOS",()=>System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe",Path.GetDirectoryName(repo.Ruta)!){UseShellExecute=true}));
        acciones.WrapContents = true;
        acciones.Height = 96;
        acciones.Controls.Add(Estilo.Boton("CAMBIAR CONTRASEÑA", (_, _) => Estilo.Intentar(() =>
        {
            if (Tabla.SelectedRows.Count != 1) throw new Exception("Seleccione el usuario en la tabla.");
            string usuario = Convert.ToString(Tabla.SelectedRows[0].Cells["Usuario"].Value)!;
            using var dialogo = new Form { Text = "Cambiar contraseña — " + usuario, Width = 410, Height = 240, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
            var nueva = new TextBox { UseSystemPasswordChar = true, Width = 340 };
            var confirmar = new TextBox { UseSystemPasswordChar = true, Width = 340 };
            var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(12) };
            panel.Controls.Add(new Label { Text = "Nueva contraseña (mínimo 8 caracteres)", AutoSize = true }); panel.Controls.Add(nueva);
            panel.Controls.Add(new Label { Text = "Repetir contraseña", AutoSize = true }); panel.Controls.Add(confirmar);
            var guardarClave = Estilo.Boton("GUARDAR CONTRASEÑA", (_, _) => Estilo.Intentar(() => {
                if (nueva.Text != confirmar.Text) throw new Exception("Las contraseñas no coinciden.");
                repo.CambiarClave(usuario, nueva.Text); dialogo.DialogResult = DialogResult.OK;
            }));
            panel.Controls.Add(guardarClave); dialogo.Controls.Add(panel); dialogo.AcceptButton = guardarClave;
            if (dialogo.ShowDialog(this) == DialogResult.OK) Estilo.Mostrar("Contraseña actualizada.");
        })));
        acciones.Controls.Add(Estilo.Boton("RESTAURAR RESPALDO", (_, _) => Estilo.Intentar(() =>
        {
            if (TopLevelControl is not FrmMenu menu) throw new Exception("Abra esta opción desde el menú principal.");
            if (menu.TieneDatosPendientes) throw new Exception("Guarde o descarte los datos pendientes de los formularios antes de restaurar.");
            using var abrir = new OpenFileDialog { Filter = "Respaldo JSON|*.json", Title = "Seleccionar respaldo para restaurar" };
            if (abrir.ShowDialog(this) != DialogResult.OK) return;
            string resumen = repo.ResumenRespaldo(abrir.FileName);
            if (MessageBox.Show(this, "Se reemplazarán los datos actuales por estos registros:\n\n" + resumen + "\n\nTambién se recuperan los usuarios y contraseñas del respaldo. El sistema se cerrará al finalizar.\nCierre el sistema en los demás equipos antes de continuar.\n\n¿Desea restaurar?", "Restaurar respaldo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            using var copia = new SaveFileDialog { Filter = "Respaldo JSON|*.json", Title = "Guardar copia de seguridad de los datos actuales", FileName = "Antes-de-restaurar-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".json", OverwritePrompt = true };
            if (copia.ShowDialog(this) != DialogResult.OK) return;
            repo.RestaurarRespaldo(abrir.FileName, copia.FileName);
            Estilo.Mostrar("Respaldo restaurado. Se conservó la copia de los datos anteriores. Abra nuevamente el sistema e ingrese con un usuario del respaldo.");
            menu.Close();
        })));
        EliminacionRegistros.Enlazar(this, repo, eliminar, Tabla, "Usuario", "el usuario",
            id => repo.EliminarUsuario(id), () => Refrescar());
        p.Refrescar=()=>{p.Datos(repo.Datos.Usuarios.Select(x=>new{Usuario=x.Nombre,Rol=x.Administrador?"Administrador":"Operador"}).ToList());p.Resumen.Text="Operador: café e inventario. Administrador: todos los módulos y respaldos.";};
    
        }
    }
}