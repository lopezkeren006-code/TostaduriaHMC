using System.Data;

namespace Tostaduria;

public partial class FrmBuscarTrabajador : Form
{
    private Repositorio? repo;
    private CatalogoTrabajadores? catalogo;
    public string NombreSeleccionado { get; private set; } = "";

    public FrmBuscarTrabajador()
    {
        InitializeComponent();
        ActualizarBotones();
    }

    public FrmBuscarTrabajador(Repositorio repositorio, string nombreActual) : this()
    {
        repo = repositorio;
        catalogo = new CatalogoTrabajadores(repo);
        btnAgregar.Click += (_, _) => Intentar(() => Editar(false));
        btnModificar.Click += (_, _) => Intentar(() => Editar(true));
        btnEliminar.Click += (_, _) => Intentar(Eliminar);
        dgv.SelectionChanged += (_, _) => ActualizarBotones();
        dgv.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Elegir(); };
        dgv.CellMouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0) return;
            dgv.CurrentCell = dgv.Rows[e.RowIndex].Cells["Nombre"];
            dgv.Rows[e.RowIndex].Selected = true;
            Elegir();
        };
        dgv.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            Elegir();
        };
        Cargar(nombreActual);
    }

    private void ActualizarBotones()
    {
        bool admin = repo?.EsAdministrador == true;
        btnAgregar.Enabled = admin;
        btnModificar.Enabled = admin && dgv.SelectedRows.Count == 1;
        btnEliminar.Enabled = admin && dgv.SelectedRows.Count == 1;
    }

    private void Intentar(Action accion)
    {
        try
        {
            if (repo?.EsAdministrador != true)
                throw new InvalidOperationException("Solo un administrador puede administrar trabajadores.");
            accion();
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Trabajadores", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private DataGridViewRow Seleccionada()
    {
        if (dgv.SelectedRows.Count != 1) throw new InvalidOperationException("Seleccione un trabajador.");
        return dgv.SelectedRows[0];
    }

    private void Elegir()
    {
        if (dgv.SelectedRows.Count != 1) return;
        NombreSeleccionado = Convert.ToString(dgv.SelectedRows[0].Cells["Nombre"].Value) ?? "";
        DialogResult = DialogResult.OK;
    }

    private void Cargar(string nombre = "")
    {
        dgv.DataSource = catalogo!.Listar();
        dgv.ClearSelection();
        dgv.CurrentCell = null;
        foreach (DataGridViewRow fila in dgv.Rows)
        {
            if (!string.Equals(Convert.ToString(fila.Cells["Nombre"].Value), nombre, StringComparison.OrdinalIgnoreCase)) continue;
            dgv.CurrentCell = fila.Cells["Nombre"];
            fila.Selected = true;
            break;
        }
        ActualizarBotones();
    }

    private void Editar(bool modificar)
    {
        var fila = modificar ? Seleccionada() : null;
        int? id = fila == null ? null : Convert.ToInt32(((DataRowView)fila.DataBoundItem).Row["Id"]);
        string nombre = fila == null ? "" : Convert.ToString(fila.Cells["Nombre"].Value) ?? "";
        using var editor = new FrmEditarTrabajador(nombre, modificar);
        editor.Guardar = nuevo =>
        {
            catalogo!.Guardar(id, nuevo);
        };
        if (editor.ShowDialog(this) == DialogResult.OK) RefrescarTrasCambio(editor.NombreTrabajador);
    }

    private void Eliminar()
    {
        var fila = Seleccionada();
        int id = Convert.ToInt32(((DataRowView)fila.DataBoundItem).Row["Id"]);
        string nombre = Convert.ToString(fila.Cells["Nombre"].Value) ?? "";
        if (MessageBox.Show(this, $"¿Desactivar a {nombre}?\n\nDejará de aparecer en la lista. Sus pagos anteriores no se modificarán ni se borrarán.",
            "Eliminar trabajador", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        catalogo!.Desactivar(id);
        RefrescarTrasCambio();
    }

    private void RefrescarTrasCambio(string nombre = "")
    {
        try { Cargar(nombre); }
        catch (Exception ex)
        {
            dgv.DataSource = null;
            ActualizarBotones();
            MessageBox.Show(this, "El cambio se guardó, pero no se pudo actualizar la lista. Cierre y vuelva a abrirla.\n\n" + ex.Message,
                "Trabajadores", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
