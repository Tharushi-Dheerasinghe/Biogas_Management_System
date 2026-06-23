namespace BiogasSystem
{
    partial class adminloginform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(adminloginform));
            loginbtn = new Button();
            label6 = new Label();
            loginForgotpw = new Label();
            label4 = new Label();
            Usernamelbl = new Label();
            label2 = new Label();
            label1 = new Label();
            loginPWtxt = new TextBox();
            loginUNtxt = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // loginbtn
            // 
            loginbtn.BackColor = Color.SeaGreen;
            loginbtn.ForeColor = SystemColors.ButtonHighlight;
            loginbtn.Location = new Point(492, 316);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new Size(332, 38);
            loginbtn.TabIndex = 14;
            loginbtn.Text = "Log in";
            loginbtn.UseVisualStyleBackColor = false;
            loginbtn.Click += loginbtn_Click_1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(492, 419);
            label6.Name = "label6";
            label6.Size = new Size(216, 28);
            label6.TabIndex = 8;
            label6.Text = "Don't have an account?";
            // 
            // loginForgotpw
            // 
            loginForgotpw.AutoSize = true;
            loginForgotpw.Font = new Font("Segoe UI", 14.25F, FontStyle.Underline, GraphicsUnit.Point, 0);
            loginForgotpw.ForeColor = Color.DarkGreen;
            loginForgotpw.Location = new Point(568, 373);
            loginForgotpw.Name = "loginForgotpw";
            loginForgotpw.Size = new Size(160, 25);
            loginForgotpw.TabIndex = 9;
            loginForgotpw.Text = "Forgot Password?";
            loginForgotpw.Click += loginForgotpw_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(492, 215);
            label4.Name = "label4";
            label4.Size = new Size(93, 28);
            label4.TabIndex = 10;
            label4.Text = "Password";
            // 
            // Usernamelbl
            // 
            Usernamelbl.AutoSize = true;
            Usernamelbl.Location = new Point(492, 129);
            Usernamelbl.Name = "Usernamelbl";
            Usernamelbl.Size = new Size(99, 28);
            Usernamelbl.TabIndex = 11;
            Usernamelbl.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(492, 66);
            label2.Name = "label2";
            label2.Size = new Size(269, 28);
            label2.TabIndex = 12;
            label2.Text = "Log in to your admin account";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(514, 18);
            label1.Name = "label1";
            label1.Size = new Size(258, 32);
            label1.TabIndex = 13;
            label1.Text = "Welcome To BioPulse";
            // 
            // loginPWtxt
            // 
            loginPWtxt.Location = new Point(492, 246);
            loginPWtxt.Name = "loginPWtxt";
            loginPWtxt.PasswordChar = '*';
            loginPWtxt.Size = new Size(332, 34);
            loginPWtxt.TabIndex = 5;
            // 
            // loginUNtxt
            // 
            loginUNtxt.BackColor = SystemColors.ControlLightLight;
            loginUNtxt.Location = new Point(492, 160);
            loginUNtxt.Name = "loginUNtxt";
            loginUNtxt.Size = new Size(332, 34);
            loginUNtxt.TabIndex = 6;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-24, -28);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(509, 506);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // adminloginform
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(loginbtn);
            Controls.Add(label6);
            Controls.Add(loginForgotpw);
            Controls.Add(label4);
            Controls.Add(Usernamelbl);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(loginPWtxt);
            Controls.Add(loginUNtxt);
            Controls.Add(pictureBox1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "adminloginform";
            Text = "Admin Login ";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loginbtn;
        private Label label6;
        private Label loginForgotpw;
        private Label label4;
        private Label Usernamelbl;
        private Label label2;
        private Label label1;
        private TextBox loginPWtxt;
        private TextBox loginUNtxt;
        private PictureBox pictureBox1;
    }
}