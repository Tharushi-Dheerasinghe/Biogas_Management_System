using BiogasSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BiogasSystem
{
    public partial class mainlogonform : Form
    {
        public mainlogonform()
        {
            InitializeComponent();
        }

        private void operatorbtn_Click(object sender, EventArgs e)
        {
            loginForm loginForm = new loginForm();
            loginForm.Show();
            this.Hide();
        }

        private void adminbtn_Click(object sender, EventArgs e)
        {
            adminloginform loginForm = new adminloginform();
            loginForm.Show();
            this.Hide();
        }
    }
}
