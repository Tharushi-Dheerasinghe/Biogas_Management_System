namespace BiogasSystem
{
    partial class DailyReportForm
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            panelSidebar = new Panel();
            btnMenu = new Button();
            btnReports = new Button();
            btnLogout = new Button();
            btnHistory = new Button();
            btnDashboard = new Button();
            label1 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            label2 = new Label();
            panel3 = new Panel();
            btnGenerateReport = new Button();
            dtpTo = new DateTimePicker();
            dtpFrom = new DateTimePicker();
            label4 = new Label();
            label3 = new Label();
            dataGridView1 = new DataGridView();
            production_id = new DataGridViewTextBoxColumn();
            date = new DataGridViewTextBoxColumn();
            gas_volume_m3 = new DataGridViewTextBoxColumn();
            notes = new DataGridViewTextBoxColumn();
            panelSidebar.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.SeaGreen;
            panelSidebar.Controls.Add(btnMenu);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.Controls.Add(btnHistory);
            panelSidebar.Controls.Add(btnDashboard);
            panelSidebar.Location = new Point(1, 1);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(309, 762);
            panelSidebar.TabIndex = 13;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = Color.SeaGreen;
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Segoe UI", 14.25F);
            btnMenu.ForeColor = Color.White;
            btnMenu.Location = new Point(23, 35);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(156, 41);
            btnMenu.TabIndex = 11;
            btnMenu.Text = "☰  Menu ";
            btnMenu.TextAlign = ContentAlignment.TopLeft;
            btnMenu.UseVisualStyleBackColor = false;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.SeaGreen;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 14.25F);
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(23, 167);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(191, 62);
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
            btnLogout.Location = new Point(23, 702);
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
            btnHistory.Location = new Point(23, 234);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(191, 53);
            btnHistory.TabIndex = 6;
            btnHistory.Text = " 🕒 History";
            btnHistory.TextAlign = ContentAlignment.TopLeft;
            btnHistory.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHistory.UseVisualStyleBackColor = false;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.SeaGreen;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 14.25F);
            btnDashboard.ForeColor = SystemColors.ButtonFace;
            btnDashboard.Location = new Point(23, 93);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(191, 38);
            btnDashboard.TabIndex = 4;
            btnDashboard.Text = " 📊 Dashboard ";
            btnDashboard.TextAlign = ContentAlignment.TopLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.LightGray;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(13, 19);
            label1.Name = "label1";
            label1.Size = new Size(350, 32);
            label1.TabIndex = 14;
            label1.Text = "Production Reports and Charts";
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(316, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1127, 76);
            panel1.TabIndex = 15;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightGray;
            panel2.Controls.Add(label2);
            panel2.Location = new Point(316, 88);
            panel2.Name = "panel2";
            panel2.Size = new Size(1127, 44);
            panel2.TabIndex = 16;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.LightGray;
            label2.Location = new Point(13, 8);
            label2.Name = "label2";
            label2.Size = new Size(151, 28);
            label2.TabIndex = 0;
            label2.Text = "Criteria Selector";
            // 
            // panel3
            // 
            panel3.Controls.Add(btnGenerateReport);
            panel3.Controls.Add(dtpTo);
            panel3.Controls.Add(dtpFrom);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(316, 138);
            panel3.Name = "panel3";
            panel3.Size = new Size(1127, 50);
            panel3.TabIndex = 17;
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.BackColor = Color.SeaGreen;
            btnGenerateReport.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGenerateReport.ForeColor = SystemColors.ButtonFace;
            btnGenerateReport.Location = new Point(848, 12);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(201, 31);
            btnGenerateReport.TabIndex = 8;
            btnGenerateReport.Text = "Generate Report";
            btnGenerateReport.UseVisualStyleBackColor = false;
            btnGenerateReport.Click += btnGenerateReport_Click_1;
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(409, 9);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(149, 34);
            dtpTo.TabIndex = 7;
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(175, 9);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(143, 34);
            dtpFrom.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(353, 12);
            label4.Name = "label4";
            label4.Size = new Size(31, 25);
            label4.TabIndex = 1;
            label4.Text = "To";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 9);
            label3.Name = "label3";
            label3.Size = new Size(166, 25);
            label3.TabIndex = 0;
            label3.Text = "Date Range : From";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { production_id, date, gas_volume_m3, notes });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 15F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Location = new Point(316, 250);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1127, 432);
            dataGridView1.TabIndex = 18;
            // 
            // production_id
            // 
            production_id.DataPropertyName = "production_id";
            production_id.HeaderText = "production id";
            production_id.Name = "production_id";
            // 
            // date
            // 
            date.DataPropertyName = "date";
            date.HeaderText = "date";
            date.Name = "date";
            // 
            // gas_volume_m3
            // 
            gas_volume_m3.DataPropertyName = "gas_volume_m3";
            gas_volume_m3.HeaderText = "gas volume m3";
            gas_volume_m3.Name = "gas_volume_m3";
            // 
            // notes
            // 
            notes.DataPropertyName = "notes";
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            notes.DefaultCellStyle = dataGridViewCellStyle1;
            notes.HeaderText = "notes";
            notes.Name = "notes";
            // 
            // DailyReportForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1566, 756);
            Controls.Add(dataGridView1);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panelSidebar);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DailyReportForm";
            Text = "detailereports";
            Load += detailreports_Load;
            panelSidebar.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelSidebar;
        private Button btnMenu;
        private Button btnReports;
        private Button btnLogout;
        private Button btnHistory;
        private Button btnDashboard;
        private Label label1;
        private Panel panel1;
        private Panel panel2;
        private Label label2;
        private Panel panel3;
        private DateTimePicker dtpTo;
        private DateTimePicker dtpFrom;
        private Label label4;
        private Label label3;
        private Button btnGenerateReport;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn production_id;
        private DataGridViewTextBoxColumn date;
        private DataGridViewTextBoxColumn gas_volume_m3;
        private DataGridViewTextBoxColumn notes;
    }
}