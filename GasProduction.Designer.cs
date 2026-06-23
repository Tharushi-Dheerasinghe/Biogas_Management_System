namespace BiogasSystem
{
    partial class GasProduction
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
            panelInput = new Panel();
            btnSaveReading1 = new Button();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            txtGasVolume = new TextBox();
            lblGasVolume = new Label();
            txtMethane = new TextBox();
            txtHumidity = new TextBox();
            lblMethane = new Label();
            lblTemperature = new Label();
            txtTemperature = new TextBox();
            lblHumidity = new Label();
            btnSaveReading = new Button();
            lblSelectTank = new Label();
            cmbTank = new ComboBox();
            pnlSideMenu = new Panel();
            button7 = new Button();
            gasprologout = new Button();
            gasprogas = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button10 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            panel1 = new Panel();
            label1 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            dgvReadings = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            lblLogTitle = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            label2 = new Label();
            panelInput.SuspendLayout();
            pnlSideMenu.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReadings).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panelInput
            // 
            panelInput.Controls.Add(btnSaveReading1);
            panelInput.Controls.Add(lblDate);
            panelInput.Controls.Add(dtpDate);
            panelInput.Controls.Add(txtGasVolume);
            panelInput.Controls.Add(lblGasVolume);
            panelInput.Controls.Add(txtMethane);
            panelInput.Controls.Add(txtHumidity);
            panelInput.Controls.Add(lblMethane);
            panelInput.Controls.Add(lblTemperature);
            panelInput.Controls.Add(txtTemperature);
            panelInput.Controls.Add(lblHumidity);
            panelInput.Controls.Add(btnSaveReading);
            panelInput.Controls.Add(lblSelectTank);
            panelInput.Controls.Add(cmbTank);
            panelInput.Location = new Point(218, 169);
            panelInput.Margin = new Padding(4, 5, 4, 5);
            panelInput.Name = "panelInput";
            panelInput.Size = new Size(492, 998);
            panelInput.TabIndex = 0;
            // 
            // btnSaveReading1
            // 
            btnSaveReading1.BackColor = Color.SeaGreen;
            btnSaveReading1.ForeColor = SystemColors.ButtonHighlight;
            btnSaveReading1.Location = new Point(117, 481);
            btnSaveReading1.Name = "btnSaveReading1";
            btnSaveReading1.Size = new Size(114, 44);
            btnSaveReading1.TabIndex = 14;
            btnSaveReading1.Text = "Add";
            btnSaveReading1.UseVisualStyleBackColor = false;
            btnSaveReading1.Click += btnSaveReading1_Click;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(19, 77);
            lblDate.Margin = new Padding(4, 0, 4, 0);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(108, 17);
            lblDate.TabIndex = 3;
            lblDate.Text = "DateTimePicker";
            // 
            // dtpDate
            // 
            dtpDate.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDate.Location = new Point(19, 112);
            dtpDate.Margin = new Padding(4, 5, 4, 5);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(436, 23);
            dtpDate.TabIndex = 7;
            // 
            // txtGasVolume
            // 
            txtGasVolume.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtGasVolume.Location = new Point(19, 187);
            txtGasVolume.Margin = new Padding(4, 5, 4, 5);
            txtGasVolume.Name = "txtGasVolume";
            txtGasVolume.Size = new Size(436, 23);
            txtGasVolume.TabIndex = 8;
            // 
            // lblGasVolume
            // 
            lblGasVolume.AutoSize = true;
            lblGasVolume.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGasVolume.Location = new Point(19, 154);
            lblGasVolume.Margin = new Padding(4, 0, 4, 0);
            lblGasVolume.Name = "lblGasVolume";
            lblGasVolume.Size = new Size(115, 17);
            lblGasVolume.TabIndex = 4;
            lblGasVolume.Text = "Gas Volume (m³)";
            lblGasVolume.Click += label2_Click;
            // 
            // txtMethane
            // 
            txtMethane.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMethane.Location = new Point(19, 265);
            txtMethane.Margin = new Padding(4, 5, 4, 5);
            txtMethane.Name = "txtMethane";
            txtMethane.Size = new Size(436, 23);
            txtMethane.TabIndex = 9;
            // 
            // txtHumidity
            // 
            txtHumidity.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHumidity.Location = new Point(19, 331);
            txtHumidity.Margin = new Padding(4, 5, 4, 5);
            txtHumidity.Name = "txtHumidity";
            txtHumidity.Size = new Size(436, 23);
            txtHumidity.TabIndex = 10;
            // 
            // lblMethane
            // 
            lblMethane.AutoSize = true;
            lblMethane.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMethane.Location = new Point(25, 230);
            lblMethane.Margin = new Padding(4, 0, 4, 0);
            lblMethane.Name = "lblMethane";
            lblMethane.Size = new Size(143, 17);
            lblMethane.TabIndex = 5;
            lblMethane.Text = "Methane % (optional)";
            // 
            // lblTemperature
            // 
            lblTemperature.AutoSize = true;
            lblTemperature.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTemperature.Location = new Point(25, 381);
            lblTemperature.Margin = new Padding(4, 0, 4, 0);
            lblTemperature.Name = "lblTemperature";
            lblTemperature.Size = new Size(154, 17);
            lblTemperature.TabIndex = 11;
            lblTemperature.Text = "Temperature (optional)";
            // 
            // txtTemperature
            // 
            txtTemperature.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTemperature.Location = new Point(19, 403);
            txtTemperature.Margin = new Padding(4, 5, 4, 5);
            txtTemperature.Name = "txtTemperature";
            txtTemperature.Size = new Size(434, 23);
            txtTemperature.TabIndex = 12;
            // 
            // lblHumidity
            // 
            lblHumidity.AutoSize = true;
            lblHumidity.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHumidity.Location = new Point(19, 309);
            lblHumidity.Margin = new Padding(4, 0, 4, 0);
            lblHumidity.Name = "lblHumidity";
            lblHumidity.Size = new Size(126, 17);
            lblHumidity.TabIndex = 6;
            lblHumidity.Text = "Humidity (optional)";
            // 
            // btnSaveReading
            // 
            btnSaveReading.BackColor = Color.SeaGreen;
            btnSaveReading.FlatStyle = FlatStyle.Flat;
            btnSaveReading.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveReading.Location = new Point(23, 886);
            btnSaveReading.Margin = new Padding(4, 5, 4, 5);
            btnSaveReading.Name = "btnSaveReading";
            btnSaveReading.Size = new Size(437, 54);
            btnSaveReading.TabIndex = 13;
            btnSaveReading.Text = "Save Reading";
            btnSaveReading.UseVisualStyleBackColor = false;
            btnSaveReading.Click += btnSaveReading_Click;
            // 
            // lblSelectTank
            // 
            lblSelectTank.AutoSize = true;
            lblSelectTank.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSelectTank.Location = new Point(19, 13);
            lblSelectTank.Margin = new Padding(4, 0, 4, 0);
            lblSelectTank.Name = "lblSelectTank";
            lblSelectTank.Size = new Size(83, 17);
            lblSelectTank.TabIndex = 1;
            lblSelectTank.Text = "Select Tank";
            // 
            // cmbTank
            // 
            cmbTank.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbTank.FormattingEnabled = true;
            cmbTank.Location = new Point(19, 43);
            cmbTank.Margin = new Padding(4, 5, 4, 5);
            cmbTank.Name = "cmbTank";
            cmbTank.Size = new Size(436, 25);
            cmbTank.TabIndex = 2;
            cmbTank.SelectedIndexChanged += cmbTank_SelectedIndexChanged;
            // 
            // pnlSideMenu
            // 
            pnlSideMenu.BackColor = Color.SeaGreen;
            pnlSideMenu.Controls.Add(button7);
            pnlSideMenu.Controls.Add(gasprologout);
            pnlSideMenu.Controls.Add(gasprogas);
            pnlSideMenu.Controls.Add(button6);
            pnlSideMenu.Controls.Add(button5);
            pnlSideMenu.Controls.Add(button4);
            pnlSideMenu.Controls.Add(button10);
            pnlSideMenu.Controls.Add(button3);
            pnlSideMenu.Controls.Add(button2);
            pnlSideMenu.Controls.Add(button1);
            pnlSideMenu.Dock = DockStyle.Left;
            pnlSideMenu.Location = new Point(0, 0);
            pnlSideMenu.Margin = new Padding(4, 5, 4, 5);
            pnlSideMenu.Name = "pnlSideMenu";
            pnlSideMenu.Size = new Size(200, 756);
            pnlSideMenu.TabIndex = 15;
            // 
            // button7
            // 
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button7.ForeColor = Color.White;
            button7.Location = new Point(63, 1120);
            button7.Margin = new Padding(4, 5, 4, 5);
            button7.Name = "button7";
            button7.Size = new Size(161, 66);
            button7.TabIndex = 20;
            button7.Text = "➜ Logout";
            button7.TextAlign = ContentAlignment.MiddleLeft;
            button7.UseVisualStyleBackColor = true;
            // 
            // gasprologout
            // 
            gasprologout.FlatAppearance.BorderSize = 0;
            gasprologout.FlatStyle = FlatStyle.Flat;
            gasprologout.Font = new Font("Segoe UI", 14.25F);
            gasprologout.ForeColor = Color.White;
            gasprologout.Location = new Point(0, 650);
            gasprologout.Margin = new Padding(4, 5, 4, 5);
            gasprologout.Name = "gasprologout";
            gasprologout.Size = new Size(161, 54);
            gasprologout.TabIndex = 19;
            gasprologout.Text = " ➜ Logout ";
            gasprologout.TextAlign = ContentAlignment.MiddleLeft;
            gasprologout.UseVisualStyleBackColor = true;
            gasprologout.Click += gasprologout_Click;
            // 
            // gasprogas
            // 
            gasprogas.FlatAppearance.BorderSize = 0;
            gasprogas.FlatStyle = FlatStyle.Flat;
            gasprogas.Font = new Font("Segoe UI", 14.25F);
            gasprogas.ForeColor = Color.White;
            gasprogas.Location = new Point(13, 440);
            gasprogas.Margin = new Padding(4, 5, 4, 5);
            gasprogas.Name = "gasprogas";
            gasprogas.Size = new Size(183, 88);
            gasprogas.TabIndex = 19;
            gasprogas.Text = "🔥 Gas production";
            gasprogas.TextAlign = ContentAlignment.MiddleLeft;
            gasprogas.UseVisualStyleBackColor = true;
            gasprogas.Click += gasprogas_Click;
            // 
            // button6
            // 
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 14.25F);
            button6.ForeColor = Color.White;
            button6.Location = new Point(13, 403);
            button6.Margin = new Padding(4, 5, 4, 5);
            button6.Name = "button6";
            button6.Size = new Size(161, 54);
            button6.TabIndex = 19;
            button6.Text = "🕒 History";
            button6.TextAlign = ContentAlignment.MiddleLeft;
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 14.25F);
            button5.ForeColor = Color.White;
            button5.Location = new Point(13, 338);
            button5.Margin = new Padding(4, 5, 4, 5);
            button5.Name = "button5";
            button5.Size = new Size(161, 54);
            button5.TabIndex = 18;
            button5.Text = "📄 Reports";
            button5.TextAlign = ContentAlignment.MiddleLeft;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 14.25F);
            button4.ForeColor = Color.White;
            button4.Location = new Point(13, 262);
            button4.Margin = new Padding(4, 5, 4, 5);
            button4.Name = "button4";
            button4.Size = new Size(161, 80);
            button4.TabIndex = 17;
            button4.Text = "⬇️ Inputs";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button10
            // 
            button10.FlatAppearance.BorderSize = 0;
            button10.FlatStyle = FlatStyle.Flat;
            button10.Font = new Font("Segoe UI", 14.25F);
            button10.ForeColor = Color.White;
            button10.Location = new Point(13, 201);
            button10.Margin = new Padding(4, 5, 4, 5);
            button10.Name = "button10";
            button10.Size = new Size(161, 74);
            button10.TabIndex = 16;
            button10.Text = "🛢️ Tanks";
            button10.TextAlign = ContentAlignment.MiddleLeft;
            button10.UseVisualStyleBackColor = true;
            button10.Click += button10_Click;
            // 
            // button3
            // 
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 14.25F);
            button3.ForeColor = Color.White;
            button3.Location = new Point(13, 139);
            button3.Margin = new Padding(4, 5, 4, 5);
            button3.Name = "button3";
            button3.Size = new Size(161, 65);
            button3.TabIndex = 10;
            button3.Text = "👥 Users";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 14.25F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(13, 69);
            button2.Margin = new Padding(4, 5, 4, 5);
            button2.Name = "button2";
            button2.Size = new Size(161, 78);
            button2.TabIndex = 9;
            button2.Text = " 📊 Dashboard \r\n";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 14.25F);
            button1.ForeColor = Color.White;
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(13, 30);
            button1.Margin = new Padding(4, 5, 4, 5);
            button1.Name = "button1";
            button1.Size = new Size(104, 41);
            button1.TabIndex = 8;
            button1.Text = "☰ Menu \r\n";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Silver;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(200, 0);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1326, 52);
            panel1.TabIndex = 16;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(4, 9);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(362, 26);
            label1.TabIndex = 0;
            label1.Text = "BioPulse - Log Gas Production Data";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(824, 219);
            flowLayoutPanel1.Margin = new Padding(4, 5, 4, 5);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1092, 998);
            flowLayoutPanel1.TabIndex = 17;
            // 
            // dgvReadings
            // 
            dgvReadings.AllowUserToAddRows = false;
            dgvReadings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReadings.Columns.AddRange(new DataGridViewColumn[] { Column2, Column1, Column3, Column4, Column5 });
            dgvReadings.Location = new Point(718, 167);
            dgvReadings.Margin = new Padding(4, 5, 4, 5);
            dgvReadings.Name = "dgvReadings";
            dgvReadings.RowHeadersWidth = 51;
            dgvReadings.RowTemplate.Height = 24;
            dgvReadings.Size = new Size(795, 990);
            dgvReadings.TabIndex = 3;
            dgvReadings.CellContentClick += dgvReadings_CellContentClick_2;
            // 
            // Column2
            // 
            Column2.HeaderText = "Tank";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column1
            // 
            Column1.HeaderText = "Date";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Gas Volume";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Methane %";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.HeaderText = "Status";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.Width = 125;
            // 
            // lblLogTitle
            // 
            lblLogTitle.AutoSize = true;
            lblLogTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLogTitle.Location = new Point(26, 18);
            lblLogTitle.Margin = new Padding(4, 0, 4, 0);
            lblLogTitle.Name = "lblLogTitle";
            lblLogTitle.Size = new Size(164, 20);
            lblLogTitle.TabIndex = 15;
            lblLogTitle.Text = "Recent Readings Log";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Silver;
            panel2.Controls.Add(lblLogTitle);
            panel2.Location = new Point(718, 69);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(1092, 90);
            panel2.TabIndex = 18;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Silver;
            panel3.Controls.Add(label2);
            panel3.Location = new Point(218, 71);
            panel3.Margin = new Padding(4, 5, 4, 5);
            panel3.Name = "panel3";
            panel3.Size = new Size(492, 88);
            panel3.TabIndex = 19;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Silver;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(82, 18);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(164, 20);
            label2.TabIndex = 15;
            label2.Text = "Recent Readings Log";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.Click += label2_Click_1;
            // 
            // GasProduction
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1526, 756);
            Controls.Add(dgvReadings);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel1);
            Controls.Add(pnlSideMenu);
            Controls.Add(panelInput);
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MdiChildrenMinimizedAnchorBottom = false;
            Name = "GasProduction";
            Text = "BioPulse - Gas Productiion Logging";
            Load += GasProduction_Load;
            panelInput.ResumeLayout(false);
            panelInput.PerformLayout();
            pnlSideMenu.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReadings).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelInput;
        private System.Windows.Forms.Label lblSelectTank;
        private System.Windows.Forms.ComboBox cmbTank;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblGasVolume;
        private System.Windows.Forms.Label lblMethane;
        private System.Windows.Forms.Label lblHumidity;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.TextBox txtGasVolume;
        private System.Windows.Forms.TextBox txtMethane;
        private System.Windows.Forms.TextBox txtHumidity;
        private System.Windows.Forms.Label lblTemperature;
        private System.Windows.Forms.TextBox txtTemperature;
        private System.Windows.Forms.Button btnSaveReading;
        private System.Windows.Forms.Panel pnlSideMenu;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dgvReadings;
        private System.Windows.Forms.Label lblLogTitle;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.Button button7;
        private Button gasprologout;
        private Button gasprogas;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private Button btnSaveReading1;
    }
}

