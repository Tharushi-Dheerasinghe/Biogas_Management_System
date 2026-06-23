using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace BiogasSystem
{
    public partial class Inputs : Form
    {
        string connString = "server=localhost;port=3307;user=root;database=biogas_db;password=;";

        public Inputs()
        {
            InitializeComponent();
        }

        private void Inputs_Load(object sender, EventArgs e)
        {
            LoadGrid();
            LoadTankNames();
            LoadWasteTypes();
        }

        private void btnSaveFeeding_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    string customTime = dtpFeedingDate.Value.ToString("HH:mm:ss");
                    string fullDetails = cmbTank.Text.Trim() + " | " + cmbWasteType.Text.Trim() + " | " + customTime;

                    string query = "INSERT INTO feeding_logs (Date, Waste_Type, Weight) VALUES (@Date, @Waste_Type, @Weight)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Date", dtpFeedingDate.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@Waste_Type", fullDetails);
                        cmd.Parameters.AddWithValue("@Weight", txtWeight.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadGrid();
                    txtWeight.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadGrid()
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    




                     string query = "SELECT Date, Waste_Type, Weight FROM feeding_logs WHERE DATE(date) = CURDATE() ORDER BY Input_id DESC";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    DataTable formattedDt = new DataTable();
                    formattedDt.Columns.Add("Date", typeof(string));
                    formattedDt.Columns.Add("tank_name", typeof(string));
                    formattedDt.Columns.Add("Waste_Type", typeof(string));
                    formattedDt.Columns.Add("Weight", typeof(decimal));

                    foreach (DataRow row in dt.Rows)
                    {
                        DataRow newRow = formattedDt.NewRow();
                        DateTime dbDate = Convert.ToDateTime(row["date"]);
                        string displayDate = dbDate.ToString("dd/MM/yyyy");
                        string displayTank = "";
                        string displayWaste = row["Waste_Type"].ToString();
                        string rawWaste = row["Waste_Type"].ToString();

                        if (rawWaste.Contains("|"))
                        {
                            string[] parts = rawWaste.Split('|');
                            if (parts.Length >= 2)
                            {
                                displayTank = parts[0].Trim();
                                displayWaste = parts[1].Trim();
                            }
                            if (parts.Length > 2)
                            {
                                string exactTime = parts[2].Trim();
                                displayDate = dbDate.ToString("dd/MM/yyyy") + " " + exactTime;
                            }
                        }

                        newRow["Date"] = displayDate;
                        newRow["tank_name"] = displayTank;
                        newRow["Waste_Type"] = displayWaste;
                        newRow["Weight"] = row["Weight"];
                        formattedDt.Rows.Add(newRow);
                    }

                    dgvFeedingHistor.DataSource = formattedDt;
                }
                catch (Exception ex) { MessageBox.Show("Grid Load Error: " + ex.Message); }
            }
        }

        private void LoadTankNames()
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT tank_name FROM tanks";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbTank.DataSource = dt;
                    cmbTank.DisplayMember = "tank_name";
                    cmbTank.ValueMember = "tank_name";
                }
                catch (Exception ex) { MessageBox.Show("Tank Load Error: " + ex.Message); }
            }
        }

        private void LoadWasteTypes()
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT type_name FROM Waste_Types";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbWasteType.DataSource = dt;
                    cmbWasteType.DisplayMember = "type_name";
                    cmbWasteType.ValueMember = "type_name";
                }
                catch (Exception ex) { MessageBox.Show("Waste Type Load Error: " + ex.Message); }
            }
        }

        // Navigation Buttons
        private void btnDashboard_Click(object sender, EventArgs e) { new MainDashboard().Show(); this.Close(); }
        private void btnUsers_Click(object sender, EventArgs e) { new UserInterface().Show(); this.Close(); }
        private void btnTanks_Click(object sender, EventArgs e) { new Tanks().Show(); this.Close(); }
        private void btnReports_Click(object sender, EventArgs e) { new DailyReportForm().Show(); this.Close(); }
        private void btnHistory_Click(object sender, EventArgs e) { new HistoryOperation().Show(); this.Close(); }
        private void btnLogout_Click(object sender, EventArgs e) { new loginForm().Show(); this.Close(); }
        private void btnInputs_Click(object sender, EventArgs e) { }
        private void gasprogas_Click(object sender, EventArgs e) { new GasProduction().Show(); this.Close(); }
        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void cmbWasteType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}