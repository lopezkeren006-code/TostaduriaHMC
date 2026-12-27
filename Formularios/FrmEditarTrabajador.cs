namespace Tostaduria;

public partial class FrmEditarTrabajador : Form
{
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Action<string>? Guardar { get; set; }
    public string NombreTrabajador => txtNombre.Text.Trim();

    public FrmEditarTrabajador() { InitializeComponent(); }

    public FrmEditarTrabajador(string nombre, bool modificar) : this()
    {
        txtNombre.Text = nombre;
        Text = modificar ? "Modificar trabajador" : "Agregar trabajador";
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        try
        {
            string nombre = CatalogoTrabajadores.ValidarNombre(NombreTrabajador);
            if (Guardar == null) throw new InvalidOperationException("No se configuró el guardado del trabajador.");
            Guardar(nombre);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Revise los datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtNombre.Focus();
        }
    }
}
