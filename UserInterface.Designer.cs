namespace BiogasSystem
{
    partial class UserInterface
    {
        private System.ComponentModel.IContainer components = null;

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
            pnlLeft = new Panel();
            gasprogas = new Button();
            btnMenu = new Button();
            btnLogout = new Button();
            btnDashboard = new Button();
            btnUsers = new Button();
            btnTanks = new Button();
            btnInputs = new Button();
            btnReports = new Button();
            btnHistory = new Button();
            pnlTop = new Panel();
            lblTitle = new Label();
            pnlRight = new Panel();
            confirmpwlbl = new Label();
            confirmpwtxt = new TextBox();
            label2 = new Label();
            fullnametxt = new TextBox();
            label1 = new Label();
            emailtxt = new TextBox();
            pnlBlank = new Panel();
            pnlAdd = new Panel();
            lblAdd = new Label();
            cmbRole = new ComboBox();
            lblUsername = new Label();
            lblPassword = new Label();
            lblRole = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            btnAdd = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dataGridView1 = new DataGridView();
            user_id = new DataGridViewTextBoxColumn();
            username = new DataGridViewTextBoxColumn();
            Full_Name = new DataGridViewTextBoxColumn();
            email = new DataGridViewTextBoxColumn();
            role = new DataGridViewTextBoxColumn();
            pnlLeft.SuspendLayout();
            pnlTop.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.SeaGreen;
            pnlLeft.Controls.Add(gasprogas);
            pnlLeft.Controls.Add(btnMenu);
            pnlLeft.Controls.Add(btnLogout);
            pnlLeft.Controls.Add(btnDashboard);
            pnlLeft.Controls.Add(btnUsers);
            pnlLeft.Controls.Add(btnTanks);
            pnlLeft.Controls.Add(btnInputs);
            pnlLeft.Controls.Add(btnReports);
            pnlLeft.Controls.Add(btnHistory);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(319, 770);
            pnlLeft.TabIndex = 0;
            // 
            // gasprogas
            // 
            gasprogas.FlatAppearance.BorderSize = 0;
            gasprogas.FlatStyle = FlatStyle.Flat;
            gasprogas.Font = new Font("Segoe UI", 14.25F);
            gasprogas.ForeColor = Color.White;
            gasprogas.Location = new Point(27, 384);
            gasprogas.Margin = new Padding(4, 5, 4, 5);
            gasprogas.Name = "gasprogas";
            gasprogas.Size = new Size(183, 88);
            gasprogas.TabIndex = 20;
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
            btnMenu.ForeColor = Color.White;
            btnMenu.Location = new Point(43, 41);
            btnMenu.Margin = new Padding(4);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(129, 41);
            btnMenu.TabIndex = 6;
            btnMenu.Text = "☰   Menu";
            btnMenu.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.SeaGreen;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(65, 713);
            btnLogout.Margin = new Padding(4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(129, 41);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "➜ Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(16, 90);
            btnDashboard.Margin = new Padding(4);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(219, 41);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = " 📊   Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnUsers
            // 
            btnUsers.FlatAppearance.BorderSize = 0;
            btnUsers.FlatStyle = FlatStyle.Flat;
            btnUsers.ForeColor = Color.White;
            btnUsers.Location = new Point(4, 139);
            btnUsers.Margin = new Padding(4);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(190, 41);
            btnUsers.TabIndex = 1;
            btnUsers.Text = " 👥    Users";
            btnUsers.UseVisualStyleBackColor = true;
            btnUsers.Click += btnUsers_Click;
            // 
            // btnTanks
            // 
            btnTanks.FlatAppearance.BorderSize = 0;
            btnTanks.FlatStyle = FlatStyle.Flat;
            btnTanks.ForeColor = Color.White;
            btnTanks.Location = new Point(0, 188);
            btnTanks.Margin = new Padding(4);
            btnTanks.Name = "btnTanks";
            btnTanks.Size = new Size(206, 41);
            btnTanks.TabIndex = 2;
            btnTanks.Text = "🛢️    Tanks";
            btnTanks.UseVisualStyleBackColor = true;
            btnTanks.Click += btnTanks_Click;
            // 
            // btnInputs
            // 
            btnInputs.FlatAppearance.BorderSize = 0;
            btnInputs.FlatStyle = FlatStyle.Flat;
            btnInputs.ForeColor = Color.White;
            btnInputs.Location = new Point(4, 237);
            btnInputs.Margin = new Padding(4);
            btnInputs.Name = "btnInputs";
            btnInputs.Size = new Size(206, 41);
            btnInputs.TabIndex = 3;
            btnInputs.Text = "⬇️     Inputs";
            btnInputs.UseVisualStyleBackColor = true;
            btnInputs.Click += btnInputs_Click;
            // 
            // btnReports
            // 
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(-7, 286);
            btnReports.Margin = new Padding(4);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(228, 41);
            btnReports.TabIndex = 4;
            btnReports.Text = "📄  Reports";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // btnHistory
            // 
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.ForeColor = Color.White;
            btnHistory.Location = new Point(6, 344);
            btnHistory.Margin = new Padding(4);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(205, 41);
            btnHistory.TabIndex = 5;
            btnHistory.Text = "🕒   History";
            btnHistory.UseVisualStyleBackColor = true;
            btnHistory.Click += btnHistory_Click;
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.LightGray;
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(319, 0);
            pnlTop.Margin = new Padding(4);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1342, 73);
            pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(22, 0);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(279, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "BioPulse - User Accounts";
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(confirmpwlbl);
            pnlRight.Controls.Add(confirmpwtxt);
            pnlRight.Controls.Add(label2);
            pnlRight.Controls.Add(fullnametxt);
            pnlRight.Controls.Add(label1);
            pnlRight.Controls.Add(emailtxt);
            pnlRight.Controls.Add(pnlBlank);
            pnlRight.Controls.Add(pnlAdd);
            pnlRight.Controls.Add(cmbRole);
            pnlRight.Controls.Add(lblUsername);
            pnlRight.Controls.Add(lblPassword);
            pnlRight.Controls.Add(lblRole);
            pnlRight.Controls.Add(txtUsername);
            pnlRight.Controls.Add(txtPassword);
            pnlRight.Controls.Add(btnSave);
            pnlRight.Controls.Add(btnCancel);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(1300, 73);
            pnlRight.Margin = new Padding(4);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(361, 697);
            pnlRight.TabIndex = 1;
            // 
            // confirmpwlbl
            // 
            confirmpwlbl.AutoSize = true;
            confirmpwlbl.Location = new Point(22, 381);
            confirmpwlbl.Margin = new Padding(4, 0, 4, 0);
            confirmpwlbl.Name = "confirmpwlbl";
            confirmpwlbl.Size = new Size(170, 28);
            confirmpwlbl.TabIndex = 14;
            confirmpwlbl.Text = "Confirm password";
            // 
            // confirmpwtxt
            // 
            confirmpwtxt.Location = new Point(22, 413);
            confirmpwtxt.Margin = new Padding(4);
            confirmpwtxt.Name = "confirmpwtxt";
            confirmpwtxt.Size = new Size(305, 34);
            confirmpwtxt.TabIndex = 15;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 164);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(100, 28);
            label2.TabIndex = 12;
            label2.Text = "Full Name";
            // 
            // fullnametxt
            // 
            fullnametxt.Location = new Point(19, 203);
            fullnametxt.Margin = new Padding(4);
            fullnametxt.Name = "fullnametxt";
            fullnametxt.Size = new Size(305, 34);
            fullnametxt.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 450);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(64, 28);
            label1.TabIndex = 10;
            label1.Text = "E mail";
            // 
            // emailtxt
            // 
            emailtxt.Location = new Point(22, 482);
            emailtxt.Margin = new Padding(4);
            emailtxt.Name = "emailtxt";
            emailtxt.Size = new Size(305, 34);
            emailtxt.TabIndex = 11;
            // 
            // pnlBlank
            // 
            pnlBlank.BackColor = Color.SeaGreen;
            pnlBlank.Location = new Point(19, 21);
            pnlBlank.Margin = new Padding(4);
            pnlBlank.Name = "pnlBlank";
            pnlBlank.Size = new Size(272, 42);
            pnlBlank.TabIndex = 2;
            // 
            // pnlAdd
            // 
            pnlAdd.BackColor = Color.LightGray;
            pnlAdd.Controls.Add(lblAdd);
            pnlAdd.Location = new Point(4, 85);
            pnlAdd.Margin = new Padding(4);
            pnlAdd.Name = "pnlAdd";
            pnlAdd.Size = new Size(336, 64);
            pnlAdd.TabIndex = 1;
            // 
            // lblAdd
            // 
            lblAdd.AutoSize = true;
            lblAdd.BackColor = Color.LightGray;
            lblAdd.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdd.Location = new Point(52, 15);
            lblAdd.Margin = new Padding(4, 0, 4, 0);
            lblAdd.Name = "lblAdd";
            lblAdd.Size = new Size(102, 20);
            lblAdd.TabIndex = 1;
            lblAdd.Text = "Add/Edit User";
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "admin", "staff" });
            cmbRole.Location = new Point(22, 566);
            cmbRole.Margin = new Padding(4);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(305, 36);
            cmbRole.TabIndex = 9;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(19, 241);
            lblUsername.Margin = new Padding(4, 0, 4, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(99, 28);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(22, 311);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(93, 28);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(22, 520);
            lblRole.Margin = new Padding(4, 0, 4, 0);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(50, 28);
            lblRole.TabIndex = 3;
            lblRole.Text = "Role";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(19, 273);
            txtUsername.Margin = new Padding(4);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(305, 34);
            txtUsername.TabIndex = 4;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(22, 343);
            txtPassword.Margin = new Padding(4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(305, 34);
            txtPassword.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SeaGreen;
            btnSave.Location = new Point(4, 610);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(129, 41);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click_1;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.SeaGreen;
            btnCancel.Location = new Point(195, 610);
            btnCancel.Margin = new Padding(4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(129, 41);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click_1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.SeaGreen;
            btnAdd.Location = new Point(1088, 81);
            btnAdd.Margin = new Padding(4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(183, 56);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add New User";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(341, 99);
            txtSearch.Margin = new Padding(4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(253, 34);
            txtSearch.TabIndex = 4;
            // 
            // btnSearch
            // 
            btnSearch.ForeColor = Color.Black;
            btnSearch.Location = new Point(588, 99);
            btnSearch.Margin = new Padding(4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(54, 39);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "🔍";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { user_id, username, Full_Name, email, role });
            dataGridView1.Location = new Point(372, 188);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(880, 524);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // user_id
            // 
            user_id.DataPropertyName = "user_id";
            user_id.HeaderText = "User Id";
            user_id.Name = "user_id";
            // 
            // username
            // 
            username.DataPropertyName = "username";
            username.HeaderText = "User Name";
            username.Name = "username";
            // 
            // Full_Name
            // 
            Full_Name.DataPropertyName = "Full_Name";
            Full_Name.HeaderText = "Full Name";
            Full_Name.Name = "Full_Name";
            // 
            // email
            // 
            email.DataPropertyName = "email";
            email.HeaderText = "E Mail";
            email.Name = "email";
            // 
            // role
            // 
            role.DataPropertyName = "role";
            role.HeaderText = "Role";
            role.Name = "role";
            // 
            // UserInterface
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1661, 770);
            Controls.Add(dataGridView1);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnAdd);
            Controls.Add(pnlRight);
            Controls.Add(pnlTop);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UserInterface";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += UserInterface_Load;
            pnlLeft.ResumeLayout(false);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlAdd.ResumeLayout(false);
            pnlAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlLeft;
        private Panel pnlTop;
        private Label lblTitle;
        private Button btnDashboard;
        private Button btnUsers;
        private Button btnTanks;
        private Button btnInputs;
        private Button btnReports;
        private Button btnHistory;
        private Panel pnlRight;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblRole;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnSave;
        private Button btnCancel;
        private ComboBox cmbRole;
        private Panel pnlAdd;
        private Label lblAdd;
        private Panel pnlBlank;
        private Button btnLogout;
        private Button btnAdd;
        private Button btnMenu;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label label1;
        private TextBox emailtxt;
        private DataGridView dataGridView1;
        private Label label2;
        private TextBox fullnametxt;
        private Label confirmpwlbl;
        private TextBox confirmpwtxt;
        private Button gasprogas;
        private DataGridViewTextBoxColumn user_id;
        private DataGridViewTextBoxColumn username;
        private DataGridViewTextBoxColumn Full_Name;
        private DataGridViewTextBoxColumn email;
        private DataGridViewTextBoxColumn role;
    }
}
