namespace BiogasSystem
{
    partial class mainlogonform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(mainlogonform));
            label1 = new Label();
            pictureBox1 = new PictureBox();
            operatorbtn = new Button();
            adminbtn = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(515, 60);
            label1.Name = "label1";
            label1.Size = new Size(242, 32);
            label1.TabIndex = 13;
            label1.Text = "Welcome To BioPulse";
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
            // operatorbtn
            // 
            operatorbtn.BackColor = Color.SeaGreen;
            operatorbtn.ForeColor = SystemColors.ButtonFace;
            operatorbtn.Location = new Point(515, 159);
            operatorbtn.Name = "operatorbtn";
            operatorbtn.Size = new Size(234, 71);
            operatorbtn.TabIndex = 14;
            operatorbtn.Text = "Operator Login";
            operatorbtn.UseVisualStyleBackColor = false;
            operatorbtn.Click += operatorbtn_Click;
            // 
            // adminbtn
            // 
            adminbtn.BackColor = Color.SeaGreen;
            adminbtn.ForeColor = SystemColors.ButtonFace;
            adminbtn.Location = new Point(515, 297);
            adminbtn.Name = "adminbtn";
            adminbtn.Size = new Size(234, 71);
            adminbtn.TabIndex = 14;
            adminbtn.Text = "Admin Login";
            adminbtn.UseVisualStyleBackColor = false;
            adminbtn.Click += adminbtn_Click;
            // 
            // mainlogonform
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Honeydew;
            ClientSize = new Size(800, 450);
            Controls.Add(adminbtn);
            Controls.Add(operatorbtn);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "mainlogonform";
            Text = "Form6";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private Button operatorbtn;
        private Button adminbtn;
    }
}