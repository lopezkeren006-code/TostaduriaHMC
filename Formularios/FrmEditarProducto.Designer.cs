namespace Tostaduria
{
    partial class FrmEditarProducto
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblCodigo = new Label();
            lblNombre = new Label();
            txtCodigo = new TextBox();
            txtNombre = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // lblCodigo
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(16, 23);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Text = "Código:";
            // txtCodigo
            txtCodigo.Location = new Point(90, 20);
            txtCodigo.MaxLength = 10;
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(140, 23);
            txtCodigo.TabIndex = 0;
            // lblNombre
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(16, 66);
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre:";
            // txtNombre
            txtNombre.Location = new Point(90, 63);
            txtNombre.MaxLength = 100;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(374, 23);
            txtNombre.TabIndex = 1;
            // btnGuardar
            btnGuardar.Location = new Point(278, 110);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(90, 28);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // btnCancelar
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Location = new Point(374, 110);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(90, 28);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = true;
            // FrmEditarProducto
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(484, 158);
            Controls.Add(lblCodigo);
            Controls.Add(txtCodigo);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmEditarProducto";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Agregar producto";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
