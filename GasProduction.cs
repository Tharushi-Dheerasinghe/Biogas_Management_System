using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BiogasSystem
{
    public partial class GasProduction : Form
    {
        private string connectionString = "server=127.0.0.1;port=3307;database=biogas_db;uid=root;pwd=;";

        public GasProduction()
        {
            InitializeComponent();
        }

        private void LoadTanksIntoDropDown()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT tank_id, tank_name FROM tanks";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);

                            cmbTank.DataSource = dt;
                            cmbTank.DisplayMember = "tank_name";
                            cmbTank.ValueMember = "tank_id";
                            cmbTank.SelectedIndex = -1;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading tanks: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadExistingReadings()
        {
            dgvReadings.Rows.Clear();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT date, gas_volume_m3, notes FROM gas_production ORDER BY date DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dateVal   = Convert.ToDateTime(reader["date"]).ToString("yyyy-MM-dd");
                            string volumeVal = reader["gas_volume_m3"].ToString();
                            string notes     = reader["notes"].ToString();

                            // Parse the stored notes string:
                            // Format: "Tank: <name>, Methane: <val>%, Humidity: <val>%, Temp: <val>°C, Status: <status>"
                            string tankName  = "";
                            string methane   = "";
                            string status    = "";

                            foreach (string part in notes.Split(','))
                            {
                                string trimmed = part.Trim();
                                if (trimmed.StartsWith("Tank:"))
                                    tankName = trimmed.Substring(5).Trim();
                                else if (trimmed.StartsWith("Methane:"))
                                    methane = trimmed.Substring(8).Trim().TrimEnd('%').Trim();
                                else if (trimmed.StartsWith("Status:"))
                                    status = trimmed.Substring(7).Trim();
                            }

                            dgvReadings.Rows.Add(tankName, dateVal, volumeVal, methane, status);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading existing records: " + ex.Message,
                                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void GasProduction_Load(object sender, EventArgs e)
        {
            LoadTanksIntoDropDown();
            LoadExistingReadings();
        }

        private void btnSaveReading1_Click(object sender, EventArgs e)
        {
            if (cmbTank.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Tank before saving!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtGasVolume.Text))
            {
                MessageBox.Show("Please enter the Gas Volume!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedTankName = cmbTank.Text;
            DateTime readingDate = dtpDate.Value;
            decimal gasVolume = Convert.ToDecimal(txtGasVolume.Text);

            decimal methane = string.IsNullOrEmpty(txtMethane.Text) ? 0 : Convert.ToDecimal(txtMethane.Text);
            decimal humidity = string.IsNullOrEmpty(txtHumidity.Text) ? 0 : Convert.ToDecimal(txtHumidity.Text);
            decimal temperature = string.IsNullOrEmpty(txtTemperature.Text) ? 0 : Convert.ToDecimal(txtTemperature.Text);

            if (temperature > 45)
            {
                MessageBox.Show($"⚠️ DANGER ALERT: Tank {selectedTankName} temperature is critically HIGH ({temperature}°C)! Please check the cooling valves.",
                                "Critical Safety Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            string statusText = temperature > 45 ? "High Temp" : "Stable";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO gas_production (date, gas_volume_m3, notes) VALUES (@date, @gas_volume, @notes)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@date", readingDate.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@gas_volume", gasVolume);
                        cmd.Parameters.AddWithValue("@notes", $"Tank: {selectedTankName}, Methane: {methane}%, Humidity: {humidity}%, Temp: {temperature}°C, Status: {statusText}");

                        cmd.ExecuteNonQuery();
                    }

                    dgvReadings.Rows.Add(selectedTankName, readingDate.ToString("yyyy-MM-dd"), gasVolume, methane, statusText);
                    MessageBox.Show("Gas production reading saved to database and table successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving data to Database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearFields()
        {
            txtGasVolume.Clear();
            txtMethane.Clear();
            txtHumidity.Clear();
            txtTemperature.Clear();
            cmbTank.SelectedIndex = -1;
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void dgvReadings_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void btnSaveReading_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void dgvReadings_CellContentClick_1(object sender, DataGridViewCellEventArgs e) { }
        private void label2_Click_1(object sender, EventArgs e) { }
        private void cmbTank_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dgvReadings_CellContentClick_2(object sender, DataGridViewCellEventArgs e) { }
        private void gasprogas_Click(object sender, EventArgs e)
        {
            GasProduction newpage = new GasProduction();
            newpage.ShowDialog();
            this.Hide();
        }

        private void gasprologout_Click(object sender, EventArgs e)
        {
            mainlogonform dashboard = new mainlogonform();
            dashboard.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainDashboard newpage = new MainDashboard();
            newpage.ShowDialog();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            UserInterface newpage = new UserInterface();
            newpage.ShowDialog();
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Tanks newpage = new Tanks();
            newpage.ShowDialog();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Inputs newpage = new Inputs();
            newpage.ShowDialog();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DailyReportForm newpage = new DailyReportForm();
            newpage.ShowDialog();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            HistoryOperation newpage = new HistoryOperation();
            newpage.ShowDialog();
            this.Hide();
        }
    }
}