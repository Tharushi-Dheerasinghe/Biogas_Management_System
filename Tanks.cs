
using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BiogasSystem; 

namespace BiogasSystem
{
    public partial class Tanks : Form
    {
        public Tanks()
        {
            InitializeComponent();
        }


        private void Tanks_Load(object sender, EventArgs e)
        {
            LoadTankData();
        }


        private void LoadTankData()
        {

            string query = "SELECT tank_id, tank_name, capacity_m3, location FROM tanks";
            dgvTanks.DataSource = DBHelper.GetData(query);
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "INSERT INTO tanks (tank_name, capacity_m3, location) VALUES ('"
                    + txtTankName.Text + "', '" + txtCapacity.Text + "', '" + txtLocation.Text + "')";

                DBHelper.ExecuteQuery(query);
                LoadTankData();


                txtTankName.Clear();
                txtCapacity.Clear();
                txtLocation.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void panelInput_Paint(object sender, PaintEventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }

        private void btnCancel_Click(object sender, EventArgs e)
        {


            txtTankName.Clear();
            txtCapacity.Clear();
            txtLocation.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (dgvTanks.SelectedRows.Count > 0)
            {

                string id = dgvTanks.SelectedRows[0].Cells["tank_id"].Value.ToString();


                var confirmResult = MessageBox.Show("Are you sure to delete this tank?",
                                             "Confirm Delete",
                                             MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    string query = "DELETE FROM tanks WHERE tank_id = @id";

                    MySql.Data.MySqlClient.MySqlParameter[] parameters = {
                new MySql.Data.MySqlClient.MySqlParameter("@id", id)
            };


                    if (BiogasSystem.DBHelper.ExecuteQuery(query, parameters))
                    {
                        MessageBox.Show("Deleted Successfully!");
                        LoadTankData();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a tank from the list first.");
            }
        }

        private void dgvTanks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTanks.Rows[e.RowIndex];

                txtTankName.Text = row.Cells["tank_name"].Value.ToString();
                txtCapacity.Text = row.Cells["capacity_m3"].Value.ToString();
                txtLocation.Text = row.Cells["location"].Value.ToString();
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (dgvTanks.SelectedRows.Count > 0)
            {
                string id = dgvTanks.SelectedRows[0].Cells["tank_id"].Value.ToString();


                string query = "UPDATE tanks SET tank_name = @name, capacity_m3 = @cap, location = @loc WHERE tank_id = @id";


                MySql.Data.MySqlClient.MySqlParameter[] parameters = {
            new MySql.Data.MySqlClient.MySqlParameter("@name", txtTankName.Text),
            new MySql.Data.MySqlClient.MySqlParameter("@cap", txtCapacity.Text),
            new MySql.Data.MySqlClient.MySqlParameter("@loc", txtLocation.Text),
            new MySql.Data.MySqlClient.MySqlParameter("@id", id)
        };


                if (BiogasSystem.DBHelper.ExecuteQuery(query, parameters))
                {
                    MessageBox.Show("Tank updated successfully!");
                    LoadTankData();


                    txtTankName.Clear();
                    txtCapacity.Clear();
                    txtLocation.Clear();
                }
            }
            else
            {
                MessageBox.Show("Please select a record to update.");
            }

        }

        private void btnHistory_Click(object sender, EventArgs e)
        {

        }
    }
}