using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;

namespace storesoftware
{
    public partial class StockForm : Form
    {
        string db = "store.db";
        int selectedStockId = 0;

        public StockForm()
        {
            InitializeComponent();
            InitDb();
            LoadProducts();
            LoadStock();
        }

        // ================= DATABASE =================
        void InitDb()
        {
            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Stock(
                StockId INTEGER PRIMARY KEY AUTOINCREMENT,
                ProductId INTEGER NOT NULL,
                PackingDate TEXT NOT NULL,
                Quantity INTEGER NOT NULL,
                Location TEXT,
                FOREIGN KEY(ProductId) REFERENCES Products(ProductId)
            );";
            cmd.ExecuteNonQuery();
        }

        // ================= PRODUCTS =================
        void LoadProducts()
        {
            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT ProductId, ProductName FROM Products";
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            cmbProduct.DataSource = dt;
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductId";
        }

        // ================= STOCK LOAD =================
        void LoadStock()
        {
            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = @"SELECT 
                                s.StockId,
                                p.ProductName,
                                s.PackingDate,
                                s.Quantity,
                                s.Location
                                FROM Stock s
                                JOIN Products p ON s.ProductId = p.ProductId
                                ORDER BY date(s.PackingDate)";
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            gridStock.DataSource = dt;

            gridStock.Columns["StockId"].Visible = false;
        }

        // ================= INSERT / UPDATE =================
        private void btnStockIn_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue == null || string.IsNullOrWhiteSpace(txtQty.Text))
                return;

            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();

            if (selectedStockId == 0)
            {
                // CREATE
                cmd.CommandText = @"INSERT INTO Stock
                    (ProductId, PackingDate, Quantity, Location)
                    VALUES (@p,@e,@q,@l)";
            }
            else
            {
                // UPDATE
                cmd.CommandText = @"UPDATE Stock SET
                    ProductId=@p,
                    PackingDate=@e,
                    Quantity=@q,
                    Location=@l
                    WHERE StockId=@id";

                cmd.Parameters.AddWithValue("@id", selectedStockId);
            }

            cmd.Parameters.AddWithValue("@p", cmbProduct.SelectedValue);
            cmd.Parameters.AddWithValue("@e", dtExpiry.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@q", int.Parse(txtQty.Text));
            cmd.Parameters.AddWithValue("@l", txtLocation.Text.Trim());

            cmd.ExecuteNonQuery();

            ClearForm();
            LoadStock();
        }

        // ================= GRID DOUBLE CLICK (EDIT) =================
        private void gridStock_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = gridStock.Rows[e.RowIndex];

            selectedStockId = Convert.ToInt32(row.Cells["StockId"].Value);

            cmbProduct.Text = row.Cells["ProductName"].Value.ToString();
            dtExpiry.Value = DateTime.Parse(row.Cells["PackingDate"].Value.ToString());
            txtQty.Text = row.Cells["Quantity"].Value.ToString();
            txtLocation.Text = row.Cells["Location"].Value.ToString();

            btnStockIn.Text = "Update";
        }

        // ================= DELETE =================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedStockId == 0) return;

            var confirm = MessageBox.Show("Delete this record?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM Stock WHERE StockId=@id";
            cmd.Parameters.AddWithValue("@id", selectedStockId);
            cmd.ExecuteNonQuery();

            ClearForm();
            LoadStock();
        }

        // ================= CLEAR =================
        void ClearForm()
        {
            selectedStockId = 0;
            txtQty.Clear();
            txtLocation.Clear();
            btnStockIn.Text = "Stock In";
        }
    }
}
