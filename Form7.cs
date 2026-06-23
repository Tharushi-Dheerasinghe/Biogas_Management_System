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
    public partial class adminloginform : Form
    {
        public adminloginform()
        {
            InitializeComponent();
        }

        private void loginbtn_Click(object sender, EventArgs e)
        { }


        private void loginbtn_Click_1(object sender, EventArgs e)
        {

            string connectionString = "Server=localhost;Port=3307;Database=biogas_db;uid=root;pwd=;Allow User Variables=True;";
            string username = loginUNtxt.Text.Trim();
            string password = loginPWtxt.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both Username and Password.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();


                    string query = "SELECT role FROM users WHERE username = @username AND password = @password";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            string role = result.ToString().ToLower();


                            if (role == "admin" || role == "staff")
                            {
                                MessageBox.Show("Login successful! Welcome " + role + ".");
                                UserInterface loginForm = new UserInterface();
                                loginForm.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Access denied! You do not have permission to log in.");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid Username or Password!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void loginForgotpw_Click(object sender, EventArgs e)
        {
            ResetpwForm newpage=new ResetpwForm();
            newpage.Show();
            this.Hide();
        }
    }
}




