namespace BiogasSystem
{
    partial class MainDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainDashboard));
            Menu = new Label();
            dashboard = new Label();
            reports = new Label();
            panel1 = new Panel();
            logoout = new Label();
            history = new Label();
            panel2 = new Panel();
            label9 = new Label();
            panel3 = new Panel();
            lblActiveTanks = new Label();
            label11 = new Label();
            pictureBox1 = new PictureBox();
            panel4 = new Panel();
            lblTodayWaste = new Label();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            panel5 = new Panel();
            lblTodayGas = new Label();
            label2 = new Label();
            pictureBox3 = new PictureBox();
            panel8 = new Panel();
            dataGridView1 = new DataGridView();
            Date = new DataGridViewTextBoxColumn();
            Tank = new DataGridViewTextBoxColumn();
            Type = new DataGridViewTextBoxColumn();
            Weight = new DataGridViewTextBoxColumn();
            label5 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // Menu
            // 
            Menu.AutoSize = true;
            Menu.ForeColor = SystemColors.Control;
            Menu.Location = new Point(30, 25);
            Menu.Name = "Menu";
            Menu.Size = new Size(95, 28);
            Menu.TabIndex = 0;
            Menu.Text = "☰  Menu ";
            Menu.Click += Menu_Click;
            // 
            // dashboard
            // 
            dashboard.AutoSize = true;
            dashboard.ForeColor = SystemColors.Control;
            dashboard.Location = new Point(28, 68);
            dashboard.Name = "dashboard";
            dashboard.Size = new Size(145, 28);
            dashboard.TabIndex = 0;
            dashboard.Text = "📊 Dashboard ";
            dashboard.Click += dashboard_Click;
            // 
            // reports
            // 
            reports.AutoSize = true;
            reports.ForeColor = SystemColors.Control;
            reports.Location = new Point(30, 128);
            reports.Name = "reports";
            reports.Size = new Size(116, 28);
            reports.TabIndex = 0;
            reports.Text = "📄 Reports ";
            reports.Click += reports_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SeaGreen;
            panel1.Controls.Add(logoout);
            panel1.Controls.Add(history);
            panel1.Controls.Add(reports);
            panel1.Controls.Add(dashboard);
            panel1.Controls.Add(Menu);
            panel1.Location = new Point(1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(220, 654);
            panel1.TabIndex = 0;
            // 
            // logoout
            // 
            logoout.AutoSize = true;
            logoout.ForeColor = SystemColors.Control;
            logoout.Location = new Point(28, 601);
            logoout.Name = "logoout";
            logoout.Size = new Size(110, 28);
            logoout.TabIndex = 0;
            logoout.Text = " ➜ Logout ";
            logoout.Click += label6_Click;
            // 
            // history
            // 
            history.AutoSize = true;
            history.ForeColor = SystemColors.Control;
            history.Location = new Point(30, 192);
            history.Name = "history";
            history.Size = new Size(112, 28);
            history.TabIndex = 0;
            history.Text = "🕒 History ";
            history.Click += history_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightGray;
            panel2.Controls.Add(label9);
            panel2.Location = new Point(228, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1270, 53);
            panel2.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ActiveCaptionText;
            label9.Location = new Point(13, 10);
            label9.Name = "label9";
            label9.Size = new Size(125, 21);
            label9.TabIndex = 0;
            label9.Text = "Main Dashboard";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.Window;
            panel3.Controls.Add(lblActiveTanks);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(pictureBox1);
            panel3.Location = new Point(241, 68);
            panel3.Name = "panel3";
            panel3.Size = new Size(260, 119);
            panel3.TabIndex = 2;
            // 
            // lblActiveTanks
            // 
            lblActiveTanks.AutoSize = true;
            lblActiveTanks.Location = new Point(92, 60);
            lblActiveTanks.Name = "lblActiveTanks";
            lblActiveTanks.Size = new Size(0, 28);
            lblActiveTanks.TabIndex = 4;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(117, 50);
            label11.Name = "label11";
            label11.Size = new Size(59, 28);
            label11.TabIndex = 3;
            label11.Text = "Tanks";
            label11.Click += label11_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(38, 29);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(63, 59);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.Window;
            panel4.Controls.Add(lblTodayWaste);
            panel4.Controls.Add(label1);
            panel4.Controls.Add(pictureBox2);
            panel4.Location = new Point(645, 68);
            panel4.Name = "panel4";
            panel4.Size = new Size(276, 119);
            panel4.TabIndex = 3;
            // 
            // lblTodayWaste
            // 
            lblTodayWaste.AutoSize = true;
            lblTodayWaste.Location = new Point(121, 60);
            lblTodayWaste.Name = "lblTodayWaste";
            lblTodayWaste.Size = new Size(0, 28);
            lblTodayWaste.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(121, 50);
            label1.Name = "label1";
            label1.Size = new Size(129, 28);
            label1.TabIndex = 3;
            label1.Text = " Waste Inputs";
            label1.Click += label1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(27, 34);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(63, 59);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // panel5
            // 
            panel5.BackColor = SystemColors.Window;
            panel5.Controls.Add(lblTodayGas);
            panel5.Controls.Add(label2);
            panel5.Controls.Add(pictureBox3);
            panel5.Location = new Point(1080, 68);
            panel5.Name = "panel5";
            panel5.Size = new Size(310, 119);
            panel5.TabIndex = 4;
            // 
            // lblTodayGas
            // 
            lblTodayGas.AutoSize = true;
            lblTodayGas.Location = new Point(144, 60);
            lblTodayGas.Name = "lblTodayGas";
            lblTodayGas.Size = new Size(0, 28);
            lblTodayGas.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(94, 50);
            label2.Name = "label2";
            label2.Size = new Size(146, 28);
            label2.TabIndex = 3;
            label2.Text = "Gas Production";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(17, 29);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(63, 59);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 3;
            pictureBox3.TabStop = false;
            // 
            // panel8
            // 
            panel8.BackColor = Color.WhiteSmoke;
            panel8.Controls.Add(dataGridView1);
            panel8.Controls.Add(label5);
            panel8.Location = new Point(416, 225);
            panel8.Name = "panel8";
            panel8.Size = new Size(649, 429);
            panel8.TabIndex = 6;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Date, Tank, Type, Weight });
            dataGridView1.Location = new Point(84, 67);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(443, 337);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Date
            // 
            Date.HeaderText = "Date";
            Date.Name = "Date";
            // 
            // Tank
            // 
            Tank.HeaderText = "Tank";
            Tank.Name = "Tank";
            // 
            // Type
            // 
            Type.HeaderText = "Type";
            Type.Name = "Type";
            // 
            // Weight
            // 
            Weight.HeaderText = "Weight";
            Weight.Name = "Weight";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(84, 27);
            label5.Name = "label5";
            label5.Size = new Size(173, 25);
            label5.TabIndex = 3;
            label5.Text = "Recent Waste Input";
            // 
            // MainDashboard
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Honeydew;
            ClientSize = new Size(1499, 650);
            Controls.Add(panel8);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainDashboard";
            Text = "Form5";
            Load += MainDashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label Menu;
        private Label dashboard;
        private Label reports;
        private Panel panel1;
        private Label logoout;
        private Label history;
        private Panel panel2;
        private Label label9;
        private Panel panel3;
        private PictureBox pictureBox1;
        private Panel panel4;
        private Label label1;
        private PictureBox pictureBox2;
        private Panel panel5;
        private Label label2;
        private PictureBox pictureBox3;
        private Panel panel8;
        private Label label5;
        private Label label11;
        private Label lblActiveTanks;
        private Label lblTodayWaste;
        private Label lblTodayGas;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Date;
        private DataGridViewTextBoxColumn Tank;
        private DataGridViewTextBoxColumn Type;
        private DataGridViewTextBoxColumn Weight;
    }
}