namespace Tostaduria
{
    partial class FrmBuscarProducto
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn Codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.FlowLayoutPanel panelAcciones;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgv = new DataGridView();
            Codigo = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            panelAcciones = new FlowLayoutPanel();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            panelAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // dgv
            // 
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AutoGenerateColumns = false;
            dgv.Columns.AddRange(new DataGridViewColumn[] { Codigo, Nombre });
            dgv.Dock = DockStyle.Fill;
            dgv.Location = new Point(0, 0);
            dgv.MultiSelect = false;
            dgv.Name = "dgv";
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.Size = new Size(684, 423);
            dgv.TabIndex = 0;
            // 
            // Codigo
            // 
            Codigo.DataPropertyName = "Codigo";
            Codigo.HeaderText = "Codigo";
            Codigo.Name = "Codigo";
            Codigo.ReadOnly = true;
            Codigo.Width = 90;
            // 
            // Nombre
            // 
            Nombre.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Nombre.DataPropertyName = "Nombre";
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            //
            // panelAcciones
            //
            panelAcciones.Controls.Add(btnAgregar);
            panelAcciones.Controls.Add(btnModificar);
            panelAcciones.Controls.Add(btnEliminar);
            panelAcciones.Dock = DockStyle.Bottom;
            panelAcciones.Location = new Point(0, 423);
            panelAcciones.Name = "panelAcciones";
            panelAcciones.Padding = new Padding(3, 4, 0, 0);
            panelAcciones.Size = new Size(684, 38);
            panelAcciones.TabIndex = 1;
            panelAcciones.WrapContents = false;
            //
            // btnAgregar
            //
            btnAgregar.Location = new Point(6, 7);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(78, 25);
            btnAgregar.TabIndex = 0;
            btnAgregar.Text = "AGREGAR";
            btnAgregar.UseVisualStyleBackColor = true;
            //
            // btnModificar
            //
            btnModificar.Location = new Point(90, 7);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(88, 25);
            btnModificar.TabIndex = 1;
            btnModificar.Text = "MODIFICAR";
            btnModificar.UseVisualStyleBackColor = true;
            //
            // btnEliminar
            //
            btnEliminar.Location = new Point(184, 7);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(78, 25);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // FrmBuscarProducto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 461);
            Controls.Add(dgv);
            Controls.Add(panelAcciones);
            KeyPreview = true;
            Name = "FrmBuscarProducto";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Posiciónese en el código que busca, <ESC> o <Botón derecho del ratón> para escoger";
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            panelAcciones.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
