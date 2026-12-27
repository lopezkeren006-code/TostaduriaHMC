namespace Tostaduria
{
    partial class FrmGastos
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Tabla = new DataGridView();
            columna12 = new DataGridViewTextBoxColumn();
            columna13 = new DataGridViewTextBoxColumn();
            columna14 = new DataGridViewTextBoxColumn();
            columna15 = new DataGridViewTextBoxColumn();
            columna16 = new DataGridViewTextBoxColumn();
            columna18 = new DataGridViewTextBoxColumn();
            Resumen = new Label();
            Resumen.Visible = false;
            acciones = new FlowLayoutPanel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            eliminar = new Button();
            campos = new TableLayoutPanel();
            groupbox4 = new GroupBox();
            izquierda = new TableLayoutPanel();
            label5 = new Label();
            fecha = new DateTimePicker();
            label6 = new Label();
            categoria = new ComboBox();
            label7 = new Label();
            descripcion = new TextBox();
            label8 = new Label();
            proveedor = new TextBox();
            groupbox9 = new GroupBox();
            derecha = new TableLayoutPanel();
            label11 = new Label();
            monto = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)Tabla).BeginInit();
            acciones.SuspendLayout();
            campos.SuspendLayout();
            groupbox4.SuspendLayout();
            izquierda.SuspendLayout();
            groupbox9.SuspendLayout();
            derecha.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)monto).BeginInit();
            SuspendLayout();
            // 
            // Tabla
            // 
            Tabla.AllowUserToAddRows = false;
            Tabla.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(246, 242, 237);
            Tabla.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            Tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Tabla.BackgroundColor = Color.White;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(112, 57, 25);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            Tabla.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            Tabla.ColumnHeadersHeight = 42;
            Tabla.Columns.AddRange(new DataGridViewColumn[] { columna12, columna13, columna14, columna15, columna16, columna18 });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(213, 177, 145);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            Tabla.DefaultCellStyle = dataGridViewCellStyle3;
            Tabla.Dock = DockStyle.Fill;
            Tabla.EnableHeadersVisualStyles = false;
            Tabla.Location = new Point(14, 312);
            Tabla.MultiSelect = false;
            Tabla.Name = "Tabla";
            Tabla.ReadOnly = true;
            Tabla.RowHeadersVisible = false;
            Tabla.RowTemplate.Height = 28;
            Tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Tabla.Size = new Size(966, 366);
            Tabla.TabIndex = 0;
            // 
            // columna12
            // 
            columna12.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna12.DataPropertyName = "Numero";
            columna12.HeaderText = "No.";
            columna12.Name = "columna12";
            columna12.ReadOnly = true;
            // 
            // columna13
            // 
            columna13.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna13.DataPropertyName = "Fecha";
            columna13.HeaderText = "Fecha";
            columna13.Name = "columna13";
            columna13.ReadOnly = true;
            // 
            // columna14
            // 
            columna14.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna14.DataPropertyName = "Categoria";
            columna14.HeaderText = "Categoria";
            columna14.Name = "columna14";
            columna14.ReadOnly = true;
            // 
            // columna15
            // 
            columna15.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna15.DataPropertyName = "Descripcion";
            columna15.HeaderText = "Descripcion";
            columna15.Name = "columna15";
            columna15.ReadOnly = true;
            // 
            // columna16
            // 
            columna16.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna16.DataPropertyName = "Proveedor";
            columna16.HeaderText = "Proveedor";
            columna16.Name = "columna16";
            columna16.ReadOnly = true;
            // 
            // columna18
            // 
            columna18.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna18.DataPropertyName = "Monto";
            columna18.HeaderText = "Monto";
            columna18.Name = "columna18";
            columna18.ReadOnly = true;
            // 
            // Resumen
            // 
            Resumen.BackColor = Color.FromArgb(245, 242, 238);
            Resumen.Dock = DockStyle.Bottom;
            Resumen.ForeColor = Color.FromArgb(0, 0, 0);
            Resumen.Location = new Point(14, 678);
            Resumen.Name = "Resumen";
            Resumen.Padding = new Padding(4, 12, 0, 0);
            Resumen.Size = new Size(966, 46);
            Resumen.TabIndex = 1;
            // 
            // acciones
            // 
            acciones.BackColor = Color.FromArgb(245, 242, 238);
            acciones.Controls.Add(button1);
            acciones.Controls.Add(button2);
            acciones.Controls.Add(button3);
            acciones.Controls.Add(eliminar);
            acciones.Dock = DockStyle.Top;
            acciones.ForeColor = Color.FromArgb(0, 0, 0);
            acciones.Location = new Point(14, 264);
            acciones.Name = "acciones";
            acciones.Size = new Size(966, 48);
            acciones.TabIndex = 2;
            acciones.WrapContents = false;
            // 
            // button1
            // 
            button1.AutoSize = true;
            button1.BackColor = Color.FromArgb(112, 57, 25);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.FromArgb(255, 255, 255);
            button1.Location = new Point(6, 6);
            button1.Margin = new Padding(6);
            button1.MinimumSize = new Size(110, 36);
            button1.Name = "button1";
            button1.Size = new Size(110, 36);
            button1.TabIndex = 0;
            button1.Text = "GUARDAR";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.AutoSize = true;
            button2.BackColor = Color.FromArgb(112, 57, 25);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.FromArgb(255, 255, 255);
            button2.Location = new Point(128, 6);
            button2.Margin = new Padding(6);
            button2.MinimumSize = new Size(110, 36);
            button2.Name = "button2";
            button2.Size = new Size(132, 36);
            button2.TabIndex = 1;
            button2.Text = "NUEVO / LIMPIAR";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.AutoSize = true;
            button3.BackColor = Color.FromArgb(112, 57, 25);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.FromArgb(255, 255, 255);
            button3.Location = new Point(272, 6);
            button3.Margin = new Padding(6);
            button3.MinimumSize = new Size(110, 36);
            button3.Name = "button3";
            button3.Size = new Size(112, 36);
            button3.TabIndex = 2;
            button3.Text = "EXPORTAR CSV";
            button3.UseVisualStyleBackColor = false;
            // 
            // eliminar
            // 
            eliminar.AutoSize = true;
            eliminar.BackColor = Color.FromArgb(112, 57, 25);
            eliminar.Enabled = false;
            eliminar.FlatAppearance.BorderSize = 0;
            eliminar.FlatStyle = FlatStyle.Flat;
            eliminar.ForeColor = Color.FromArgb(255, 255, 255);
            eliminar.Location = new Point(396, 6);
            eliminar.Margin = new Padding(6);
            eliminar.MinimumSize = new Size(110, 36);
            eliminar.Name = "eliminar";
            eliminar.Size = new Size(110, 36);
            eliminar.TabIndex = 10;
            eliminar.Text = "ELIMINAR";
            eliminar.UseVisualStyleBackColor = false;
            // 
            // campos
            // 
            campos.BackColor = Color.FromArgb(245, 242, 238);
            campos.ColumnCount = 2;
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            campos.Controls.Add(groupbox4, 0, 0);
            campos.Controls.Add(groupbox9, 1, 0);
            campos.Dock = DockStyle.Top;
            campos.ForeColor = Color.FromArgb(0, 0, 0);
            campos.Location = new Point(14, 14);
            campos.Name = "campos";
            campos.Padding = new Padding(0, 0, 0, 8);
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            campos.Size = new Size(966, 250);
            campos.TabIndex = 3;
            // 
            // groupbox4
            // 
            groupbox4.BackColor = Color.FromArgb(245, 242, 238);
            groupbox4.Controls.Add(izquierda);
            groupbox4.Dock = DockStyle.Fill;
            groupbox4.ForeColor = Color.FromArgb(0, 0, 0);
            groupbox4.Location = new Point(0, 0);
            groupbox4.Margin = new Padding(0, 0, 6, 0);
            groupbox4.Name = "groupbox4";
            groupbox4.Size = new Size(477, 242);
            groupbox4.TabIndex = 0;
            groupbox4.TabStop = false;
            groupbox4.Text = "Datos del gasto";
            // 
            // izquierda
            // 
            izquierda.AutoSize = true;
            izquierda.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            izquierda.BackColor = Color.FromArgb(245, 242, 238);
            izquierda.ColumnCount = 2;
            izquierda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            izquierda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            izquierda.Controls.Add(label5, 0, 0);
            izquierda.Controls.Add(fecha, 1, 0);
            izquierda.Controls.Add(label6, 0, 1);
            izquierda.Controls.Add(categoria, 1, 1);
            izquierda.Controls.Add(label7, 0, 2);
            izquierda.Controls.Add(descripcion, 1, 2);
            izquierda.Controls.Add(label8, 0, 3);
            izquierda.Controls.Add(proveedor, 1, 3);
            izquierda.Dock = DockStyle.Top;
            izquierda.ForeColor = Color.FromArgb(0, 0, 0);
            izquierda.Location = new Point(3, 21);
            izquierda.Name = "izquierda";
            izquierda.Padding = new Padding(8, 8, 8, 4);
            izquierda.RowCount = 4;
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.Size = new Size(471, 164);
            izquierda.TabIndex = 0;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Left;
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(245, 242, 238);
            label5.ForeColor = Color.FromArgb(0, 0, 0);
            label5.Location = new Point(11, 17);
            label5.Name = "label5";
            label5.Size = new Size(47, 19);
            label5.TabIndex = 0;
            label5.Text = "Fecha:";
            // 
            // fecha
            // 
            fecha.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            fecha.BackColor = Color.FromArgb(255, 255, 255);
            fecha.ForeColor = Color.FromArgb(0, 0, 0);
            fecha.Format = DateTimePickerFormat.Short;
            fecha.Location = new Point(211, 14);
            fecha.Margin = new Padding(3, 5, 3, 5);
            fecha.Name = "fecha";
            fecha.Size = new Size(249, 25);
            fecha.TabIndex = 1;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Left;
            label6.AutoSize = true;
            label6.BackColor = Color.FromArgb(245, 242, 238);
            label6.ForeColor = Color.FromArgb(0, 0, 0);
            label6.Location = new Point(11, 55);
            label6.Name = "label6";
            label6.Size = new Size(71, 19);
            label6.TabIndex = 2;
            label6.Text = "Categoría:";
            // 
            // categoria
            // 
            categoria.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            categoria.BackColor = Color.FromArgb(255, 255, 255);
            categoria.DropDownStyle = ComboBoxStyle.DropDownList;
            categoria.ForeColor = Color.FromArgb(0, 0, 0);
            categoria.Items.AddRange(new object[] { "Material de empaque", "Gas", "Energía eléctrica", "Mantenimiento" });
            categoria.Location = new Point(211, 53);
            categoria.Margin = new Padding(3, 5, 3, 5);
            categoria.Name = "categoria";
            categoria.Size = new Size(249, 25);
            categoria.TabIndex = 3;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Left;
            label7.AutoSize = true;
            label7.BackColor = Color.FromArgb(245, 242, 238);
            label7.ForeColor = Color.FromArgb(0, 0, 0);
            label7.Location = new Point(11, 93);
            label7.Name = "label7";
            label7.Size = new Size(82, 19);
            label7.TabIndex = 4;
            label7.Text = "Descripción:";
            // 
            // descripcion
            // 
            descripcion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            descripcion.BackColor = Color.FromArgb(255, 255, 255);
            descripcion.ForeColor = Color.FromArgb(0, 0, 0);
            descripcion.Location = new Point(211, 90);
            descripcion.Margin = new Padding(3, 5, 3, 5);
            descripcion.Name = "descripcion";
            descripcion.Size = new Size(249, 25);
            descripcion.TabIndex = 5;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Left;
            label8.AutoSize = true;
            label8.BackColor = Color.FromArgb(245, 242, 238);
            label8.ForeColor = Color.FromArgb(0, 0, 0);
            label8.Location = new Point(11, 131);
            label8.Name = "label8";
            label8.Size = new Size(75, 19);
            label8.TabIndex = 6;
            label8.Text = "Proveedor:";
            // 
            // proveedor
            // 
            proveedor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            proveedor.BackColor = Color.FromArgb(255, 255, 255);
            proveedor.ForeColor = Color.FromArgb(0, 0, 0);
            proveedor.Location = new Point(211, 128);
            proveedor.Margin = new Padding(3, 5, 3, 5);
            proveedor.Name = "proveedor";
            proveedor.Size = new Size(249, 25);
            proveedor.TabIndex = 7;
            // 
            // groupbox9
            // 
            groupbox9.BackColor = Color.FromArgb(245, 242, 238);
            groupbox9.Controls.Add(derecha);
            groupbox9.Dock = DockStyle.Fill;
            groupbox9.ForeColor = Color.FromArgb(0, 0, 0);
            groupbox9.Location = new Point(489, 0);
            groupbox9.Margin = new Padding(6, 0, 0, 0);
            groupbox9.Name = "groupbox9";
            groupbox9.Size = new Size(477, 242);
            groupbox9.TabIndex = 1;
            groupbox9.TabStop = false;
            groupbox9.Text = "Comprobante y monto";
            // 
            // derecha
            // 
            derecha.AutoSize = true;
            derecha.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            derecha.BackColor = Color.FromArgb(245, 242, 238);
            derecha.ColumnCount = 2;
            derecha.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            derecha.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            derecha.Controls.Add(label11, 0, 1);
            derecha.Controls.Add(monto, 1, 1);
            derecha.Dock = DockStyle.Top;
            derecha.ForeColor = Color.FromArgb(0, 0, 0);
            derecha.Location = new Point(3, 21);
            derecha.Name = "derecha";
            derecha.Padding = new Padding(8, 8, 8, 4);
            derecha.RowCount = 2;
            derecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            derecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            derecha.Size = new Size(471, 88);
            derecha.TabIndex = 0;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Left;
            label11.AutoSize = true;
            label11.BackColor = Color.FromArgb(245, 242, 238);
            label11.ForeColor = Color.FromArgb(0, 0, 0);
            label11.Location = new Point(11, 55);
            label11.Name = "label11";
            label11.Size = new Size(73, 19);
            label11.TabIndex = 2;
            label11.Text = "Monto (L):";
            // 
            // monto
            // 
            monto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            monto.BackColor = Color.FromArgb(255, 255, 255);
            monto.DecimalPlaces = 2;
            monto.ForeColor = Color.FromArgb(0, 0, 0);
            monto.Location = new Point(211, 52);
            monto.Margin = new Padding(3, 5, 3, 5);
            monto.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            monto.Name = "monto";
            monto.Size = new Size(249, 25);
            monto.TabIndex = 3;
            monto.ThousandsSeparator = true;
            // 
            // FrmGastos
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 242, 238);
            ClientSize = new Size(994, 738);
            Controls.Add(Tabla);
            Controls.Add(Resumen);
            Controls.Add(acciones);
            Controls.Add(campos);
            Font = new Font("Segoe UI", 10F);
            Name = "FrmGastos";
            Padding = new Padding(14);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "the";
            ((System.ComponentModel.ISupportInitialize)Tabla).EndInit();
            acciones.ResumeLayout(false);
            acciones.PerformLayout();
            campos.ResumeLayout(false);
            groupbox4.ResumeLayout(false);
            groupbox4.PerformLayout();
            izquierda.ResumeLayout(false);
            izquierda.PerformLayout();
            groupbox9.ResumeLayout(false);
            groupbox9.PerformLayout();
            derecha.ResumeLayout(false);
            derecha.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)monto).EndInit();
            ResumeLayout(false);
        }
        private DataGridView Tabla;
        private DataGridViewTextBoxColumn columna12;
        private DataGridViewTextBoxColumn columna13;
        private DataGridViewTextBoxColumn columna14;
        private DataGridViewTextBoxColumn columna15;
        private DataGridViewTextBoxColumn columna16;
        private DataGridViewTextBoxColumn columna18;
        private Label Resumen;
        private FlowLayoutPanel acciones;
        private Button button1;
        private Button eliminar;
        private Button button2;
        private Button button3;
        private TableLayoutPanel campos;
        private GroupBox groupbox4;
        private TableLayoutPanel izquierda;
        private Label label5;
        private DateTimePicker fecha;
        private Label label6;
        private ComboBox categoria;
        private Label label7;
        private TextBox descripcion;
        private Label label8;
        private TextBox proveedor;
        private GroupBox groupbox9;
        private TableLayoutPanel derecha;
        private Label label11;
        private NumericUpDown monto;
    }
}