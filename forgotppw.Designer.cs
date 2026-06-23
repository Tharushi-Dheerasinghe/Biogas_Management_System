namespace BiogasSystem
{
    partial class ResetpwForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ResetpwForm));
            pictureBox1 = new PictureBox();
            BackLogIn = new Label();
            label2 = new Label();
            label3 = new Label();
            panel1 = new Panel();
            Resetpwmailbtn = new Button();
            ConfirmPwtxt = new TextBox();
            Resetpwtxt = new TextBox();
            resetpwemailtxt = new TextBox();
            Resetusernametxt = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(233, -2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(257, 214);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // BackLogIn
            // 
            BackLogIn.AutoSize = true;
            BackLogIn.ForeColor = Color.DarkGreen;
            BackLogIn.Location = new Point(99, 247);
            BackLogIn.Name = "BackLogIn";
            BackLogIn.Size = new Size(135, 28);
            BackLogIn.TabIndex = 1;
            BackLogIn.Text = "Back to Log in";
            BackLogIn.Click += BackLogIn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(266, 215);
            label2.Name = "label2";
            label2.Size = new Size(183, 25);
            label2.TabIndex = 1;
            label2.Text = "Reset Your Password";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(167, 287);
            label3.Name = "label3";
            label3.Size = new Size(404, 56);
            label3.TabIndex = 1;
            label3.Text = "Enter your registered email addressto receive\r\npassword reset instructions.";
            label3.TextAlign = ContentAlignment.TopCenter;
            label3.Click += label3_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(Resetpwmailbtn);
            panel1.Controls.Add(ConfirmPwtxt);
            panel1.Controls.Add(Resetpwtxt);
            panel1.Controls.Add(resetpwemailtxt);
            panel1.Controls.Add(Resetusernametxt);
            panel1.Controls.Add(BackLogIn);
            panel1.Location = new Point(167, 372);
            panel1.Name = "panel1";
            panel1.Size = new Size(427, 293);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // Resetpwmailbtn
            // 
            Resetpwmailbtn.BackColor = Color.SeaGreen;
            Resetpwmailbtn.ForeColor = SystemColors.ButtonHighlight;
            Resetpwmailbtn.Location = new Point(51, 206);
            Resetpwmailbtn.Name = "Resetpwmailbtn";
            Resetpwmailbtn.Size = new Size(284, 38);
            Resetpwmailbtn.TabIndex = 1;
            Resetpwmailbtn.Text = "Send ";
            Resetpwmailbtn.UseVisualStyleBackColor = false;
            Resetpwmailbtn.Click += Resetpwbtn_Click;
            // 
            // ConfirmPwtxt
            // 
            ConfirmPwtxt.Location = new Point(51, 151);
            ConfirmPwtxt.Name = "ConfirmPwtxt";
            ConfirmPwtxt.PlaceholderText = "confirm password";
            ConfirmPwtxt.Size = new Size(283, 34);
            ConfirmPwtxt.TabIndex = 0;
            ConfirmPwtxt.TextChanged += textBox2_TextChanged;
            // 
            // Resetpwtxt
            // 
            Resetpwtxt.Location = new Point(52, 111);
            Resetpwtxt.Name = "Resetpwtxt";
            Resetpwtxt.PlaceholderText = "password";
            Resetpwtxt.Size = new Size(283, 34);
            Resetpwtxt.TabIndex = 0;
            // 
            // resetpwemailtxt
            // 
            resetpwemailtxt.Location = new Point(52, 71);
            resetpwemailtxt.Name = "resetpwemailtxt";
            resetpwemailtxt.PlaceholderText = "e-mail";
            resetpwemailtxt.Size = new Size(283, 34);
            resetpwemailtxt.TabIndex = 0;
            // 
            // Resetusernametxt
            // 
            Resetusernametxt.Location = new Point(53, 31);
            Resetusernametxt.Name = "Resetusernametxt";
            Resetusernametxt.PlaceholderText = "User Name";
            Resetusernametxt.Size = new Size(283, 34);
            Resetusernametxt.TabIndex = 0;
            // 
            // ResetpwForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Honeydew;
            ClientSize = new Size(803, 679);
            Controls.Add(panel1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ResetpwForm";
            Text = "Reset Password";
            FormClosed += ResetpwForm_FormClosed;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label BackLogIn;
        private Label label2;
        private Label label3;
        private Panel panel1;
        private TextBox Resetusernametxt;
        private Button Resetpwmailbtn;
        private TextBox resetpwemailtxt;
        private TextBox ConfirmPwtxt;
        private TextBox Resetpwtxt;
    }
}