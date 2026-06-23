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

        // දත්ත සමුදායෙන් දත්ත ලබා ගැනීම
        private void LoadTankData()
        {
            string query = "SELECT tank_id, tank_name, capacity_m3, location FROM tanks";
            dgvTanks.DataSource = DBHelper.GetData(query);
        }

        // දත්ත සුරැකීම (Save)
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTankName.Text) || string.IsNullOrWhiteSpace(txtCapacity.Text))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            string query = "INSERT INTO tanks (tank_name, capacity_m3, location) VALUES (@name, @cap, @loc)";

            MySqlParameter[] parameters = {
                new MySqlParameter("@name", txtTankName.Text),
                new MySqlParameter("@cap", txtCapacity.Text),
                new MySqlParameter("@loc", txtLocation.Text)
            };

            if (DBHelper.ExecuteQuery(query, parameters))
            {
                MessageBox.Show("Tank saved successfully!");
                LoadTankData();
                ClearFields();
            }
        }

        // දත්ත යාවත්කාලීන කිරීම (Update)
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvTanks.CurrentRow == null || dgvTanks.CurrentRow.Index < 0)
            {
                MessageBox.Show("Please select a row to update.");
                return;
            }

            string id = dgvTanks.CurrentRow.Cells["tank_id"].Value.ToString();
            string query = "UPDATE tanks SET tank_name = @name, capacity_m3 = @cap, location = @loc WHERE tank_id = @id";

            MySqlParameter[] parameters = {
                new MySqlParameter("@name", txtTankName.Text),
                new MySqlParameter("@cap", txtCapacity.Text),
                new MySqlParameter("@loc", txtLocation.Text),
                new MySqlParameter("@id", id)
            };

            if (DBHelper.ExecuteQuery(query, parameters))
            {
                MessageBox.Show("Tank updated successfully!");
                LoadTankData();
                ClearFields();
            }
        }

        // දත්ත මකා දැමීම (Delete)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTanks.CurrentRow == null || dgvTanks.CurrentRow.Index < 0)
            {
                MessageBox.Show("Please select a row to delete.");
                return;
            }

            var confirmResult = MessageBox.Show("Are you sure to delete this tank?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                string id = dgvTanks.CurrentRow.Cells["tank_id"].Value.ToString();
                string query = "DELETE FROM tanks WHERE tank_id = @id";

                MySqlParameter[] parameters = { new MySqlParameter("@id", id) };

                if (DBHelper.ExecuteQuery(query, parameters))
                {
                    MessageBox.Show("Deleted successfully!");
                    LoadTankData();
                    ClearFields();
                }
            }
        }

        // DataGridView Click event - TextBox වලට දත්ත පෙන්වීම
        private void dgvTanks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTanks.Rows[e.RowIndex];
                txtTankName.Text = row.Cells["tank_name"].Value?.ToString();
                txtCapacity.Text = row.Cells["capacity_m3"].Value?.ToString();
                txtLocation.Text = row.Cells["location"].Value?.ToString();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => ClearFields();

        private void ClearFields()
        {
            txtTankName.Clear();
            txtCapacity.Clear();
            txtLocation.Clear();
        }

        // අනෙකුත් Navigation events
        private void btnHistory_Click(object sender, EventArgs e) { new HistoryOperation().Show(); this.Close(); }
        private void btnDashboard_Click(object sender, EventArgs e) { new MainDashboard().Show(); this.Close(); }
        private void btnUsers_Click(object sender, EventArgs e) { new UserInterface().Show(); this.Close(); }
        private void btnInputs_Click(object sender, EventArgs e) { new Inputs().Show(); this.Close(); }
        private void btnReports_Click(object sender, EventArgs e) { new DailyReportForm().Show(); this.Close(); }
        private void btnLogout_Click(object sender, EventArgs e) { new loginForm().Show(); this.Close(); }
        private void gasprogas_Click(object sender, EventArgs e) { new GasProduction().Show(); this.Close(); }
    }
}