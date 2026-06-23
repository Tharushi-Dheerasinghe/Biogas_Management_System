using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using MySql.Data.MySqlClient;

namespace BiogasSystem
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void CreateLogin_Click(object sender, EventArgs e)
        {
            loginForm NewPage = new loginForm();
            NewPage.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (RegisterPW.Text != RegisterConfirmPW.Text)
            {
                MessageBox.Show("Passwords do not match. Please try again!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }



            if (RegistrerFullName.Text == "" || RegisterEmail.Text == "" || RegisterUsername.Text == "" || RegisterPW.Text == "" || RegisterConfirmPW.Text == "")
            {
                MessageBox.Show("Please fill all the fields!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!RegisterEmail.Text.Contains("@") || !RegisterEmail.Text.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (RegisterPW.Text.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters long.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (RegisterPW.Text != RegisterConfirmPW.Text)
            {
                MessageBox.Show("Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Registration Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            try
            {

                MySqlConnection con = DBHelper.GetConnection();


                string query = "INSERT INTO users (full_name, email, username, password, role) VALUES (@fullname, @email, @user, @pass, 'Operator')";
                MySqlCommand cmd = new MySqlCommand(query, con);


                cmd.Parameters.AddWithValue("@fullname", RegistrerFullName.Text);
                cmd.Parameters.AddWithValue("@email", RegisterEmail.Text);
                cmd.Parameters.AddWithValue("@user", RegisterUsername.Text);
                cmd.Parameters.AddWithValue("@pass", RegisterPW.Text);


                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            loginForm NewPage = new loginForm();
            NewPage.Show();
            this.Hide();
        }


        private void registrerFullName_TextChanged(object sender, EventArgs e)
        {

        }

        private void RegisterForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
