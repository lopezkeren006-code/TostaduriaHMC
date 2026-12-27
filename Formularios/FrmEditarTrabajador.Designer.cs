namespace Tostaduria;

partial class FrmEditarTrabajador
{
    private System.ComponentModel.IContainer components = null;
    private Label lblNombre;
    private TextBox txtNombre;
    private Button btnGuardar;
    private Button btnCancelar;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblNombre = new Label();
        txtNombre = new TextBox();
        btnGuardar = new Button();
        btnCancelar = new Button();
        SuspendLayout();
        // lblNombre
        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(16, 23);
        lblNombre.Name = "lblNombre";
        lblNombre.Text = "Nombre:";
        // txtNombre
        txtNombre.Location = new Point(90, 20);
        txtNombre.MaxLength = 200;
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(374, 23);
        txtNombre.TabIndex = 0;
        // btnGuardar
        btnGuardar.Location = new Point(278, 72);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(90, 28);
        btnGuardar.TabIndex = 1;
        btnGuardar.Text = "GUARDAR";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += btnGuardar_Click;
        // btnCancelar
        btnCancelar.DialogResult = DialogResult.Cancel;
        btnCancelar.Location = new Point(374, 72);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(90, 28);
        btnCancelar.TabIndex = 2;
        btnCancelar.Text = "CANCELAR";
        btnCancelar.UseVisualStyleBackColor = true;
        // FrmEditarTrabajador
        AcceptButton = btnGuardar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancelar;
        ClientSize = new Size(484, 120);
        Controls.Add(lblNombre);
        Controls.Add(txtNombre);
        Controls.Add(btnGuardar);
        Controls.Add(btnCancelar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmEditarTrabajador";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Agregar trabajador";
        ResumeLayout(false);
        PerformLayout();
    }
}
