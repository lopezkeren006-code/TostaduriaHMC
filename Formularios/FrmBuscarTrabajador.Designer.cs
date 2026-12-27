namespace Tostaduria;

partial class FrmBuscarTrabajador
{
    private System.ComponentModel.IContainer components = null;
    private DataGridView dgv;
    private DataGridViewTextBoxColumn Nombre;
    private FlowLayoutPanel panelAcciones;
    private Button btnAgregar;
    private Button btnModificar;
    private Button btnEliminar;
    private Button btnCerrar;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        dgv = new DataGridView();
        Nombre = new DataGridViewTextBoxColumn();
        panelAcciones = new FlowLayoutPanel();
        btnAgregar = new Button();
        btnModificar = new Button();
        btnEliminar = new Button();
        btnCerrar = new Button();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        panelAcciones.SuspendLayout();
        SuspendLayout();
        // dgv
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AutoGenerateColumns = false;
        dgv.Columns.AddRange(new DataGridViewColumn[] { Nombre });
        dgv.Dock = DockStyle.Fill;
        dgv.Location = new Point(0, 0);
        dgv.MultiSelect = false;
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(540, 342);
        dgv.TabIndex = 0;
        // Nombre
        Nombre.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        Nombre.DataPropertyName = "Nombre";
        Nombre.HeaderText = "Trabajador";
        Nombre.Name = "Nombre";
        Nombre.ReadOnly = true;
        // panelAcciones
        panelAcciones.Controls.Add(btnAgregar);
        panelAcciones.Controls.Add(btnModificar);
        panelAcciones.Controls.Add(btnEliminar);
        panelAcciones.Controls.Add(btnCerrar);
        panelAcciones.Dock = DockStyle.Bottom;
        panelAcciones.Location = new Point(0, 342);
        panelAcciones.Name = "panelAcciones";
        panelAcciones.Padding = new Padding(3, 4, 0, 0);
        panelAcciones.Size = new Size(540, 38);
        panelAcciones.TabIndex = 1;
        panelAcciones.WrapContents = false;
        // btnAgregar
        btnAgregar.Location = new Point(6, 7);
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Size = new Size(78, 25);
        btnAgregar.TabIndex = 0;
        btnAgregar.Text = "AGREGAR";
        btnAgregar.UseVisualStyleBackColor = true;
        // btnModificar
        btnModificar.Location = new Point(90, 7);
        btnModificar.Name = "btnModificar";
        btnModificar.Size = new Size(88, 25);
        btnModificar.TabIndex = 1;
        btnModificar.Text = "MODIFICAR";
        btnModificar.UseVisualStyleBackColor = true;
        // btnEliminar
        btnEliminar.Location = new Point(184, 7);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(78, 25);
        btnEliminar.TabIndex = 2;
        btnEliminar.Text = "ELIMINAR";
        btnEliminar.UseVisualStyleBackColor = true;
        // btnCerrar
        btnCerrar.DialogResult = DialogResult.Cancel;
        btnCerrar.Location = new Point(268, 7);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(78, 25);
        btnCerrar.TabIndex = 3;
        btnCerrar.Text = "CERRAR";
        btnCerrar.UseVisualStyleBackColor = true;
        // FrmBuscarTrabajador
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCerrar;
        ClientSize = new Size(540, 380);
        Controls.Add(dgv);
        Controls.Add(panelAcciones);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(400, 280);
        Name = "FrmBuscarTrabajador";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Trabajadores · Enter, doble clic o clic derecho para elegir";
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        panelAcciones.ResumeLayout(false);
        ResumeLayout(false);
    }
}
