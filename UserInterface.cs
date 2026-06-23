using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BiogasSystem
{
    public partial class UserInterface : Form
    {
        private string connectionString = "Server=localhost;Port=3307;Database=biogas_db;uid=root;pwd=;Allow User Variables=True;";

        public UserInterface()
        {
            InitializeComponent();
            RegisterEvents();
        }

        private void RegisterEvents()
        {
            if (btnSave != null) btnSave.Click += new EventHandler(btnSave_Click_1);

            if (btnCancel != null) btnCancel.Click += new EventHandler(btnCancel_Click);
        }

        private void UserInterface_Load(object sender, EventArgs e)
        {
            LoadUserData();
        }

        private void LoadUserData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT user_id, username, Full_name, email, role FROM users";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.AutoGenerateColumns = false;

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }


       

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string insertQuery = "INSERT INTO users (username, password, Full_name, email, role) VALUES (@uname, @pass, @fname, @email, @role)";
                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@uname", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                        cmd.Parameters.AddWithValue("@fname", fullnametxt.Text);
                        cmd.Parameters.AddWithValue("@email", emailtxt.Text);
                        cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("User added successfully!");
                LoadUserData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        { }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            MainDashboard dashboard = new MainDashboard();
            dashboard.Show();
            this.Hide();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {

        }

        private void btnTanks_Click(object sender, EventArgs e)
        {
            Tanks dashboard = new Tanks();
            dashboard.Show();
            this.Hide();
        }

        private void btnInputs_Click(object sender, EventArgs e)
        {
            Inputs dashboard = new Inputs();
            dashboard.Show();
            this.Hide();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            DailyReportForm dashboard = new DailyReportForm();
            dashboard.Show();
            this.Hide();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            HistoryOperation dashboard = new HistoryOperation();
            dashboard.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            mainlogonform dashboard = new mainlogonform();
            dashboard.Show();
            this.Hide();
        }

        private void gasprogas_Click(object sender, EventArgs e)
        {
            GasProduction dashboard = new GasProduction();
            dashboard.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }
        private void btnCancel_Click_1(object sender, EventArgs e)
        { }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {

                string userId = dataGridView1.SelectedRows[0].Cells["user_id"].Value.ToString();

                DialogResult dr = MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (dr == DialogResult.Yes)
                {
                    try
                    {
                        using (MySqlConnection conn = new MySqlConnection(connectionString))
                        {
                            conn.Open();
                            string deleteQuery = "DELETE FROM users WHERE user_id = @id";
                            using (MySqlCommand cmd = new MySqlCommand(deleteQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", userId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        MessageBox.Show("User deleted successfully!");
                        LoadUserData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Database Error: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a user from the list to delete.");
            }
        }
    }
}