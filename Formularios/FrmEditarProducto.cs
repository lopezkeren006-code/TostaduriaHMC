using System;
using System.Windows.Forms;

namespace Tostaduria
{
    public partial class FrmEditarProducto : Form
    {
        public string CodigoProducto => txtCodigo.Text.Trim();
        public string NombreProducto => txtNombre.Text.Trim();

        public FrmEditarProducto()
        {
            InitializeComponent();
        }

        public FrmEditarProducto(string codigo, string nombre) : this()
        {
            Text = "Modificar producto";
            txtCodigo.Text = codigo;
            txtCodigo.ReadOnly = true;
            txtCodigo.TabStop = false;
            txtNombre.Text = nombre;
            ActiveControl = txtNombre;
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                CatalogoProductos.ValidarCodigo(CodigoProducto);
                CatalogoProductos.ValidarNombre(NombreProducto);
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Revise los datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (CodigoProducto.Length == 0) txtCodigo.Focus();
                else txtNombre.Focus();
            }
        }
    }
}
