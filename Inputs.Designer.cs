namespace BiogasSystem
{
    partial class Inputs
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            label4 = new Label();
            label1 = new Label();
            panel1 = new Panel();
            btnSaveFeeding = new Button();
            dtpFeedingDate = new DateTimePicker();
            txtWeight = new TextBox();
            cmbWasteType = new ComboBox();
            cmbTank = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            dgvFeedingHistor = new DataGridView();
            date = new DataGridViewTextBoxColumn();
            tank_name = new DataGridViewTextBoxColumn();
            waste_type = new DataGridViewTextBoxColumn();
            quantity_kg = new DataGridViewTextBoxColumn();
            panelSidebar = new Panel();
            btnMenu = new Button();
            btnUsers = new Button();
            btnTanks = new Button();
            btnReports = new Button();
            btnLogout = new Button();
            btnHistory = new Button();
            btnInputs = new Button();
            btnDashboard = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFeedingHistor).BeginInit();
            panelSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // label4
            // 
            label4.BackColor = Color.FromArgb(224, 224, 224);
            label4.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(314, 9);
            label4.Name = "label4";
            label4.Size = new Size(1113, 55);
            label4.TabIndex = 8;
            label4.Text = "Bio Pulse - Daily Feeding Log";
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(224, 224, 224);
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(314, 104);
            label1.Name = "label1";
            label1.Size = new Size(1113, 44);
            label1.TabIndex = 9;
            label1.Text = "New Feeding Entry";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnSaveFeeding);
            panel1.Controls.Add(dtpFeedingDate);
            panel1.Controls.Add(txtWeight);
            panel1.Controls.Add(cmbWasteType);
            panel1.Controls.Add(cmbTank);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(314, 168);
            panel1.Name = "panel1";
            panel1.Size = new Size(1113, 277);
            panel1.TabIndex = 10;
            // 
            // btnSaveFeeding
            // 
            btnSaveFeeding.BackColor = Color.SeaGreen;
            btnSaveFeeding.Location = new Point(33, 217);
            btnSaveFeeding.Name = "btnSaveFeeding";
            btnSaveFeeding.Size = new Size(969, 57);
            btnSaveFeeding.TabIndex = 8;
            btnSaveFeeding.Text = "Save Feeding Log";
            btnSaveFeeding.UseVisualStyleBackColor = false;
            btnSaveFeeding.Click += btnSaveFeeding_Click;
            // 
            // dtpFeedingDate
            // 
            dtpFeedingDate.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            dtpFeedingDate.Format = DateTimePickerFormat.Custom;
            dtpFeedingDate.Location = new Point(33, 167);
            dtpFeedingDate.Name = "dtpFeedingDate";
            dtpFeedingDate.ShowUpDown = true;
            dtpFeedingDate.Size = new Size(237, 34);
            dtpFeedingDate.TabIndex = 7;
            // 
            // txtWeight
            // 
            txtWeight.Location = new Point(769, 61);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(233, 34);
            txtWeight.TabIndex = 6;
            // 
            // cmbWasteType
            // 
            cmbWasteType.FormattingEnabled = true;
            cmbWasteType.Location = new Point(394, 59);
            cmbWasteType.Name = "cmbWasteType";
            cmbWasteType.Size = new Size(237, 36);
            cmbWasteType.TabIndex = 5;
            // 
            // cmbTank
            // 
            cmbTank.FormattingEnabled = true;
            cmbTank.Location = new Point(33, 59);
            cmbTank.Name = "cmbTank";
            cmbTank.Size = new Size(237, 36);
            cmbTank.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(33, 125);
            label6.Name = "label6";
            label6.Size = new Size(152, 28);
            label6.TabIndex = 3;
            label6.Text = "DateTimePicker ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(767, 27);
            label5.Name = "label5";
            label5.Size = new Size(102, 28);
            label5.TabIndex = 2;
            label5.Text = "Weight kg";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(394, 17);
            label3.Name = "label3";
            label3.Size = new Size(111, 28);
            label3.TabIndex = 1;
            label3.Text = "Waste Type";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 17);
            label2.Name = "label2";
            label2.Size = new Size(108, 28);
            label2.TabIndex = 0;
            label2.Text = "Select Tank";
            // 
            // dgvFeedingHistor
            // 
            dgvFeedingHistor.AllowUserToAddRows = false;
            dgvFeedingHistor.AllowUserToDeleteRows = false;
            dgvFeedingHistor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFeedingHistor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFeedingHistor.Columns.AddRange(new DataGridViewColumn[] { date, tank_name, waste_type, quantity_kg });
            dgvFeedingHistor.Location = new Point(314, 461);
            dgvFeedingHistor.MultiSelect = false;
            dgvFeedingHistor.Name = "dgvFeedingHistor";
            dgvFeedingHistor.ReadOnly = true;
            dgvFeedingHistor.RowHeadersVisible = false;
            dgvFeedingHistor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFeedingHistor.Size = new Size(1113, 318);
            dgvFeedingHistor.TabIndex = 11;
            // 
            // date
            // 
            date.DataPropertyName = "date";
            dataGridViewCellStyle1.Format = "dd/MM/yyyy HH:mm:ss";
            date.DefaultCellStyle = dataGridViewCellStyle1;
            date.HeaderText = "Date ";
            date.Name = "date";
            date.ReadOnly = true;
            // 
            // tank_name
            // 
            tank_name.DataPropertyName = "tank_name";
            tank_name.HeaderText = "Tank Name";
            tank_name.Name = "tank_name";
            tank_name.ReadOnly = true;
            // 
            // waste_type
            // 
            waste_type.DataPropertyName = "waste_type";
            waste_type.HeaderText = "Waste Type";
            waste_type.Name = "waste_type";
            waste_type.ReadOnly = true;
            // 
            // quantity_kg
            // 
            quantity_kg.DataPropertyName = "quantity_kg";
            quantity_kg.HeaderText = "Weight kg";
            quantity_kg.Name = "quantity_kg";
            quantity_kg.ReadOnly = true;
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.SeaGreen;
            panelSidebar.Controls.Add(btnMenu);
            panelSidebar.Controls.Add(btnUsers);
            panelSidebar.Controls.Add(btnTanks);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.Controls.Add(btnHistory);
            panelSidebar.Controls.Add(btnInputs);
            panelSidebar.Controls.Add(btnDashboard);
            panelSidebar.Location = new Point(-1, 1);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(309, 778);
            panelSidebar.TabIndex = 12;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = Color.SeaGreen;
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnMenu.ForeColor = Color.White;
            btnMenu.Location = new Point(23, 41);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(156, 41);
            btnMenu.TabIndex = 11;
            btnMenu.Text = "☰  Menu ";
            btnMenu.TextAlign = ContentAlignment.TopLeft;
            btnMenu.UseVisualStyleBackColor = false;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = Color.SeaGreen;
            btnUsers.FlatAppearance.BorderSize = 0;
            btnUsers.FlatStyle = FlatStyle.Flat;
            btnUsers.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnUsers.ForeColor = Color.White;
            btnUsers.Location = new Point(14, 189);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(191, 38);
            btnUsers.TabIndex = 10;
            btnUsers.Text = " 👥 Users";
            btnUsers.TextAlign = ContentAlignment.TopLeft;
            btnUsers.UseVisualStyleBackColor = false;
            // 
            // btnTanks
            // 
            btnTanks.BackColor = Color.SeaGreen;
            btnTanks.FlatAppearance.BorderSize = 0;
            btnTanks.FlatStyle = FlatStyle.Flat;
            btnTanks.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnTanks.ForeColor = Color.White;
            btnTanks.Location = new Point(23, 265);
            btnTanks.Name = "btnTanks";
            btnTanks.Size = new Size(191, 38);
            btnTanks.TabIndex = 9;
            btnTanks.Text = "🛢️ Tanks";
            btnTanks.TextAlign = ContentAlignment.TopLeft;
            btnTanks.UseVisualStyleBackColor = false;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.SeaGreen;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(23, 414);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(191, 62);
            btnReports.TabIndex = 8;
            btnReports.Text = "📄  Reports";
            btnReports.TextAlign = ContentAlignment.TopLeft;
            btnReports.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnReports.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.SeaGreen;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(32, 578);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(191, 38);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "➜ Logout";
            btnLogout.TextAlign = ContentAlignment.TopLeft;
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnHistory
            // 
            btnHistory.BackColor = Color.SeaGreen;
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnHistory.ForeColor = Color.White;
            btnHistory.Location = new Point(23, 491);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(191, 53);
            btnHistory.TabIndex = 6;
            btnHistory.Text = " 🕒 History";
            btnHistory.TextAlign = ContentAlignment.TopLeft;
            btnHistory.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHistory.UseVisualStyleBackColor = false;
            // 
            // btnInputs
            // 
            btnInputs.BackColor = Color.SeaGreen;
            btnInputs.FlatAppearance.BorderSize = 0;
            btnInputs.FlatStyle = FlatStyle.Flat;
            btnInputs.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnInputs.ForeColor = Color.White;
            btnInputs.Location = new Point(32, 343);
            btnInputs.Name = "btnInputs";
            btnInputs.Size = new Size(191, 38);
            btnInputs.TabIndex = 5;
            btnInputs.Text = "⬇️ Inputs";
            btnInputs.TextAlign = ContentAlignment.TopLeft;
            btnInputs.UseVisualStyleBackColor = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.SeaGreen;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnDashboard.ForeColor = SystemColors.ButtonFace;
            btnDashboard.Location = new Point(14, 113);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(191, 38);
            btnDashboard.TabIndex = 4;
            btnDashboard.Text = " 📊 Dashboard ";
            btnDashboard.TextAlign = ContentAlignment.TopLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // Inputs
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1439, 782);
            Controls.Add(panelSidebar);
            Controls.Add(dgvFeedingHistor);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(label4);
            Name = "Inputs";
            Text = "Inputs";
            Load += Inputs_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFeedingHistor).EndInit();
            panelSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label4;
        private Label label1;
        private Panel panel1;
        private ComboBox cmbTank;
        private Label label6;
        private Label label5;
        private Label label3;
        private Label label2;
        private TextBox txtWeight;
        private ComboBox cmbWasteType;
        private DateTimePicker dtpFeedingDate;
        private Button btnSaveFeeding;
        private DataGridView dgvFeedingHistor;
        private DataGridViewTextBoxColumn date;
        private DataGridViewTextBoxColumn tank_name;
        private DataGridViewTextBoxColumn waste_type;
        private DataGridViewTextBoxColumn quantity_kg;
        private Panel panelSidebar;
        private Button btnMenu;
        private Button btnUsers;
        private Button btnTanks;
        private Button btnReports;
        private Button btnLogout;
        private Button btnHistory;
        private Button btnInputs;
        private Button btnDashboard;
    }
}