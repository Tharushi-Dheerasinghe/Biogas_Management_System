namespace BiogasSystem
{
    partial class loginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(loginForm));
            pictureBox1 = new PictureBox();
            loginUNtxt = new TextBox();
            loginPWtxt = new TextBox();
            label1 = new Label();
            label2 = new Label();
            Usernamelbl = new Label();
            label4 = new Label();
            loginForgotpw = new Label();
            label6 = new Label();
            loginbtn = new Button();
            loginSingUp = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-35, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(509, 506);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // loginUNtxt
            // 
            loginUNtxt.BackColor = SystemColors.ControlLightLight;
            loginUNtxt.Location = new Point(481, 188);
            loginUNtxt.Name = "loginUNtxt";
            loginUNtxt.Size = new Size(332, 34);
            loginUNtxt.TabIndex = 1;
            loginUNtxt.TextChanged += textBox3_TextChanged;
            // 
            // loginPWtxt
            // 
            loginPWtxt.Location = new Point(481, 274);
            loginPWtxt.Name = "loginPWtxt";
            loginPWtxt.PasswordChar = '*';
            loginPWtxt.Size = new Size(332, 34);
            loginPWtxt.TabIndex = 1;
            loginPWtxt.TextChanged += textBox3_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(511, 33);
            label1.Name = "label1";
            label1.Size = new Size(258, 32);
            label1.TabIndex = 2;
            label1.Text = "Welcome To BioPulse";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(481, 94);
            label2.Name = "label2";
            label2.Size = new Size(209, 28);
            label2.TabIndex = 2;
            label2.Text = "Log in to your account";
            // 
            // Usernamelbl
            // 
            Usernamelbl.AutoSize = true;
            Usernamelbl.Location = new Point(481, 157);
            Usernamelbl.Name = "Usernamelbl";
            Usernamelbl.Size = new Size(99, 28);
            Usernamelbl.TabIndex = 2;
            Usernamelbl.Text = "Username";
            Usernamelbl.Click += Usernamelbl_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(481, 243);
            label4.Name = "label4";
            label4.Size = new Size(93, 28);
            label4.TabIndex = 2;
            label4.Text = "Password";
            // 
            // loginForgotpw
            // 
            loginForgotpw.AutoSize = true;
            loginForgotpw.Font = new Font("Segoe UI", 14.25F, FontStyle.Underline, GraphicsUnit.Point, 0);
            loginForgotpw.ForeColor = Color.DarkGreen;
            loginForgotpw.Location = new Point(557, 401);
            loginForgotpw.Name = "loginForgotpw";
            loginForgotpw.Size = new Size(160, 25);
            loginForgotpw.TabIndex = 2;
            loginForgotpw.Text = "Forgot Password?";
            loginForgotpw.Click += loginForgotpw_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(481, 447);
            label6.Name = "label6";
            label6.Size = new Size(216, 28);
            label6.TabIndex = 2;
            label6.Text = "Don't have an account?";
            // 
            // loginbtn
            // 
            loginbtn.BackColor = Color.SeaGreen;
            loginbtn.ForeColor = SystemColors.ButtonHighlight;
            loginbtn.Location = new Point(481, 344);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new Size(332, 38);
            loginbtn.TabIndex = 3;
            loginbtn.Text = "Log in";
            loginbtn.UseVisualStyleBackColor = false;
            loginbtn.Click += loginbtn_Click;
            // 
            // loginSingUp
            // 
            loginSingUp.AutoSize = true;
            loginSingUp.Font = new Font("Segoe UI", 14.25F, FontStyle.Underline, GraphicsUnit.Point, 0);
            loginSingUp.ForeColor = Color.DarkGreen;
            loginSingUp.Location = new Point(703, 453);
            loginSingUp.Name = "loginSingUp";
            loginSingUp.Size = new Size(78, 25);
            loginSingUp.TabIndex = 2;
            loginSingUp.Text = "Sign Up";
            loginSingUp.Click += loginSingUp_Click;
            // 
            // loginForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Honeydew;
            ClientSize = new Size(862, 523);
            Controls.Add(loginbtn);
            Controls.Add(loginSingUp);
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
            Name = "loginForm";
            Text = "Log in";
            FormClosed += loginForm_FormClosed;
            Load += loginForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private TextBox loginUNtxt;
        private TextBox loginPWtxt;
        private Label label1;
        private Label label2;
        private Label Usernamelbl;
        private Label label4;
        private Label loginForgotpw;
        private Label label6;
        private Button loginbtn;
        private Label loginSingUp;
    }
}
