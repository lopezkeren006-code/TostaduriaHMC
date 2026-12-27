using System;
using System.Windows.Forms;
namespace Tostaduria
{
    public partial class FrmLogin : Form
    {
        private Repositorio repo = null!;
        private bool inicial;
        public FrmLogin() { InitializeComponent(); }
        public FrmLogin(Repositorio repositorio) : this()
        {
            repo = repositorio;
            inicial = repo.Datos.Usuarios.Count == 0;
            lblTitulo.Text = inicial ? "Configurar administrador" : "Iniciar sesión";
            lblAyuda.Text = inicial ? "Crea tu usuario y una contraseña de al menos 8 caracteres." : "Ingresa con tu usuario registrado.";
            btnIngresar.Text = inicial ? "CREAR E INGRESAR" : "INGRESAR";
        }
        private void btnIngresar_Click(object? sender, EventArgs e)
        {
            if (repo == null) return;
            Estilo.Intentar(() =>
            {
                if (inicial) { repo.CrearUsuario(txtUsuario.Text, txtClave.Text, true); inicial = false; }
                if (!repo.Entrar(txtUsuario.Text, txtClave.Text))
                { txtClave.Clear(); throw new Exception("Usuario o contraseña incorrectos."); }
                DialogResult = DialogResult.OK;
                Close();
            });
        }
        private void btnSalir_Click(object? sender, EventArgs e)
        {
            // Un resultado distinto de OK termina el bucle de acceso en Program.
            DialogResult = DialogResult.Cancel;
            Close();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (NavegacionTeclado.IntentarMover(this, keyData)) return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}