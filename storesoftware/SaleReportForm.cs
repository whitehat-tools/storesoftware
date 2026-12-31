using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;

namespace storesoftware
{
    public partial class SaleReportForm : Form
    {
        string db = "store.db";

        public SaleReportForm()
        {
            InitializeComponent();
            InitDb();      // Ensure Sale table exists
            LoadParties();
        }

        // Create Sale table if missing
        void InitDb()
        {
            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Sale(
                    SaleId INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductId INTEGER NOT NULL,
                    PartyId INTEGER NOT NULL,
                    SaleDate TEXT NOT NULL,
                    Quantity INTEGER NOT NULL,
                    FOREIGN KEY(ProductId) REFERENCES Products(ProductId),
                    FOREIGN KEY(PartyId) REFERENCES Party(PartyId)
                );
            ";
            cmd.ExecuteNonQuery();
        }

        void LoadParties()
        {
            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT PartyId, PartyName FROM Party ORDER BY PartyName";
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            // Add "All Parties" row at first
            DataRow allRow = dt.NewRow();
            allRow["PartyId"] = 0;
            allRow["PartyName"] = "All Parties";
            dt.Rows.InsertAt(allRow, 0);

            cmbParty.DataSource = dt;
            cmbParty.DisplayMember = "PartyName";
            cmbParty.ValueMember = "PartyId";
            cmbParty.SelectedIndex = 0; // Default = All Parties
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            int partyId = cmbParty.SelectedValue != null ? Convert.ToInt32(cmbParty.SelectedValue) : 0;
            string startDate = dtStart.Value.ToString("yyyy-MM-dd");
            string endDate = dtEnd.Value.ToString("yyyy-MM-dd");

            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();

            cmd.CommandText = @"
                SELECT p.PartyName, pr.ProductName, s.SaleDate, s.Quantity
                FROM Sale s
                JOIN Party p ON s.PartyId = p.PartyId
                JOIN Products pr ON s.ProductId = pr.ProductId
                WHERE (@partyId = 0 OR s.PartyId = @partyId)
                  AND date(s.SaleDate) BETWEEN @start AND @end
                ORDER BY date(s.SaleDate) ASC
            ";
            cmd.Parameters.AddWithValue("@partyId", partyId);
            cmd.Parameters.AddWithValue("@start", startDate);
            cmd.Parameters.AddWithValue("@end", endDate);

            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            gridReport.DataSource = dt;
            gridReport.AutoResizeColumns();
        }
    }
}
