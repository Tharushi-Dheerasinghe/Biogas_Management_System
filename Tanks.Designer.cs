namespace BiogasSystem
{
    partial class Tanks
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvTanks = new DataGridView();
            tank_id = new DataGridViewTextBoxColumn();
            tank_name = new DataGridViewTextBoxColumn();
            capacity_m3 = new DataGridViewTextBoxColumn();
            location = new DataGridViewTextBoxColumn();
            panelInput = new Panel();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            btnSave = new Button();
            txtLocation = new TextBox();
            txtCapacity = new TextBox();
            txtTankName = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label4 = new Label();
            panelSidebar = new Panel();
            gasprogas = new Button();
            btnMenu = new Button();
            btnUsers = new Button();
            btnTanks = new Button();
            btnReports = new Button();
            btnLogout = new Button();
            btnHistory = new Button();
            btnInputs = new Button();
            btnDashboard = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTanks).BeginInit();
            panelInput.SuspendLayout();
            panelSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // dgvTanks
            // 
            dgvTanks.AllowUserToAddRows = false;
            dgvTanks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTanks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTanks.Columns.AddRange(new DataGridViewColumn[] { tank_id, tank_name, capacity_m3, location });
            dgvTanks.Location = new Point(314, 87);
            dgvTanks.Name = "dgvTanks";
            dgvTanks.RowHeadersVisible = false;
            dgvTanks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTanks.Size = new Size(776, 640);
            dgvTanks.TabIndex = 0;
            dgvTanks.CellClick += dgvTanks_CellClick;
            // 
            // tank_id
            // 
            tank_id.DataPropertyName = "tank_id";
            tank_id.HeaderText = "TankID";
            tank_id.Name = "tank_id";
            // 
            // tank_name
            // 
            tank_name.DataPropertyName = "tank_name";
            tank_name.HeaderText = "TankName";
            tank_name.Name = "tank_name";
            // 
            // capacity_m3
            // 
            capacity_m3.DataPropertyName = "capacity_m3";
            capacity_m3.HeaderText = "Capacity m³";
            capacity_m3.Name = "capacity_m3";
            // 
            // location
            // 
            location.DataPropertyName = "location";
            location.HeaderText = "Location";
            location.Name = "location";
            // 
            // panelInput
            // 
            panelInput.BackColor = Color.FromArgb(224, 224, 224);
            panelInput.Controls.Add(btnUpdate);
            panelInput.Controls.Add(btnDelete);
            panelInput.Controls.Add(btnCancel);
            panelInput.Controls.Add(btnSave);
            panelInput.Controls.Add(txtLocation);
            panelInput.Controls.Add(txtCapacity);
            panelInput.Controls.Add(txtTankName);
            panelInput.Controls.Add(label3);
            panelInput.Controls.Add(label2);
            panelInput.Controls.Add(label1);
            panelInput.Location = new Point(1083, 84);
            panelInput.Margin = new Padding(0);
            panelInput.Name = "panelInput";
            panelInput.Size = new Size(316, 640);
            panelInput.TabIndex = 3;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.SteelBlue;
            btnUpdate.Location = new Point(173, 520);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(96, 45);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.IndianRed;
            btnDelete.Location = new Point(173, 587);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(96, 46);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Silver;
            btnCancel.Location = new Point(13, 587);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(87, 46);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SeaGreen;
            btnSave.Location = new Point(13, 520);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(87, 47);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(13, 450);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(243, 34);
            txtLocation.TabIndex = 5;
            // 
            // txtCapacity
            // 
            txtCapacity.Location = new Point(13, 295);
            txtCapacity.Name = "txtCapacity";
            txtCapacity.Size = new Size(243, 34);
            txtCapacity.TabIndex = 4;
            // 
            // txtTankName
            // 
            txtTankName.Location = new Point(13, 120);
            txtTankName.Name = "txtTankName";
            txtTankName.Size = new Size(243, 34);
            txtTankName.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 407);
            label3.Name = "label3";
            label3.Size = new Size(87, 28);
            label3.TabIndex = 2;
            label3.Text = "Location";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 248);
            label2.Name = "label2";
            label2.Size = new Size(116, 28);
            label2.TabIndex = 1;
            label2.Text = "Capacity m³";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 75);
            label1.Name = "label1";
            label1.Size = new Size(108, 28);
            label1.TabIndex = 0;
            label1.Text = "Tank Name";
            // 
            // label4
            // 
            label4.BackColor = Color.FromArgb(224, 224, 224);
            label4.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(283, 9);
            label4.Name = "label4";
            label4.Size = new Size(1113, 55);
            label4.TabIndex = 4;
            label4.Text = "Tank Registration";
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.SeaGreen;
            panelSidebar.Controls.Add(gasprogas);
            panelSidebar.Controls.Add(btnMenu);
            panelSidebar.Controls.Add(btnUsers);
            panelSidebar.Controls.Add(btnTanks);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.Controls.Add(btnHistory);
            panelSidebar.Controls.Add(btnInputs);
            panelSidebar.Controls.Add(btnDashboard);
            panelSidebar.Location = new Point(2, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(275, 778);
            panelSidebar.TabIndex = 7;
            // 
            // gasprogas
            // 
            gasprogas.FlatAppearance.BorderSize = 0;
            gasprogas.FlatStyle = FlatStyle.Flat;
            gasprogas.Font = new Font("Segoe UI", 14.25F);
            gasprogas.ForeColor = Color.White;
            gasprogas.Location = new Point(23, 448);
            gasprogas.Margin = new Padding(4, 5, 4, 5);
            gasprogas.Name = "gasprogas";
            gasprogas.Size = new Size(183, 62);
            gasprogas.TabIndex = 21;
            gasprogas.Text = "🔥 Gas production";
            gasprogas.TextAlign = ContentAlignment.MiddleLeft;
            gasprogas.UseVisualStyleBackColor = true;
            gasprogas.Click += gasprogas_Click;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = Color.SeaGreen;
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Segoe UI", 14.25F);
            btnMenu.ForeColor = Color.White;
            btnMenu.Location = new Point(23, 37);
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
            btnUsers.Font = new Font("Segoe UI", 14.25F);
            btnUsers.ForeColor = Color.White;
            btnUsers.Location = new Point(14, 149);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(191, 38);
            btnUsers.TabIndex = 10;
            btnUsers.Text = " 👥 Users";
            btnUsers.TextAlign = ContentAlignment.TopLeft;
            btnUsers.UseVisualStyleBackColor = false;
            btnUsers.Click += btnUsers_Click;
            // 
            // btnTanks
            // 
            btnTanks.BackColor = Color.SeaGreen;
            btnTanks.FlatAppearance.BorderSize = 0;
            btnTanks.FlatStyle = FlatStyle.Flat;
            btnTanks.Font = new Font("Segoe UI", 14.25F);
            btnTanks.ForeColor = Color.White;
            btnTanks.Location = new Point(23, 205);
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
            btnReports.Font = new Font("Segoe UI", 14.25F);
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(14, 330);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(191, 51);
            btnReports.TabIndex = 8;
            btnReports.Text = "📄  Reports";
            btnReports.TextAlign = ContentAlignment.TopLeft;
            btnReports.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.SeaGreen;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 14.25F);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(23, 709);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(191, 38);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "➜ Logout";
            btnLogout.TextAlign = ContentAlignment.TopLeft;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnHistory
            // 
            btnHistory.BackColor = Color.SeaGreen;
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Segoe UI", 14.25F);
            btnHistory.ForeColor = Color.White;
            btnHistory.Location = new Point(14, 387);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(191, 53);
            btnHistory.TabIndex = 6;
            btnHistory.Text = " 🕒 History";
            btnHistory.TextAlign = ContentAlignment.TopLeft;
            btnHistory.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHistory.UseVisualStyleBackColor = false;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnInputs
            // 
            btnInputs.BackColor = Color.SeaGreen;
            btnInputs.FlatAppearance.BorderSize = 0;
            btnInputs.FlatStyle = FlatStyle.Flat;
            btnInputs.Font = new Font("Segoe UI", 14.25F);
            btnInputs.ForeColor = Color.White;
            btnInputs.Location = new Point(23, 266);
            btnInputs.Name = "btnInputs";
            btnInputs.Size = new Size(191, 38);
            btnInputs.TabIndex = 5;
            btnInputs.Text = "⬇️ Inputs";
            btnInputs.TextAlign = ContentAlignment.TopLeft;
            btnInputs.UseVisualStyleBackColor = false;
            btnInputs.Click += btnInputs_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.SeaGreen;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 14.25F);
            btnDashboard.ForeColor = SystemColors.ButtonFace;
            btnDashboard.Location = new Point(14, 94);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(191, 38);
            btnDashboard.TabIndex = 4;
            btnDashboard.Text = " 📊 Dashboard ";
            btnDashboard.TextAlign = ContentAlignment.TopLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // Tanks
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1411, 759);
            Controls.Add(panelSidebar);
            Controls.Add(label4);
            Controls.Add(panelInput);
            Controls.Add(dgvTanks);
            MaximizeBox = false;
            MdiChildrenMinimizedAnchorBottom = false;
            Name = "Tanks";
            Text = "Tanks";
            Load += Tanks_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTanks).EndInit();
            panelInput.ResumeLayout(false);
            panelInput.PerformLayout();
            panelSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvTanks;
        private Panel panelInput;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtLocation;
        private TextBox txtCapacity;
        private TextBox txtTankName;
        private Button btnCancel;
        private Button btnSave;
        private Button btnDelete;
        private DataGridViewTextBoxColumn tank_id;
        private DataGridViewTextBoxColumn tank_name;
        private DataGridViewTextBoxColumn capacity_m3;
        private DataGridViewTextBoxColumn location;
        private Button btnUpdate;
        private Label label4;
        private Panel panelSidebar;
        private Button btnMenu;
        private Button btnUsers;
        private Button btnTanks;
        private Button btnReports;
        private Button btnLogout;
        private Button btnHistory;
        private Button btnInputs;
        private Button btnDashboard;
        private Button gasprogas;
    }
}
