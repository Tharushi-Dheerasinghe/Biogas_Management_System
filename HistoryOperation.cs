using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BiogasSystem
{
    public partial class HistoryOperation : Form
    {
        private string connectionString = "server=127.0.0.1;port=3307;database=biogas_db;uid=root;pwd=;";

        public HistoryOperation()
        {
            InitializeComponent();
        }

        private void HistoryOperation_Load(object sender, EventArgs e)
        {
            try
            {
                if (dateTimePicker1 != null && dateTimePicker2 != null)
                {
                    dateTimePicker1.Value = DateTime.Now.AddDays(-7);
                    dateTimePicker2.Value = DateTime.Now;
                }

                StyleHistoryGrid();
                LoadWasteTypesToComboBox();
                LoadAllHistoryData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StyleHistoryGrid()
        {
            if (dataGridView1 == null) return;

            Color sageGreen = Color.FromArgb(46, 117, 89);
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = sageGreen;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;

            dataGridView1.AutoGenerateColumns = false;

            if (dataGridView1.Columns.Count >= 5)
            {
                dataGridView1.Columns[0].DataPropertyName = "Input_id";
                dataGridView1.Columns[1].DataPropertyName = "Date";
                dataGridView1.Columns[2].DataPropertyName = "TankName"; // TankName තීරුව සක්‍රිය කරන ලදී
                dataGridView1.Columns[3].DataPropertyName = "WasteType";
                dataGridView1.Columns[4].DataPropertyName = "Weight";
            }
        }

        private void LoadWasteTypesToComboBox()
        {
            if (cmbWasteType == null) return;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT type_name FROM waste_types ORDER BY type_name ASC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        cmbWasteType.Items.Clear();
                        cmbWasteType.Items.Add("-- All Types --");
                        while (reader.Read())
                        {
                            cmbWasteType.Items.Add(reader["type_name"].ToString());
                        }
                    }
                    cmbWasteType.SelectedIndex = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading waste types dropdown: " + ex.Message);
                }
            }
        }

        private void LoadAllHistoryData()
        {
            if (dataGridView1 == null) return;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // waste_types වගුවෙන් තොරතුරු ගැනීමට Query එක JOIN ලෙස වෙනස් කළ හැක, 
                    // නමුත් ඔබේ logic එක අනුව මෙහි දත්ත පේළි සැකසුම (ProcessDatabaseTable) මගින් TankName වෙන් කරනු ලැබේ.
                    string query = "SELECT Input_id, date, waste_type, Weight FROM feeding_logs ORDER BY date DESC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dataGridView1.DataSource = ProcessDatabaseTable(dt);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("History Data Fetch Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private DataTable ProcessDatabaseTable(DataTable originalTable)
        {
            DataTable newTable = new DataTable();
            newTable.Columns.Add("Input_id");
            newTable.Columns.Add("Date");
            newTable.Columns.Add("TankName"); // එකතු කරන ලදී
            newTable.Columns.Add("WasteType");
            newTable.Columns.Add("Weight");

            foreach (DataRow row in originalTable.Rows)
            {
                DataRow newRow = newTable.NewRow();
                newRow["Input_id"] = row["Input_id"];
                newRow["Date"] = row["Date"];
                newRow["Weight"] = row["Weight"];

                string fullWasteType = row["waste_type"]?.ToString() ?? "";

                if (fullWasteType.Contains("|"))
                {
                    string[] parts = fullWasteType.Split('|');
                    newRow["TankName"] = parts[0].Trim(); // TankName වෙන් කරන ලදී

                    if (parts.Length > 1)
                    {
                        newRow["WasteType"] = parts[1].Trim();
                    }
                    else
                    {
                        newRow["WasteType"] = "";
                    }
                }
                else
                {
                    newRow["TankName"] = "";
                    newRow["WasteType"] = fullWasteType;
                }
                newTable.Rows.Add(newRow);
            }
            return newTable;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            string fromDate = dateTimePicker1.Value.ToString("yyyy-MM-dd 00:00:00");
            string toDate = dateTimePicker2.Value.ToString("yyyy-MM-dd 23:59:59");
            string selectedWaste = cmbWasteType.SelectedItem?.ToString();
            string searchText = cmbWasteType?.Text.Trim();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT Input_id, Date, Waste_Type, Weight FROM feeding_logs WHERE Date BETWEEN @from AND @to";

                    if (!string.IsNullOrEmpty(selectedWaste) && selectedWaste != "-- All Types --")
                        query += " AND waste_type LIKE @WasteType";

                    query += " ORDER BY date DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@From", fromDate);
                        cmd.Parameters.AddWithValue("@To", toDate);
                        if (!string.IsNullOrEmpty(selectedWaste) && selectedWaste != "-- All Types --")
                            cmd.Parameters.AddWithValue("@WasteType", "%" + selectedWaste + "%");

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            dataGridView1.DataSource = ProcessDatabaseTable(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Filter execution failed: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e) { button2_Click_1(sender, e); }
        private void button4_Click(object sender, EventArgs e) { new MainDashboard().Show(); this.Close(); }
        private void button5_Click(object sender, EventArgs e) { new UserInterface().Show(); this.Close(); }
        private void button6_Click(object sender, EventArgs e) { new Tanks().Show(); this.Close(); }
        private void button7_Click(object sender, EventArgs e) { new Inputs().Show(); this.Close(); }
        private void button8_Click(object sender, EventArgs e) { new DailyReportForm().Show(); this.Close(); }
        private void button9_Click(object sender, EventArgs e) { new HistoryOperation().Show(); this.Close(); }
        private void button3_Click(object sender, EventArgs e) { new mainlogonform().Show(); this.Close(); }
        private void gasprogas_Click(object sender, EventArgs e) { new GasProduction().Show(); this.Close(); }

        // ඉතිරි event handlers පවතින පරිදිම තබා ඇත...
        private void btnUsers_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void HistoryOperation_Load_1(object sender, EventArgs e) { }
    }
}