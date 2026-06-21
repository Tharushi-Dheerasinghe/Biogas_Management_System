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

                    string query = "INSERT INTO feeding_logs (date, waste_type, quantity_kg) VALUES (@date, @waste, @weight)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                     
                        cmd.Parameters.AddWithValue("@date", dtpFeedingDate.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@waste", fullDetails);
                        cmd.Parameters.AddWithValue("@weight", txtWeight.Text.Trim());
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
                    string query = "SELECT date, waste_type, quantity_kg FROM feeding_logs ORDER BY log_id DESC";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    DataTable formattedDt = new DataTable();
                    formattedDt.Columns.Add("date", typeof(string));
                    formattedDt.Columns.Add("tank_name", typeof(string));
                    formattedDt.Columns.Add("waste_type", typeof(string));
                    formattedDt.Columns.Add("quantity_kg", typeof(decimal));

                    foreach (DataRow row in dt.Rows)
                    {
                        DataRow newRow = formattedDt.NewRow();

                        
                        DateTime dbDate = Convert.ToDateTime(row["date"]);
                        string displayDate = dbDate.ToString("dd/MM/yyyy");
                        string displayTank = "";
                        string displayWaste = row["waste_type"].ToString();

                        string rawWaste = row["waste_type"].ToString();

                       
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

                        newRow["date"] = displayDate;
                        newRow["tank_name"] = displayTank;
                        newRow["waste_type"] = displayWaste;
                        newRow["quantity_kg"] = row["quantity_kg"];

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
                    string query = "SELECT type_name FROM waste_types";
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
    }
}