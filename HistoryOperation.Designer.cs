namespace BiogasSystem
{
    partial class HistoryOperation
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlLeft = new Panel();
            button3 = new Button();
            btnMenu = new Button();
            button4 = new Button();
            button8 = new Button();
            button9 = new Button();
            pnlTop = new Panel();
            lblTitle = new Label();
            panel1 = new Panel();
            button2 = new Button();
            cmbWasteType = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker1 = new DateTimePicker();
            label2 = new Label();
            label1 = new Label();
            button1 = new Button();
            textBox1 = new TextBox();
            panel2 = new Panel();
            lblFilters = new Label();
            label5 = new Label();
            dataGridView1 = new DataGridView();
            Input_id = new DataGridViewTextBoxColumn();
            Date = new DataGridViewTextBoxColumn();
            Tank_Name = new DataGridViewTextBoxColumn();
            Waste_Type = new DataGridViewTextBoxColumn();
            Weight = new DataGridViewTextBoxColumn();
            pnlLeft.SuspendLayout();
            pnlTop.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.SeaGreen;
            pnlLeft.Controls.Add(button3);
            pnlLeft.Controls.Add(btnMenu);
            pnlLeft.Controls.Add(button4);
            pnlLeft.Controls.Add(button8);
            pnlLeft.Controls.Add(button9);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(327, 655);
            pnlLeft.TabIndex = 0;
            // 
            // button3
            // 
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.White;
            button3.Location = new Point(55, 601);
            button3.Margin = new Padding(4);
            button3.Name = "button3";
            button3.Size = new Size(129, 41);
            button3.TabIndex = 11;
            button3.Text = "➜  Logout";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // btnMenu
            // 
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.ForeColor = Color.White;
            btnMenu.Location = new Point(55, 24);
            btnMenu.Margin = new Padding(4);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(129, 41);
            btnMenu.TabIndex = 4;
            btnMenu.Text = "☰   Menu";
            btnMenu.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.ForeColor = Color.White;
            button4.Location = new Point(43, 73);
            button4.Margin = new Padding(4);
            button4.Name = "button4";
            button4.Size = new Size(190, 41);
            button4.TabIndex = 5;
            button4.Text = " 📊  Dashboard";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button8
            // 
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatStyle = FlatStyle.Flat;
            button8.ForeColor = Color.White;
            button8.Location = new Point(33, 144);
            button8.Margin = new Padding(4);
            button8.Name = "button8";
            button8.Size = new Size(190, 41);
            button8.TabIndex = 9;
            button8.Text = "📄 Reports";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // button9
            // 
            button9.FlatAppearance.BorderSize = 0;
            button9.FlatStyle = FlatStyle.Flat;
            button9.ForeColor = Color.White;
            button9.Location = new Point(55, 215);
            button9.Margin = new Padding(4);
            button9.Name = "button9";
            button9.Size = new Size(129, 41);
            button9.TabIndex = 10;
            button9.Text = "🕒 History";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.LightGray;
            pnlTop.Controls.Add(lblTitle);
            pnlTop.ForeColor = SystemColors.ActiveCaptionText;
            pnlTop.Location = new Point(336, 0);
            pnlTop.Margin = new Padding(4);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1321, 91);
            pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(21, 13);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(322, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Historical Operations Lookup";
            // 
            // panel1
            // 
            panel1.Controls.Add(button2);
            panel1.Controls.Add(cmbWasteType);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(dateTimePicker2);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(336, 99);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(283, 609);
            panel1.TabIndex = 1;
            // 
            // button2
            // 
            button2.BackColor = Color.SeaGreen;
            button2.Location = new Point(21, 414);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(242, 50);
            button2.TabIndex = 10;
            button2.Text = "Apply Filter";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // cmbWasteType
            // 
            cmbWasteType.FormattingEnabled = true;
            cmbWasteType.Location = new Point(21, 347);
            cmbWasteType.Margin = new Padding(4);
            cmbWasteType.Name = "cmbWasteType";
            cmbWasteType.Size = new Size(240, 36);
            cmbWasteType.TabIndex = 9;
            cmbWasteType.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(4, 300);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(111, 28);
            label4.TabIndex = 8;
            label4.Text = "Waste Type";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 234);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(32, 28);
            label3.TabIndex = 7;
            label3.Text = "To";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Format = DateTimePickerFormat.Short;
            dateTimePicker2.Location = new Point(88, 234);
            dateTimePicker2.Margin = new Padding(4);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(165, 34);
            dateTimePicker2.TabIndex = 6;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(88, 167);
            dateTimePicker1.Margin = new Padding(4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(165, 34);
            dateTimePicker1.TabIndex = 5;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 174);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(58, 28);
            label2.TabIndex = 4;
            label2.Text = "From";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(4, 129);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(122, 28);
            label1.TabIndex = 3;
            label1.Text = "Data Range :";
            // 
            // button1
            // 
            button1.Location = new Point(220, 69);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(43, 38);
            button1.TabIndex = 2;
            button1.Text = "🔍";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(4, 69);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(221, 34);
            textBox1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightGray;
            panel2.Controls.Add(lblFilters);
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(4);
            panel2.Name = "panel2";
            panel2.Size = new Size(283, 60);
            panel2.TabIndex = 0;
            // 
            // lblFilters
            // 
            lblFilters.AutoSize = true;
            lblFilters.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFilters.Location = new Point(21, 13);
            lblFilters.Margin = new Padding(4, 0, 4, 0);
            lblFilters.Name = "lblFilters";
            lblFilters.Size = new Size(48, 20);
            lblFilters.TabIndex = 0;
            lblFilters.Text = "Filters";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(627, 95);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(116, 20);
            label5.TabIndex = 2;
            label5.Text = "Filtered Records";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Input_id, Date, Tank_Name, Waste_Type, Weight });
            dataGridView1.Location = new Point(627, 119);
            dataGridView1.Margin = new Padding(4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(760, 557);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Input_id
            // 
            Input_id.DataPropertyName = "Input_id";
            Input_id.HeaderText = "Input_id";
            Input_id.Name = "Input_id";
            // 
            // Date
            // 
            Date.DataPropertyName = "Date";
            Date.HeaderText = "Date";
            Date.Name = "Date";
            // 
            // Tank_Name
            // 
            Tank_Name.HeaderText = "Tank Name";
            Tank_Name.Name = "Tank_Name";
            // 
            // Waste_Type
            // 
            Waste_Type.DataPropertyName = "Waste_Type";
            Waste_Type.HeaderText = "Waste Type";
            Waste_Type.Name = "Waste_Type";
            // 
            // Weight
            // 
            Weight.DataPropertyName = "Weight";
            Weight.HeaderText = "Weight kg";
            Weight.Name = "Weight";
            // 
            // HistoryOperation
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1401, 655);
            Controls.Add(dataGridView1);
            Controls.Add(label5);
            Controls.Add(panel1);
            Controls.Add(pnlTop);
            Controls.Add(pnlLeft);
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "HistoryOperation";
            Text = "HistoryOperation";
            Load += HistoryOperation_Load;
            pnlLeft.ResumeLayout(false);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlLeft;
        private Panel pnlTop;
        private Label lblTitle;
        private Panel panel1;
        private Panel panel2;
        private Label lblFilters;
        private Button button1;
        private Label label4;
        private Label label3;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker1;
        private Label label2;
        private Label label1;
        private ComboBox cmbWasteType;
        private Button button2;
        private Label label5;
        private DataGridView dataGridView1;
        private Button btnMenu;
        private Button button4;
        private Button button8;
        private Button button9;
        private Button button3;
        private TextBox textBox1;
        private DataGridViewTextBoxColumn Input_id;
        private DataGridViewTextBoxColumn Date;
        private DataGridViewTextBoxColumn Tank_Name;
        private DataGridViewTextBoxColumn Waste_Type;
        private DataGridViewTextBoxColumn Weight;
    }
}