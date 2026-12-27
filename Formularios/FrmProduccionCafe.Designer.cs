namespace Tostaduria
{
    partial class FrmProduccionCafe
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
            columna18 = new DataGridViewTextBoxColumn();
            columna19 = new DataGridViewTextBoxColumn();
            columna20 = new DataGridViewTextBoxColumn();
            columna21 = new DataGridViewTextBoxColumn();
            columna22 = new DataGridViewTextBoxColumn();
            columna23 = new DataGridViewTextBoxColumn();
            columna24 = new DataGridViewTextBoxColumn();
            columna25 = new DataGridViewTextBoxColumn();
            Resumen = new Label();
            Resumen.Visible = false;
            acciones = new FlowLayoutPanel();
            button1 = new Button();
            eliminar = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            campos = new TableLayoutPanel();
            groupbox5 = new GroupBox();
            izquierda = new TableLayoutPanel();
            label6 = new Label();
            numero = new TextBox();
            label7 = new Label();
            fecha = new DateTimePicker();
            label8 = new Label();
            tipo = new ComboBox();
            label9 = new Label();
            lote = new ComboBox();
            label10 = new Label();
            destino = new TextBox();
            label11 = new Label();
            nota = new TextBox();
            groupbox12 = new GroupBox();
            derecha = new TableLayoutPanel();
            label13 = new Label();
            oro = new NumericUpDown();
            label14 = new Label();
            tostado = new NumericUpDown();
            label15 = new Label();
            temp1 = new NumericUpDown();
            label16 = new Label();
            temp2 = new NumericUpDown();
            label17 = new Label();
            minutos = new NumericUpDown();
            lblMerma = new Label();
            txtMerma = new TextBox();
            ((System.ComponentModel.ISupportInitialize)Tabla).BeginInit();
            acciones.SuspendLayout();
            campos.SuspendLayout();
            groupbox5.SuspendLayout();
            izquierda.SuspendLayout();
            groupbox12.SuspendLayout();
            derecha.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)oro).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tostado).BeginInit();
            ((System.ComponentModel.ISupportInitialize)temp1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)temp2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)minutos).BeginInit();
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
            Tabla.Columns.AddRange(new DataGridViewColumn[] { columna18, columna19, columna20, columna21, columna22, columna23, columna24, columna25 });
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
            Tabla.Location = new Point(14, 347);
            Tabla.MultiSelect = false;
            Tabla.Name = "Tabla";
            Tabla.ReadOnly = true;
            Tabla.RowHeadersVisible = false;
            Tabla.RowTemplate.Height = 28;
            Tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Tabla.Size = new Size(966, 331);
            Tabla.TabIndex = 0;
            // 
            // columna18
            // 
            columna18.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna18.DataPropertyName = "Tanda";
            columna18.HeaderText = "Tanda";
            columna18.Name = "columna18";
            columna18.ReadOnly = true;
            // 
            // columna19
            // 
            columna19.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna19.DataPropertyName = "Oro_lb";
            columna19.HeaderText = "Oro lb";
            columna19.Name = "columna19";
            columna19.ReadOnly = true;
            // 
            // columna20
            // 
            columna20.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna20.DataPropertyName = "Tostado_lb";
            columna20.HeaderText = "Tostado lb";
            columna20.Name = "columna20";
            columna20.ReadOnly = true;
            // 
            // columna21
            // 
            columna21.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna21.DataPropertyName = "Inicio_C";
            columna21.HeaderText = "Inicio C";
            columna21.Name = "columna21";
            columna21.ReadOnly = true;
            // 
            // columna22
            // 
            columna22.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna22.DataPropertyName = "Final_C";
            columna22.HeaderText = "Final C";
            columna22.Name = "columna22";
            columna22.ReadOnly = true;
            // 
            // columna23
            // 
            columna23.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna23.DataPropertyName = "Minutos";
            columna23.HeaderText = "Minutos";
            columna23.Name = "columna23";
            columna23.ReadOnly = true;
            // 
            // columna24
            // 
            columna24.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna24.DataPropertyName = "Merma_lb";
            columna24.HeaderText = "Merma lb";
            columna24.Name = "columna24";
            columna24.ReadOnly = true;
            // 
            // columna25
            // 
            columna25.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columna25.DataPropertyName = "Merma_porcentaje";
            columna25.HeaderText = "Merma %";
            columna25.Name = "columna25";
            columna25.ReadOnly = true;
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
            acciones.Controls.Add(button4);
            acciones.Controls.Add(eliminar);
            acciones.Dock = DockStyle.Top;
            acciones.ForeColor = Color.FromArgb(0, 0, 0);
            acciones.Location = new Point(14, 299);
            acciones.Name = "acciones";
            acciones.Size = new Size(966, 48);
            acciones.TabIndex = 2;
            acciones.WrapContents = false;
            // 
            // button1
            // eliminar
            eliminar.Enabled = false;
            eliminar.Name = "eliminar";
            eliminar.Text = "ELIMINAR";
            eliminar.Size = new Size(110, 36);
            eliminar.MinimumSize = new Size(110, 36);
            eliminar.AutoSize = true;
            eliminar.Margin = new Padding(6);
            eliminar.TabIndex = 10;
            eliminar.BackColor = Color.FromArgb(112, 57, 25);
            eliminar.ForeColor = Color.White;
            eliminar.Font = new Font("Segoe UI", 10F);
            eliminar.FlatStyle = FlatStyle.Flat;
            eliminar.FlatAppearance.BorderSize = 0;
            eliminar.UseVisualStyleBackColor = false;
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
            button1.Size = new Size(128, 36);
            button1.TabIndex = 0;
            button1.Text = "AGREGAR TANDA";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.AutoSize = true;
            button2.BackColor = Color.FromArgb(112, 57, 25);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.FromArgb(255, 255, 255);
            button2.Location = new Point(146, 6);
            button2.Margin = new Padding(6);
            button2.MinimumSize = new Size(110, 36);
            button2.Name = "button2";
            button2.Size = new Size(115, 36);
            button2.TabIndex = 1;
            button2.Text = "QUITAR TANDA";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.AutoSize = true;
            button3.BackColor = Color.FromArgb(112, 57, 25);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.FromArgb(255, 255, 255);
            button3.Location = new Point(273, 6);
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
            button4.Location = new Point(395, 6);
            button4.Margin = new Padding(6);
            button4.MinimumSize = new Size(110, 36);
            button4.Name = "button4";
            button4.Size = new Size(132, 36);
            button4.TabIndex = 3;
            button4.Text = "NUEVO / LIMPIAR";
            button4.UseVisualStyleBackColor = false;
            // 
            // campos
            // 
            campos.BackColor = Color.FromArgb(245, 242, 238);
            campos.ColumnCount = 2;
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            campos.Controls.Add(groupbox5, 0, 0);
            campos.Controls.Add(groupbox12, 1, 0);
            campos.Dock = DockStyle.Top;
            campos.ForeColor = Color.FromArgb(0, 0, 0);
            campos.Location = new Point(14, 14);
            campos.Name = "campos";
            campos.Padding = new Padding(0, 0, 0, 8);
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            campos.Size = new Size(966, 285);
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
            groupbox5.Size = new Size(477, 277);
            groupbox5.TabIndex = 0;
            groupbox5.TabStop = false;
            groupbox5.Text = "Datos de producción";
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
            izquierda.Controls.Add(tipo, 1, 2);
            izquierda.Controls.Add(label9, 0, 3);
            izquierda.Controls.Add(lote, 1, 3);
            izquierda.Controls.Add(label10, 0, 4);
            izquierda.Controls.Add(destino, 1, 4);
            izquierda.Controls.Add(label11, 0, 5);
            izquierda.Controls.Add(nota, 1, 5);
            izquierda.Dock = DockStyle.Top;
            izquierda.ForeColor = Color.FromArgb(0, 0, 0);
            izquierda.Location = new Point(3, 21);
            izquierda.Name = "izquierda";
            izquierda.Padding = new Padding(8, 8, 8, 4);
            izquierda.RowCount = 6;
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            izquierda.Size = new Size(471, 240);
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
            label6.Size = new Size(105, 19);
            label6.TabIndex = 0;
            label6.Text = "No. Producción:";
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
            label8.Size = new Size(85, 19);
            label8.TabIndex = 4;
            label8.Text = "Tipo de café:";
            // 
            // tipo
            // 
            tipo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tipo.BackColor = Color.FromArgb(255, 255, 255);
            tipo.DropDownStyle = ComboBoxStyle.DropDownList;
            tipo.ForeColor = Color.FromArgb(0, 0, 0);
            tipo.Items.AddRange(new object[] { "HG", "Stock" });
            tipo.Location = new Point(211, 91);
            tipo.Margin = new Padding(3, 5, 3, 5);
            tipo.Name = "tipo";
            tipo.Size = new Size(249, 25);
            tipo.TabIndex = 5;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Left;
            label9.AutoSize = true;
            label9.BackColor = Color.FromArgb(245, 242, 238);
            label9.ForeColor = Color.FromArgb(0, 0, 0);
            label9.Location = new Point(11, 131);
            label9.Name = "label9";
            label9.Size = new Size(105, 19);
            label9.TabIndex = 6;
            label9.Text = "Código del lote:";
            // 
            // lote
            // 
            lote.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lote.BackColor = Color.FromArgb(255, 255, 255);
            lote.ForeColor = Color.FromArgb(0, 0, 0);
            lote.Items.AddRange(new object[] { "01 - PROYECTO # 1", "02 - PROYECTO # 2", "03 - PROYECTO # 3", "04 - PROYECTO # 4", "05 - PROYECTO # 5", "06 - LA IZOTERA", "07 - LA LENERA", "08 - LA CUEVA DEL MUERTO", "09 - LOS HORNOS", "10 - MONTERREY", "11 - LAS CRUCES", "12 - SANTA FE", "13 - LA QUEBRADONA", "14 - LA LEÑERA 94", "15 - CUEVA DEL CUTE", "16 - EL CONSE", "17 - LA PLANTA", "18 - EL CHIMICHAL 1", "19 - EL CHIMICHAL 2" });
            lote.Location = new Point(211, 129);
            lote.Margin = new Padding(3, 5, 3, 5);
            lote.Name = "lote";
            lote.Size = new Size(249, 25);
            lote.TabIndex = 7;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Left;
            label10.AutoSize = true;
            label10.BackColor = Color.FromArgb(245, 242, 238);
            label10.ForeColor = Color.FromArgb(0, 0, 0);
            label10.Location = new Point(11, 169);
            label10.Name = "label10";
            label10.Size = new Size(59, 19);
            label10.TabIndex = 8;
            label10.Text = "Destino:";
            // 
            // destino
            // 
            destino.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            destino.BackColor = Color.FromArgb(255, 255, 255);
            destino.ForeColor = Color.FromArgb(0, 0, 0);
            destino.Location = new Point(211, 166);
            destino.Margin = new Padding(3, 5, 3, 5);
            destino.Name = "destino";
            destino.Size = new Size(249, 25);
            destino.TabIndex = 9;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Left;
            label11.AutoSize = true;
            label11.BackColor = Color.FromArgb(245, 242, 238);
            label11.ForeColor = Color.FromArgb(0, 0, 0);
            label11.Location = new Point(11, 207);
            label11.Name = "label11";
            label11.Size = new Size(88, 19);
            label11.TabIndex = 10;
            label11.Text = "Observación:";
            // 
            // nota
            // 
            nota.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nota.BackColor = Color.FromArgb(255, 255, 255);
            nota.ForeColor = Color.FromArgb(0, 0, 0);
            nota.Location = new Point(211, 204);
            nota.Margin = new Padding(3, 5, 3, 5);
            nota.Name = "nota";
            nota.Size = new Size(249, 25);
            nota.TabIndex = 11;
            // 
            // groupbox12
            // 
            groupbox12.BackColor = Color.FromArgb(245, 242, 238);
            groupbox12.Controls.Add(derecha);
            groupbox12.Dock = DockStyle.Fill;
            groupbox12.ForeColor = Color.FromArgb(0, 0, 0);
            groupbox12.Location = new Point(489, 0);
            groupbox12.Margin = new Padding(6, 0, 0, 0);
            groupbox12.Name = "groupbox12";
            groupbox12.Size = new Size(477, 277);
            groupbox12.TabIndex = 1;
            groupbox12.TabStop = false;
            groupbox12.Text = "Datos de la tanda";
            // 
            // derecha
            // 
            derecha.AutoSize = true;
            derecha.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            derecha.BackColor = Color.FromArgb(245, 242, 238);
            derecha.ColumnCount = 2;
            derecha.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            derecha.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            derecha.Controls.Add(label13, 0, 0);
            derecha.Controls.Add(oro, 1, 0);
            derecha.Controls.Add(label14, 0, 4);
            derecha.Controls.Add(tostado, 1, 4);
            derecha.Controls.Add(label15, 0, 1);
            derecha.Controls.Add(temp1, 1, 1);
            derecha.Controls.Add(label16, 0, 3);
            derecha.Controls.Add(temp2, 1, 3);
            derecha.Controls.Add(label17, 0, 2);
            derecha.Controls.Add(minutos, 1, 2);
            derecha.Controls.Add(lblMerma, 0, 5);
            derecha.Controls.Add(txtMerma, 1, 5);
            derecha.Dock = DockStyle.Top;
            derecha.ForeColor = Color.FromArgb(0, 0, 0);
            derecha.Location = new Point(3, 21);
            derecha.Name = "derecha";
            derecha.Padding = new Padding(8, 8, 8, 4);
            derecha.RowCount = 6;
            derecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            derecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            derecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            derecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            derecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            derecha.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            derecha.Size = new Size(471, 240);
            derecha.TabIndex = 0;
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Left;
            label13.AutoSize = true;
            label13.BackColor = Color.FromArgb(245, 242, 238);
            label13.ForeColor = Color.FromArgb(0, 0, 0);
            label13.Location = new Point(11, 17);
            label13.Name = "label13";
            label13.Size = new Size(115, 19);
            label13.TabIndex = 0;
            label13.Text = "Cantidad oro (lb):";
            // 
            // oro
            // 
            oro.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            oro.BackColor = Color.FromArgb(255, 255, 255);
            oro.DecimalPlaces = 3;
            oro.ForeColor = Color.FromArgb(0, 0, 0);
            oro.Location = new Point(211, 14);
            oro.Margin = new Padding(3, 5, 3, 5);
            oro.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            oro.Name = "oro";
            oro.Size = new Size(249, 25);
            oro.TabIndex = 1;
            oro.ThousandsSeparator = true;
            // 
            // label14
            // 
            label14.Anchor = AnchorStyles.Left;
            label14.AutoSize = true;
            label14.BackColor = Color.FromArgb(245, 242, 238);
            label14.ForeColor = Color.FromArgb(0, 0, 0);
            label14.Location = new Point(11, 55);
            label14.Name = "label14";
            label14.Size = new Size(114, 19);
            label14.TabIndex = 2;
            label14.Text = "Peso tostado (lb):";
            // 
            // tostado
            // 
            tostado.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tostado.BackColor = Color.FromArgb(255, 255, 255);
            tostado.DecimalPlaces = 3;
            tostado.ForeColor = Color.FromArgb(0, 0, 0);
            tostado.Location = new Point(211, 52);
            tostado.Margin = new Padding(3, 5, 3, 5);
            tostado.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            tostado.Name = "tostado";
            tostado.Size = new Size(249, 25);
            tostado.TabIndex = 3;
            tostado.ThousandsSeparator = true;
            // 
            // label15
            // 
            label15.Anchor = AnchorStyles.Left;
            label15.AutoSize = true;
            label15.BackColor = Color.FromArgb(245, 242, 238);
            label15.ForeColor = Color.FromArgb(0, 0, 0);
            label15.Location = new Point(11, 93);
            label15.Name = "label15";
            label15.Size = new Size(83, 19);
            label15.TabIndex = 4;
            label15.Text = "Temp. inicio:";
            // 
            // temp1
            // 
            temp1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            temp1.BackColor = Color.FromArgb(255, 255, 255);
            temp1.DecimalPlaces = 3;
            temp1.ForeColor = Color.FromArgb(0, 0, 0);
            temp1.Location = new Point(211, 90);
            temp1.Margin = new Padding(3, 5, 3, 5);
            temp1.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            temp1.Name = "temp1";
            temp1.Size = new Size(249, 25);
            temp1.TabIndex = 5;
            temp1.ThousandsSeparator = true;
            // 
            // label16
            // 
            label16.Anchor = AnchorStyles.Left;
            label16.AutoSize = true;
            label16.BackColor = Color.FromArgb(245, 242, 238);
            label16.ForeColor = Color.FromArgb(0, 0, 0);
            label16.Location = new Point(11, 131);
            label16.Name = "label16";
            label16.Size = new Size(77, 19);
            label16.TabIndex = 6;
            label16.Text = "Temp. final:";
            // 
            // temp2
            // 
            temp2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            temp2.BackColor = Color.FromArgb(255, 255, 255);
            temp2.DecimalPlaces = 2;
            temp2.ForeColor = Color.FromArgb(0, 0, 0);
            temp2.Location = new Point(211, 128);
            temp2.Margin = new Padding(3, 5, 3, 5);
            temp2.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            temp2.Name = "temp2";
            temp2.Size = new Size(249, 25);
            temp2.TabIndex = 7;
            temp2.ThousandsSeparator = true;
            // 
            // label17
            // 
            label17.Anchor = AnchorStyles.Left;
            label17.AutoSize = true;
            label17.BackColor = Color.FromArgb(245, 242, 238);
            label17.ForeColor = Color.FromArgb(0, 0, 0);
            label17.Location = new Point(11, 169);
            label17.Name = "label17";
            label17.Size = new Size(57, 19);
            label17.TabIndex = 8;
            label17.Text = "Tiempo:";
            // 
            // minutos
            // 
            minutos.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            minutos.BackColor = Color.FromArgb(255, 255, 255);
            minutos.DecimalPlaces = 2;
            minutos.ForeColor = Color.FromArgb(0, 0, 0);
            minutos.Location = new Point(211, 166);
            minutos.Margin = new Padding(3, 5, 3, 5);
            minutos.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            minutos.Name = "minutos";
            minutos.Size = new Size(249, 25);
            minutos.TabIndex = 9;
            minutos.ThousandsSeparator = true;
            // 
            // lblMerma
            // 
            lblMerma.Anchor = AnchorStyles.Left;
            lblMerma.AutoSize = true;
            lblMerma.Font = new Font("Segoe UI", 9F);
            lblMerma.Location = new Point(11, 209);
            lblMerma.Name = "lblMerma";
            lblMerma.Size = new Size(61, 15);
            lblMerma.TabIndex = 10;
            lblMerma.Text = "Merma %:";
            // 
            // txtMerma
            // 
            txtMerma.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMerma.Location = new Point(211, 204);
            txtMerma.Margin = new Padding(3, 5, 3, 5);
            txtMerma.Name = "txtMerma";
            txtMerma.ReadOnly = true;
            txtMerma.Size = new Size(249, 25);
            txtMerma.TabIndex = 11;
            txtMerma.TabStop = false;
            txtMerma.Text = "0.00 %";
            // 
            // FrmProduccionCafe
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 242, 238);
            ClientSize = new Size(994, 738);
            Controls.Add(Tabla);
            Controls.Add(Resumen);
            Controls.Add(acciones);
            Controls.Add(campos);
            Font = new Font("Segoe UI", 10F);
            Name = "FrmProduccionCafe";
            Padding = new Padding(14);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Producción de Café";
            ((System.ComponentModel.ISupportInitialize)Tabla).EndInit();
            acciones.ResumeLayout(false);
            acciones.PerformLayout();
            campos.ResumeLayout(false);
            groupbox5.ResumeLayout(false);
            groupbox5.PerformLayout();
            izquierda.ResumeLayout(false);
            izquierda.PerformLayout();
            groupbox12.ResumeLayout(false);
            groupbox12.PerformLayout();
            derecha.ResumeLayout(false);
            derecha.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)oro).EndInit();
            ((System.ComponentModel.ISupportInitialize)tostado).EndInit();
            ((System.ComponentModel.ISupportInitialize)temp1).EndInit();
            ((System.ComponentModel.ISupportInitialize)temp2).EndInit();
            ((System.ComponentModel.ISupportInitialize)minutos).EndInit();
            ResumeLayout(false);
        }
        private DataGridView Tabla;
        private DataGridViewTextBoxColumn columna18;
        private DataGridViewTextBoxColumn columna19;
        private DataGridViewTextBoxColumn columna20;
        private DataGridViewTextBoxColumn columna21;
        private DataGridViewTextBoxColumn columna22;
        private DataGridViewTextBoxColumn columna23;
        private DataGridViewTextBoxColumn columna24;
        private DataGridViewTextBoxColumn columna25;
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
        private ComboBox tipo;
        private Label label9;
        private ComboBox lote;
        private Label label10;
        private TextBox destino;
        private Label label11;
        private TextBox nota;
        private GroupBox groupbox12;
        private TableLayoutPanel derecha;
        private Label label13;
        private NumericUpDown oro;
        private Label label14;
        private NumericUpDown tostado;
        private Label label15;
        private NumericUpDown temp1;
        private Label label16;
        private NumericUpDown temp2;
        private Label lblMerma;
        private TextBox txtMerma;
        private Label label17;
        private NumericUpDown minutos;
    }
}
