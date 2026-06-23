using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace BiogasSystem
{
    public partial class DailyReportForm : Form
    {


        public DailyReportForm()
        {
            InitializeComponent();
        }

        private void detailreports_Load(object sender, EventArgs e)
        {

        }



        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
        }

        private void LoadBarChart(string tankName, DateTime from, DateTime to)
        {

        }


        private void btnReports_Click(object sender, EventArgs e)
        {
            new DailyReportForm().Show(); this.Close();
        }
        private void btnDashboard_Click(object sender, EventArgs e) { new MainDashboard().Show(); this.Close(); }
        private void btnHistory_Click(object sender, EventArgs e) { new HistoryOperation().Show(); this.Close(); }
        private void btnLogout_Click(object sender, EventArgs e) { new loginForm().Show(); this.Close(); }
        private void chartBar_Click(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }

        private void btnGenerateReport_Click_1(object sender, EventArgs e)
        {
            string connStr = "Server=localhost;Port=3307;Database=biogas_db;uid=root;pwd=;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    // Fetching data based on the selected date range
                    string query = "SELECT production_id, date, gas_volume_m3, notes FROM gas_production WHERE date BETWEEN @from AND @to";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@from", dtpFrom.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@to", dtpTo.Value.ToString("yyyy-MM-dd"));

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);


                        dataGridView1.AutoGenerateColumns = false;
                        dataGridView1.DataSource = dt;

                        dataGridView1.Columns["notes"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

                        dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}