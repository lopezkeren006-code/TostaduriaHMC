namespace Tostaduria
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblUsuario = new Label();
            lblClave = new Label();
            lblAyuda = new Label();
            txtUsuario = new TextBox();
            txtClave = new TextBox();
            btnIngresar = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = Color.FromArgb(112, 57, 25);
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Font = new Font("Arial", 23F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(540, 86);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Iniciar sesión";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(60, 133);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(56, 19);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuario";
            // 
            // lblClave
            // 
            lblClave.AutoSize = true;
            lblClave.Location = new Point(60, 185);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(79, 19);
            lblClave.TabIndex = 2;
            lblClave.Text = "Contraseña";
            // 
            // lblAyuda
            // 
            lblAyuda.Location = new Point(60, 237);
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Size = new Size(420, 44);
            lblAyuda.TabIndex = 3;
            lblAyuda.Text = "Ingresa con tu usuario registrado.";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(200, 130);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(270, 25);
            txtUsuario.TabIndex = 0;
            // 
            // txtClave
            // 
            txtClave.Location = new Point(200, 182);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(270, 25);
            txtClave.TabIndex = 1;
            txtClave.UseSystemPasswordChar = true;
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.FromArgb(112, 57, 25);
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Location = new Point(200, 300);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(160, 40);
            btnIngresar.TabIndex = 2;
            btnIngresar.Text = "INGRESAR";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(90, 43, 18);
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(366, 300);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(110, 40);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // FrmLogin
            // 
            AcceptButton = btnIngresar;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 242, 238);
            CancelButton = btnSalir;
            ClientSize = new Size(540, 400);
            Controls.Add(lblTitulo);
            Controls.Add(lblUsuario);
            Controls.Add(lblClave);
            Controls.Add(txtUsuario);
            Controls.Add(txtClave);
            Controls.Add(lblAyuda);
            Controls.Add(btnIngresar);
            Controls.Add(btnSalir);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tostaduría de Café · Acceso";
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblTitulo;
        private Label lblUsuario;
        private Label lblClave;
        private Label lblAyuda;
        private TextBox txtUsuario;
        private TextBox txtClave;
        private Button btnIngresar;
        private Button btnSalir;
    }
}