namespace Tostaduria
{
    partial class FrmMenu
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenu));
            panel1 = new Panel();
            area = new Panel();
            titulo = new Label();
            panelMenu = new FlowLayoutPanel();
            picLogo = new PictureBox();
            label2 = new Label();
            btnInicio = new Button();
            btnEntrada = new Button();
            btnProduccion = new Button();
            btnEmpaque = new Button();
            btnInventario = new Button();
            btnPagos = new Button();
            btnGastos = new Button();
            btnReportes = new Button();
            btnUsuarios = new Button();
            btnHistorial = new Button();
            btnCerrarSesion = new Button();
            lblUsuario = new Label();
            panel1.SuspendLayout();
            panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(245, 242, 238);
            panel1.Controls.Add(area);
            panel1.Controls.Add(titulo);
            panel1.Dock = DockStyle.Fill;
            panel1.ForeColor = Color.FromArgb(0, 0, 0);
            panel1.Location = new Point(200, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(994, 821);
            panel1.TabIndex = 0;
            // 
            // area
            // 
            area.BackColor = Color.FromArgb(245, 242, 238);
            area.Dock = DockStyle.Fill;
            area.ForeColor = Color.FromArgb(0, 0, 0);
            area.Location = new Point(0, 83);
            area.Name = "area";
            area.Size = new Size(994, 738);
            area.TabIndex = 0;
            // 
            // titulo
            // 
            titulo.BackColor = Color.FromArgb(112, 57, 25);
            titulo.Dock = DockStyle.Top;
            titulo.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titulo.ForeColor = Color.FromArgb(255, 255, 255);
            titulo.Location = new Point(0, 0);
            titulo.Name = "titulo";
            titulo.Size = new Size(994, 83);
            titulo.TabIndex = 1;
            titulo.Text = "Tostaduría de Café";
            titulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelMenu
            // 
            panelMenu.AutoScroll = true;
            panelMenu.BackColor = Color.FromArgb(90, 43, 18);
            panelMenu.Controls.Add(picLogo);
            panelMenu.Controls.Add(label2);
            panelMenu.Controls.Add(btnInicio);
            panelMenu.Controls.Add(btnEntrada);
            panelMenu.Controls.Add(btnProduccion);
            panelMenu.Controls.Add(btnEmpaque);
            panelMenu.Controls.Add(btnInventario);
            panelMenu.Controls.Add(btnPagos);
            panelMenu.Controls.Add(btnGastos);
            panelMenu.Controls.Add(btnReportes);
            panelMenu.Controls.Add(btnUsuarios);
            panelMenu.Controls.Add(btnHistorial);
            panelMenu.Controls.Add(btnCerrarSesion);
            panelMenu.Controls.Add(lblUsuario);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.FlowDirection = FlowDirection.TopDown;
            panelMenu.ForeColor = Color.FromArgb(0, 0, 0);
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(200, 821);
            panelMenu.TabIndex = 1;
            panelMenu.WrapContents = false;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.FromArgb(90, 43, 18);
            picLogo.ForeColor = Color.FromArgb(0, 0, 0);
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(4, 10);
            picLogo.Margin = new Padding(4, 10, 4, 0);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(190, 90);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // label2
            // 
            label2.BackColor = Color.FromArgb(90, 43, 18);
            label2.ForeColor = Color.FromArgb(255, 255, 255);
            label2.Location = new Point(3, 100);
            label2.Name = "label2";
            label2.Size = new Size(194, 42);
            label2.TabIndex = 1;
            label2.Text = "TOSTADURÍA DE CAFÉ";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnInicio
            // 
            btnInicio.AutoSize = true;
            btnInicio.BackColor = Color.FromArgb(90, 43, 18);
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.ForeColor = Color.FromArgb(255, 255, 255);
            btnInicio.Location = new Point(6, 148);
            btnInicio.Margin = new Padding(6);
            btnInicio.MinimumSize = new Size(110, 36);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(184, 42);
            btnInicio.TabIndex = 2;
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = false;
            // 
            // btnEntrada
            // 
            btnEntrada.AutoSize = true;
            btnEntrada.BackColor = Color.FromArgb(90, 43, 18);
            btnEntrada.FlatAppearance.BorderSize = 0;
            btnEntrada.FlatStyle = FlatStyle.Flat;
            btnEntrada.ForeColor = Color.FromArgb(255, 255, 255);
            btnEntrada.Location = new Point(6, 202);
            btnEntrada.Margin = new Padding(6);
            btnEntrada.MinimumSize = new Size(110, 36);
            btnEntrada.Name = "btnEntrada";
            btnEntrada.Size = new Size(184, 42);
            btnEntrada.TabIndex = 3;
            btnEntrada.Text = "Entrada de Café";
            btnEntrada.UseVisualStyleBackColor = false;
            // 
            // btnProduccion
            // 
            btnProduccion.AutoSize = true;
            btnProduccion.BackColor = Color.FromArgb(90, 43, 18);
            btnProduccion.FlatAppearance.BorderSize = 0;
            btnProduccion.FlatStyle = FlatStyle.Flat;
            btnProduccion.ForeColor = Color.FromArgb(255, 255, 255);
            btnProduccion.Location = new Point(6, 256);
            btnProduccion.Margin = new Padding(6);
            btnProduccion.MinimumSize = new Size(110, 36);
            btnProduccion.Name = "btnProduccion";
            btnProduccion.Size = new Size(184, 42);
            btnProduccion.TabIndex = 4;
            btnProduccion.Text = "Producción de Café";
            btnProduccion.UseVisualStyleBackColor = false;
            // 
            // btnEmpaque
            // 
            btnEmpaque.AutoSize = true;
            btnEmpaque.BackColor = Color.FromArgb(90, 43, 18);
            btnEmpaque.FlatAppearance.BorderSize = 0;
            btnEmpaque.FlatStyle = FlatStyle.Flat;
            btnEmpaque.ForeColor = Color.FromArgb(255, 255, 255);
            btnEmpaque.Location = new Point(6, 310);
            btnEmpaque.Margin = new Padding(6);
            btnEmpaque.MinimumSize = new Size(110, 36);
            btnEmpaque.Name = "btnEmpaque";
            btnEmpaque.Size = new Size(184, 42);
            btnEmpaque.TabIndex = 5;
            btnEmpaque.Text = "Empaque de Café";
            btnEmpaque.UseVisualStyleBackColor = false;
            // 
            // btnInventario
            // 
            btnInventario.AutoSize = true;
            btnInventario.BackColor = Color.FromArgb(90, 43, 18);
            btnInventario.FlatAppearance.BorderSize = 0;
            btnInventario.FlatStyle = FlatStyle.Flat;
            btnInventario.ForeColor = Color.FromArgb(255, 255, 255);
            btnInventario.Location = new Point(6, 364);
            btnInventario.Margin = new Padding(6);
            btnInventario.MinimumSize = new Size(110, 36);
            btnInventario.Name = "btnInventario";
            btnInventario.Size = new Size(184, 42);
            btnInventario.TabIndex = 6;
            btnInventario.Text = "Inventario";
            btnInventario.UseVisualStyleBackColor = false;
            // 
            // btnPagos
            // 
            btnPagos.AutoSize = true;
            btnPagos.BackColor = Color.FromArgb(90, 43, 18);
            btnPagos.FlatAppearance.BorderSize = 0;
            btnPagos.FlatStyle = FlatStyle.Flat;
            btnPagos.ForeColor = Color.FromArgb(255, 255, 255);
            btnPagos.Location = new Point(6, 418);
            btnPagos.Margin = new Padding(6);
            btnPagos.MinimumSize = new Size(110, 36);
            btnPagos.Name = "btnPagos";
            btnPagos.Size = new Size(184, 42);
            btnPagos.TabIndex = 7;
            btnPagos.Text = "Pagos a trabajadores";
            btnPagos.UseVisualStyleBackColor = false;
            // 
            // btnGastos
            // 
            btnGastos.AutoSize = true;
            btnGastos.BackColor = Color.FromArgb(90, 43, 18);
            btnGastos.FlatAppearance.BorderSize = 0;
            btnGastos.FlatStyle = FlatStyle.Flat;
            btnGastos.ForeColor = Color.FromArgb(255, 255, 255);
            btnGastos.Location = new Point(6, 472);
            btnGastos.Margin = new Padding(6);
            btnGastos.MinimumSize = new Size(110, 36);
            btnGastos.Name = "btnGastos";
            btnGastos.Size = new Size(184, 42);
            btnGastos.TabIndex = 8;
            btnGastos.Text = "Costos";
            btnGastos.UseVisualStyleBackColor = false;
            // 
            // btnReportes
            // 
            btnReportes.AutoSize = true;
            btnReportes.BackColor = Color.FromArgb(90, 43, 18);
            btnReportes.FlatAppearance.BorderSize = 0;
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.ForeColor = Color.FromArgb(255, 255, 255);
            btnReportes.Location = new Point(6, 526);
            btnReportes.Margin = new Padding(6);
            btnReportes.MinimumSize = new Size(110, 36);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(184, 42);
            btnReportes.TabIndex = 9;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = false;
            // 
            // btnUsuarios
            // 
            btnUsuarios.AutoSize = true;
            btnUsuarios.BackColor = Color.FromArgb(90, 43, 18);
            btnUsuarios.FlatAppearance.BorderSize = 0;
            btnUsuarios.FlatStyle = FlatStyle.Flat;
            btnUsuarios.ForeColor = Color.FromArgb(255, 255, 255);
            btnUsuarios.Location = new Point(6, 580);
            btnUsuarios.Margin = new Padding(6);
            btnUsuarios.MinimumSize = new Size(110, 36);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Size = new Size(184, 42);
            btnUsuarios.TabIndex = 10;
            btnUsuarios.Text = "Usuarios y respaldos";
            btnUsuarios.UseVisualStyleBackColor = false;
            // 
            // btnHistorial
            // 
            btnHistorial.BackColor = Color.FromArgb(90, 43, 18);
            btnHistorial.FlatAppearance.BorderSize = 0;
            btnHistorial.FlatStyle = FlatStyle.Flat;
            btnHistorial.Font = new Font("Segoe UI", 10F);
            btnHistorial.ForeColor = Color.White;
            btnHistorial.Location = new Point(6, 634);
            btnHistorial.Margin = new Padding(6);
            btnHistorial.Name = "btnHistorial";
            btnHistorial.Size = new Size(184, 42);
            btnHistorial.TabIndex = 11;
            btnHistorial.Text = "Historial";
            btnHistorial.UseVisualStyleBackColor = false;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.AutoSize = true;
            btnCerrarSesion.BackColor = Color.FromArgb(112, 57, 25);
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.ForeColor = Color.FromArgb(255, 255, 255);
            btnCerrarSesion.Location = new Point(6, 688);
            btnCerrarSesion.Margin = new Padding(6);
            btnCerrarSesion.MinimumSize = new Size(110, 36);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(184, 36);
            btnCerrarSesion.TabIndex = 12;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = false;
            // 
            // lblUsuario
            // 
            lblUsuario.BackColor = Color.FromArgb(90, 43, 18);
            lblUsuario.ForeColor = Color.FromArgb(255, 228, 196);
            lblUsuario.Location = new Point(3, 730);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(190, 60);
            lblUsuario.TabIndex = 13;
            lblUsuario.Text = "Usuario";
            lblUsuario.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmMenu
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 242, 238);
            ClientSize = new Size(1194, 821);
            Controls.Add(panel1);
            Controls.Add(panelMenu);
            Font = new Font("Segoe UI", 10F);
            Name = "FrmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Tostaduría de Café";
            panel1.ResumeLayout(false);
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }
        private Panel panel1;
        private Panel area;
        private Label titulo;
        private FlowLayoutPanel panelMenu;
        private PictureBox picLogo;
        private Label label2;
        private Button btnInicio;
        private Button btnEntrada;
        private Button btnProduccion;
        private Button btnEmpaque;
        private Button btnInventario;
        private Button btnPagos;
        private Button btnGastos;
        private Button btnReportes;
        private Button btnUsuarios;
        private Button btnHistorial;
        private Button btnCerrarSesion;
        private Label lblUsuario;
    }
}
