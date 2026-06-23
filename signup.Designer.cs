namespace BiogasSystem
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel1 = new Panel();
            button1 = new Button();
            RegisterConfirmPW = new TextBox();
            CreateLogin = new Label();
            label2 = new Label();
            RegisterPW = new TextBox();
            RegisterUsername = new TextBox();
            RegisterEmail = new TextBox();
            RegistrerFullName = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(285, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(191, 170);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(249, 194);
            label1.Name = "label1";
            label1.Size = new Size(247, 25);
            label1.TabIndex = 1;
            label1.Text = "Create an Account-BioPulse";
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonHighlight;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(RegisterConfirmPW);
            panel1.Controls.Add(CreateLogin);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(RegisterPW);
            panel1.Controls.Add(RegisterUsername);
            panel1.Controls.Add(RegisterEmail);
            panel1.Controls.Add(RegistrerFullName);
            panel1.Location = new Point(109, 232);
            panel1.Name = "panel1";
            panel1.Size = new Size(539, 404);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // button1
            // 
            button1.BackColor = Color.SeaGreen;
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(45, 311);
            button1.Name = "button1";
            button1.Size = new Size(443, 38);
            button1.TabIndex = 2;
            button1.Text = "Sign Up";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // RegisterConfirmPW
            // 
            RegisterConfirmPW.Location = new Point(45, 255);
            RegisterConfirmPW.Name = "RegisterConfirmPW";
            RegisterConfirmPW.PasswordChar = '*';
            RegisterConfirmPW.PlaceholderText = "Confirm Password";
            RegisterConfirmPW.Size = new Size(443, 34);
            RegisterConfirmPW.TabIndex = 0;
            // 
            // CreateLogin
            // 
            CreateLogin.AutoSize = true;
            CreateLogin.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CreateLogin.ForeColor = Color.DarkGreen;
            CreateLogin.Location = new Point(289, 363);
            CreateLogin.Name = "CreateLogin";
            CreateLogin.Size = new Size(64, 25);
            CreateLogin.TabIndex = 1;
            CreateLogin.Text = "Log in";
            CreateLogin.Click += CreateLogin_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(48, 363);
            label2.Name = "label2";
            label2.Size = new Size(228, 25);
            label2.TabIndex = 1;
            label2.Text = "Already have an account?";
            // 
            // RegisterPW
            // 
            RegisterPW.Location = new Point(45, 202);
            RegisterPW.Name = "RegisterPW";
            RegisterPW.PasswordChar = '*';
            RegisterPW.PlaceholderText = "Password";
            RegisterPW.Size = new Size(443, 34);
            RegisterPW.TabIndex = 0;
            // 
            // RegisterUsername
            // 
            RegisterUsername.Location = new Point(45, 149);
            RegisterUsername.Name = "RegisterUsername";
            RegisterUsername.PlaceholderText = "Username";
            RegisterUsername.Size = new Size(443, 34);
            RegisterUsername.TabIndex = 0;
            RegisterUsername.TextChanged += textBox3_TextChanged;
            // 
            // RegisterEmail
            // 
            RegisterEmail.Location = new Point(45, 92);
            RegisterEmail.Name = "RegisterEmail";
            RegisterEmail.PlaceholderText = "Email Address";
            RegisterEmail.Size = new Size(443, 34);
            RegisterEmail.TabIndex = 0;
            // 
            // RegistrerFullName
            // 
            RegistrerFullName.Location = new Point(45, 36);
            RegistrerFullName.Name = "RegistrerFullName";
            RegistrerFullName.PlaceholderText = "Full Name";
            RegistrerFullName.Size = new Size(443, 34);
            RegistrerFullName.TabIndex = 0;
            RegistrerFullName.TextChanged += registrerFullName_TextChanged;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Honeydew;
            ClientSize = new Size(786, 706);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegisterForm";
            Text = "Redister Form";
            FormClosed += RegisterForm_FormClosed;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Panel panel1;
        private TextBox RegisterConfirmPW;
        private TextBox RegisterPW;
        private TextBox RegisterUsername;
        private TextBox RegisterEmail;
        private TextBox RegistrerFullName;
        private Button button1;
        private Label CreateLogin;
        private Label label2;
    }
}