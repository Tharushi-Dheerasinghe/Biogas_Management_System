using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace BiogasSystem
{
    public partial class MainDashboard : Form
    {
        private string connectionString = "server=127.0.0.1;port=3307;database=biogas_db;uid=root;pwd=;";
        private System.Windows.Forms.Timer refreshTimer;

        public MainDashboard()
        {
            InitializeComponent();
            SetupAutoRefresh();
        }

        private void MainDashboard_Load(object sender, EventArgs e)
        {

            LoadDashboardData();
        }

        private void SetupAutoRefresh()
        {
            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 30000;
            refreshTimer.Tick += (s, e) => LoadDashboardData();
            refreshTimer.Start();
        }

        private void LoadDashboardData()
        {
            try
            {
                UpdateTopCards();
                LoadRecentWasteInputs();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Dashboard Refresh Error: " + ex.Message);
            }
        }

        private void UpdateTopCards() { }

        private void LoadRecentWasteInputs()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                  
                    string query = "SELECT Date, SUBSTRING_INDEX(Waste_Type, '|', 1) AS Tank, " +
                                   "SUBSTRING_INDEX(Waste_Type, '|', -1) AS Type, Weight " +
                                   "FROM feeding_logs ORDER BY Date DESC LIMIT 5";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.AutoGenerateColumns = false;

                  
                    if (dataGridView1.Columns.Count >= 4)
                    {
                        dataGridView1.Columns[0].DataPropertyName = "Date";
                        dataGridView1.Columns[1].DataPropertyName = "Tank";
                        dataGridView1.Columns[2].DataPropertyName = "Type";
                        dataGridView1.Columns[3].DataPropertyName = "Weight";
                    }

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (refreshTimer != null) { refreshTimer.Stop(); refreshTimer.Dispose(); }
            base.OnFormClosing(e);
        }

        private void label6_Click(object sender, EventArgs e) { new loginForm().Show(); this.Close(); }
        private void Users_Click(object sender, EventArgs e) { new UserInterface().Show(); this.Close(); }
        private void Tanks_Click(object sender, EventArgs e) { new Tanks().Show(); this.Close(); }
        private void history_Click(object sender, EventArgs e) { new HistoryOperation().Show(); this.Close(); }
        private void reports_Click(object sender, EventArgs e) { new DailyReportForm().Show(); this.Close(); }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dashboard_Click(object sender, EventArgs e) { }
        private void Menu_Click(object sender, EventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}
    