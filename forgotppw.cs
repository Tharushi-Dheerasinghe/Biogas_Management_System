using BiogasSystem;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BiogasSystem
{
    public partial class ResetpwForm : Form
    {
        public ResetpwForm()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void BackLogIn_Click(object sender, EventArgs e)
        {
            loginForm NewPage = new loginForm();
            NewPage.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
           
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ResetpwForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Resetpwbtn_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(Resetusernametxt.Text) || string.IsNullOrEmpty(resetpwemailtxt.Text) ||
                string.IsNullOrEmpty(Resetpwtxt.Text) || string.IsNullOrEmpty(ConfirmPwtxt.Text))
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            if (Resetpwtxt.Text != ConfirmPwtxt.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            try
            {
                using (MySqlConnection con = DBHelper.GetConnection())
                {
                    con.Open();

                    string query = "UPDATE users SET password = @pass WHERE username = @uname AND email = @email";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@pass", Resetpwtxt.Text);
                        cmd.Parameters.AddWithValue("@uname", Resetusernametxt.Text);
                        cmd.Parameters.AddWithValue("@email", resetpwemailtxt.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Password updated successfully!");
                           
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Invalid Username or Email.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
