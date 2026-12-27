namespace Tostaduria
{
    partial class FrmEmpaque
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
            columna16 = new DataGridViewTextBoxColumn();
            columna17 = new DataGridViewTextBoxColumn();
            columna18 = new DataGridViewTextBoxColumn();
            columna19 = new DataGridViewTextBoxColumn();
            columna20 = new DataGridViewTextBoxColumn();
            Resumen = new Label();
            acciones = new FlowLayoutPanel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            eliminar = new Button();
            campos = new TableLayoutPanel();
            groupbox5 = new GroupBox();
            izquierda = new TableLayoutPanel();
            label6 = new Label();
            numero = new TextBox();
            label7 = new Label();
            fecha = new DateTimePicker();
            label8 = new Label();
            prod = new ComboBox();
            label9 = new Label();
            disponible = new TextBox();
            label10 = new Label();
            restante = new TextBox();
            groupbox11 = new GroupBox();
            derecha = new TableLayoutPanel();
            label12 = new Label();
            presentacion = new ComboBox();
            label13 = new Label();
            bolsas = new NumericUpDown();
            label14 = new Label();
            lbs = new TextBox();
            label15 = new Label();
            nota = new TextBox();
            ((System.ComponentModel.ISupportInitialize)Tabla).BeginInit();
            acciones.SuspendLayout();
            campos.SuspendLayout();
            groupbox5.SuspendLayout();
            izquierda.SuspendLayout();
            groupbox11.SuspendLayout();
            derecha.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bolsas).BeginInit();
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
            Tabla.Columns.AddRange(new DataGridViewColumn[] { columna16, columna17, columna18, columna19, columna20 });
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
            // columna16
            // 
            columna16.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna16.DataPropertyName = "No";
            columna16.HeaderText = "No";
            columna16.Name = "columna16";
            columna16.ReadOnly = true;
            // 
            // columna17
            // 
            columna17.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna17.DataPropertyName = "Presentacion";
            columna17.HeaderText = "Presentacion";
            columna17.Name = "columna17";
            columna17.ReadOnly = true;
            // 
            // columna18
            // 
            columna18.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna18.DataPropertyName = "Libra_por_bolsa";
            columna18.HeaderText = "Libra por bolsa";
            columna18.Name = "columna18";
            columna18.ReadOnly = true;
            // 
            // columna19
            // 
            columna19.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna19.DataPropertyName = "Bolsas";
            columna19.HeaderText = "Bolsas";
            columna19.Name = "columna19";
            columna19.ReadOnly = true;
            // 
            // columna20
            // 
            columna20.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna20.DataPropertyName = "Total_lb";
            columna20.HeaderText = "Total lb";
            columna20.Name = "columna20";
            columna20.ReadOnly = true;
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
            Resumen.Visible = false;
            // 
            // acciones
            // 
            acciones.BackColor = Color.FromArgb(245, 242, 238);
            acciones.Controls.Add(button1);
            acciones.Controls.Add(button2);
            acciones.Controls.Add(button3);
            acciones.Controls.Add(button4);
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
            button1.Text = "AGREGAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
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
            button2.Size = new Size(110, 36);
            button2.TabIndex = 1;
            button2.Text = "QUITAR";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.AutoSize = true;
            button3.BackColor = Color.FromArgb(112, 57, 25);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.FromArgb(255, 255, 255);
            button3.Location = new Point(250, 6);
            button3.Margin = new Padding(6);
            button3.MinimumSize = new Size(110, 36);
            button3.Name = "button3";
            button3.Size = new Size(110, 36);
            button3.TabIndex = 2;
            button3.Text = "GUARDAR";
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.AutoSize = true;
            button4.BackColor = Color.FromArgb(112, 57, 25);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.ForeColor = Color.FromArgb(255, 255, 255);
            button4.Location = new Point(372, 6);
            button4.Margin = new Padding(6);
            button4.MinimumSize = new Size(110, 36);
            button4.Name = "button4";
            button4.Size = new Size(132, 36);
            button4.TabIndex = 3;
            button4.Text = "NUEVO / LIMPIAR";
            button4.UseVisualStyleBackColor = false;
            // 
            // eliminar
            // 
            eliminar.AutoSize = true;
            eliminar.BackColor = Color.FromArgb(112, 57, 25);
            eliminar.Enabled = false;
            eliminar.FlatAppearance.BorderSize = 0;
            eliminar.FlatStyle = FlatStyle.Flat;
            eliminar.Font = new Font("Segoe UI", 10F);
            eliminar.ForeColor = Color.White;
            eliminar.Location = new Point(516, 6);
            eliminar.Margin = new Padding(6);
            eliminar.MinimumSize = new Size(110, 36);
            eliminar.Name = "eliminar";
            eliminar.Size = new Size(110, 36);
            eliminar.TabIndex = 10;
            eliminar.Text = "ELIMINAR";
            eliminar.UseVisualStyleBackColor = false;
            eliminar.Click += eliminar_Click;
            // 
            // campos
            // 
            campos.BackColor = Color.FromArgb(245, 242, 238);
            campos.ColumnCount = 2;
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            campos.Controls.Add(groupbox5, 0, 0);
            campos.Controls.Add(groupbox11, 1, 0);
            campos.Dock = DockStyle.Top;
            campos.ForeColor = Color.FromArgb(0, 0, 0);
            campos.Location = new Point(14, 14);
            campos.Name = "campos";
            campos.Padding = new Padding(0, 0, 0, 8);
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            campos.Size = new Size(966, 250);
            campos.TabIndex = 3;
            // 
            // groupbox5
            // 
            groupbox5.BackColor = Color.FromArgb(245, 242, 238);
            groupbox5.Controls.Add(izquierda);
            groupbox5.Dock = DockStyle.Fill;
            groupbox5.ForeColor = Color.FromArgb(0, 0, 0);
            groupbox5.Location = new Point(0, 0);
            groupbox5.Margin = new Padding(0, 0, 6, 0);
            groupbox5.Name = "groupbox5";
            groupbox5.Size = new Size(477, 242);
            groupbox5.TabIndex = 0;
            groupbox5.TabStop = false;
            groupbox5.Text = "Café tostado para empaque";
            // 
            // izquierda
            // 
            izquierda.AutoSize = true;
            izquierda.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            izquierda.BackColor = Color.FromArgb(245, 242, 238);
            izquierda.ColumnCount = 2;
            izquierda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            izquierda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            izquierda.Controls.Add(label6, 0, 0);
            izquierda.Controls.Add(numero, 1, 0);
            izquierda.Controls.Add(label7, 0, 1);
            izquierda.Controls.Add(fecha, 1, 1);
            izquierda.Controls.Add(label8, 0, 2);
            izquierda.Controls.Add(prod, 1, 2);
            izquierda.Controls.Add(label9, 0, 3);
            izquierda.Controls.Add(disponible, 1, 3);
            izquierda.Controls.Add(label10, 0, 4);
            izquierda.Controls.Add(restante, 1, 4);
            izquierda.Dock = DockStyle.Top;
            izquierda.ForeColor = Color.FromArgb(0, 0, 0);
            izquierda.Location = new Point(3, 21);
            izquierda.Name = "izquierda";
            izquierda.Padding = new Padding(8, 8, 8, 4);
            izquierda.RowCount = 5;
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.Size = new Size(471, 202);
            izquierda.TabIndex = 0;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Left;
            label6.AutoSize = true;
            label6.BackColor = Color.FromArgb(245, 242, 238);
            label6.ForeColor = Color.FromArgb(0, 0, 0);
            label6.Location = new Point(11, 17);
            label6.Name = "label6";
            label6.Size = new Size(94, 19);
            label6.TabIndex = 0;
            label6.Text = "No. Empaque:";
            // 
            // numero
            // 
            numero.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numero.BackColor = Color.FromArgb(240, 240, 240);
            numero.ForeColor = Color.FromArgb(0, 0, 0);
            numero.Location = new Point(211, 14);
            numero.Margin = new Padding(3, 5, 3, 5);
            numero.Name = "numero";
            numero.ReadOnly = true;
            numero.Size = new Size(249, 25);
            numero.TabIndex = 1;
            numero.TabStop = false;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Left;
            label7.AutoSize = true;
            label7.BackColor = Color.FromArgb(245, 242, 238);
            label7.ForeColor = Color.FromArgb(0, 0, 0);
            label7.Location = new Point(11, 55);
            label7.Name = "label7";
            label7.Size = new Size(47, 19);
            label7.TabIndex = 2;
            label7.Text = "Fecha:";
            // 
            // fecha
            // 
            fecha.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            fecha.BackColor = Color.FromArgb(255, 255, 255);
            fecha.ForeColor = Color.FromArgb(0, 0, 0);
            fecha.Format = DateTimePickerFormat.Short;
            fecha.Location = new Point(211, 52);
            fecha.Margin = new Padding(3, 5, 3, 5);
            fecha.Name = "fecha";
            fecha.Size = new Size(249, 25);
            fecha.TabIndex = 3;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Left;
            label8.AutoSize = true;
            label8.BackColor = Color.FromArgb(245, 242, 238);
            label8.ForeColor = Color.FromArgb(0, 0, 0);
            label8.Location = new Point(11, 93);
            label8.Name = "label8";
            label8.Size = new Size(117, 19);
            label8.TabIndex = 4;
            label8.Text = "Origen (opcional):";
            // 
            // prod
            // 
            prod.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            prod.BackColor = Color.FromArgb(255, 255, 255);
            prod.DropDownStyle = ComboBoxStyle.DropDownList;
            prod.ForeColor = Color.FromArgb(0, 0, 0);
            prod.Location = new Point(211, 91);
            prod.Margin = new Padding(3, 5, 3, 5);
            prod.Name = "prod";
            prod.Size = new Size(249, 25);
            prod.TabIndex = 5;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Left;
            label9.AutoSize = true;
            label9.BackColor = Color.FromArgb(245, 242, 238);
            label9.ForeColor = Color.FromArgb(0, 0, 0);
            label9.Location = new Point(11, 131);
            label9.Name = "label9";
            label9.Size = new Size(126, 19);
            label9.TabIndex = 6;
            label9.Text = "Tostado disponible:";
            // 
            // disponible
            // 
            disponible.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            disponible.BackColor = Color.FromArgb(240, 240, 240);
            disponible.ForeColor = Color.FromArgb(0, 0, 0);
            disponible.Location = new Point(211, 128);
            disponible.Margin = new Padding(3, 5, 3, 5);
            disponible.Name = "disponible";
            disponible.ReadOnly = true;
            disponible.Size = new Size(249, 25);
            disponible.TabIndex = 7;
            disponible.TabStop = false;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Left;
            label10.AutoSize = true;
            label10.BackColor = Color.FromArgb(245, 242, 238);
            label10.ForeColor = Color.FromArgb(0, 0, 0);
            label10.Location = new Point(11, 169);
            label10.Name = "label10";
            label10.Size = new Size(93, 19);
            label10.TabIndex = 8;
            label10.Text = "Café restante:";
            // 
            // restante
            // 
            restante.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            restante.BackColor = Color.FromArgb(240, 240, 240);
            restante.ForeColor = Color.FromArgb(0, 0, 0);
            restante.Location = new Point(211, 166);
            restante.Margin = new Padding(3, 5, 3, 5);
            restante.Name = "restante";
            restante.ReadOnly = true;
            restante.Size = new Size(249, 25);
            restante.TabIndex = 9;
            restante.TabStop = false;
            // 
            // groupbox11
            // 
            groupbox11.BackColor = Color.FromArgb(245, 242, 238);
            groupbox11.Controls.Add(derecha);
            groupbox11.Dock = DockStyle.Fill;
            groupbox11.ForeColor = Color.FromArgb(0, 0, 0);
            groupbox11.Location = new Point(489, 0);
            groupbox11.Margin = new Padding(6, 0, 0, 0);
            groupbox11.Name = "groupbox11";
            groupbox11.Size = new Size(477, 242);
            groupbox11.TabIndex = 1;
            groupbox11.TabStop = false;
            groupbox11.Text = "Presentación y cantidad";
            // 
            // derecha
            // 
            derecha.AutoSize = true;
            derecha.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            derecha.BackColor = Color.FromArgb(245, 242, 238);
            derecha.ColumnCount = 2;
            derecha.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            derecha.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            derecha.Controls.Add(label12, 0, 0);
            derecha.Controls.Add(presentacion, 1, 0);
            derecha.Controls.Add(label13, 0, 1);
            derecha.Controls.Add(bolsas, 1, 1);
            derecha.Controls.Add(label14, 0, 2);
            derecha.Controls.Add(lbs, 1, 2);
            derecha.Controls.Add(label15, 0, 3);
            derecha.Controls.Add(nota, 1, 3);
            derecha.Dock = DockStyle.Top;
            derecha.ForeColor = Color.FromArgb(0, 0, 0);
            derecha.Location = new Point(3, 21);
            derecha.Name = "derecha";
            derecha.Padding = new Padding(8, 8, 8, 4);
            derecha.RowCount = 4;
            derecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            derecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            derecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            derecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            derecha.Size = new Size(471, 164);
            derecha.TabIndex = 0;
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Left;
            label12.AutoSize = true;
            label12.BackColor = Color.FromArgb(245, 242, 238);
            label12.ForeColor = Color.FromArgb(0, 0, 0);
            label12.Location = new Point(11, 17);
            label12.Name = "label12";
            label12.Size = new Size(90, 19);
            label12.TabIndex = 0;
            label12.Text = "Presentación:";
            // 
            // presentacion
            // 
            presentacion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            presentacion.BackColor = Color.FromArgb(255, 255, 255);
            presentacion.DropDownStyle = ComboBoxStyle.DropDownList;
            presentacion.ForeColor = Color.FromArgb(0, 0, 0);
            presentacion.Items.AddRange(new object[] { "Molido - 12 oz", "Molido - 16 oz", "Molido - 48 oz", "Grano - 12 oz", "Grano - 16 oz", "Grano - 48 oz" });
            presentacion.Location = new Point(211, 15);
            presentacion.Margin = new Padding(3, 5, 3, 5);
            presentacion.Name = "presentacion";
            presentacion.Size = new Size(249, 25);
            presentacion.TabIndex = 1;
            presentacion.SelectedIndexChanged += presentacion_SelectedIndexChanged;
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Left;
            label13.AutoSize = true;
            label13.BackColor = Color.FromArgb(245, 242, 238);
            label13.ForeColor = Color.FromArgb(0, 0, 0);
            label13.Location = new Point(11, 55);
            label13.Name = "label13";
            label13.Size = new Size(116, 19);
            label13.TabIndex = 2;
            label13.Text = "Bolsas solicitadas:";
            // 
            // bolsas
            // 
            bolsas.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            bolsas.BackColor = Color.FromArgb(255, 255, 255);
            bolsas.ForeColor = Color.FromArgb(0, 0, 0);
            bolsas.Location = new Point(211, 52);
            bolsas.Margin = new Padding(3, 5, 3, 5);
            bolsas.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            bolsas.Name = "bolsas";
            bolsas.Size = new Size(249, 25);
            bolsas.TabIndex = 3;
            bolsas.ThousandsSeparator = true;
            // 
            // label14
            // 
            label14.Anchor = AnchorStyles.Left;
            label14.AutoSize = true;
            label14.BackColor = Color.FromArgb(245, 242, 238);
            label14.ForeColor = Color.FromArgb(0, 0, 0);
            label14.Location = new Point(11, 93);
            label14.Name = "label14";
            label14.Size = new Size(115, 19);
            label14.TabIndex = 4;
            label14.Text = "Onzas a calcular:";
            // 
            // lbs
            // 
            lbs.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lbs.BackColor = Color.FromArgb(240, 240, 240);
            lbs.ForeColor = Color.FromArgb(0, 0, 0);
            lbs.Location = new Point(211, 90);
            lbs.Margin = new Padding(3, 5, 3, 5);
            lbs.Name = "lbs";
            lbs.ReadOnly = true;
            lbs.Size = new Size(249, 25);
            lbs.TabIndex = 5;
            lbs.TabStop = false;
            // 
            // label15
            // 
            label15.Anchor = AnchorStyles.Left;
            label15.AutoSize = true;
            label15.BackColor = Color.FromArgb(245, 242, 238);
            label15.ForeColor = Color.FromArgb(0, 0, 0);
            label15.Location = new Point(11, 131);
            label15.Name = "label15";
            label15.Size = new Size(88, 19);
            label15.TabIndex = 6;
            label15.Text = "Observación:";
            // 
            // nota
            // 
            nota.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nota.BackColor = Color.FromArgb(255, 255, 255);
            nota.ForeColor = Color.FromArgb(0, 0, 0);
            nota.Location = new Point(211, 128);
            nota.Margin = new Padding(3, 5, 3, 5);
            nota.Name = "nota";
            nota.Size = new Size(249, 25);
            nota.TabIndex = 7;
            // 
            // FrmEmpaque
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 242, 238);
            ClientSize = new Size(994, 738);
            Controls.Add(Tabla);
            Controls.Add(Resumen);
            Controls.Add(acciones);
            Controls.Add(campos);
            Font = new Font("Segoe UI", 10F);
            Name = "FrmEmpaque";
            Padding = new Padding(14);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Empaque de Café";
            ((System.ComponentModel.ISupportInitialize)Tabla).EndInit();
            acciones.ResumeLayout(false);
            acciones.PerformLayout();
            campos.ResumeLayout(false);
            groupbox5.ResumeLayout(false);
            groupbox5.PerformLayout();
            izquierda.ResumeLayout(false);
            izquierda.PerformLayout();
            groupbox11.ResumeLayout(false);
            groupbox11.PerformLayout();
            derecha.ResumeLayout(false);
            derecha.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bolsas).EndInit();
            ResumeLayout(false);
        }
        private DataGridView Tabla;
        private DataGridViewTextBoxColumn columna16;
        private DataGridViewTextBoxColumn columna17;
        private DataGridViewTextBoxColumn columna18;
        private DataGridViewTextBoxColumn columna19;
        private DataGridViewTextBoxColumn columna20;
        private Label Resumen;
        private FlowLayoutPanel acciones;
        private Button button1;
        private Button eliminar;
        private Button button2;
        private Button button3;
        private Button button4;
        private TableLayoutPanel campos;
        private GroupBox groupbox5;
        private TableLayoutPanel izquierda;
        private Label label6;
        private TextBox numero;
        private Label label7;
        private DateTimePicker fecha;
        private Label label8;
        private ComboBox prod;
        private Label label9;
        private TextBox disponible;
        private Label label10;
        private TextBox restante;
        private GroupBox groupbox11;
        private TableLayoutPanel derecha;
        private Label label12;
        private Label label13;
        private NumericUpDown bolsas;
        private Label label14;
        private TextBox lbs;
        private Label label15;
        private TextBox nota;
        private ComboBox presentacion;
    }
}
