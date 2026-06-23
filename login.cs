using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BiogasSystem
{
    public partial class loginForm : Form
    {
        public loginForm()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
        }

        private void loginForgotpw_Click(object sender, EventArgs e)
        {

            ResetpwForm NewPage = new ResetpwForm();
            NewPage.Show();

        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = DBHelper.GetConnection();


                string query = "SELECT * FROM users WHERE username = @user AND password = @pass";

                MySqlCommand cmd = new MySqlCommand(query, con);


                cmd.Parameters.AddWithValue("@user", loginUNtxt.Text);
                cmd.Parameters.AddWithValue("@pass", loginPWtxt.Text);

                con.Open();
                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    MainDashboard newpage = new MainDashboard();
                    newpage.Show();
                    this.Hide();

                }
                else
                {

                    MessageBox.Show("Invalid Username or Password!", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }





        }

        private void loginSingUp_Click(object sender, EventArgs e)
        {
            RegisterForm NewPage = new RegisterForm();
            NewPage.Show();
            this.Hide();
        }

        private void Usernamelbl_Click(object sender, EventArgs e)
        {

        }

        private void loginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void loginForm_Load(object sender, EventArgs e)
        {

        }
    }
}

