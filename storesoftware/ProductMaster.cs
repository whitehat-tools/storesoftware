using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;

namespace storesoftware
{
    public partial class ProductMaster : Form
    {
        string db = "store.db";

        public ProductMaster()
        {
            InitializeComponent();
            InitDb();
            LoadProducts();
        }

        void InitDb()
        {
            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();

            // 1️⃣ Create table if not exists (old table)
            var cmd = con.CreateCommand();
            cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Products(
        ProductId INTEGER PRIMARY KEY AUTOINCREMENT,
        ProductName TEXT
    );";
            cmd.ExecuteNonQuery();

            // 2️⃣ Add MinimumQty column if not exists
            cmd.CommandText = @"ALTER TABLE Products ADD COLUMN MinimumQty INTEGER DEFAULT 0;";
            try { cmd.ExecuteNonQuery(); } catch { /* ignore if column exists */ }

            // 3️⃣ Add MaximumQty column if not exists
            cmd.CommandText = @"ALTER TABLE Products ADD COLUMN MaximumQty INTEGER DEFAULT 0;";
            try { cmd.ExecuteNonQuery(); } catch { /* ignore if column exists */ }
        }


        void LoadProducts()
        {
            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT ProductId, ProductName, MinimumQty, MaximumQty FROM Products";
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            gridProducts.DataSource = dt;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text)) return;

            int minQty = 0;
            int maxQty = 0;

            int.TryParse(txtMinQty.Text.Trim(), out minQty);
            int.TryParse(txtMaxQty.Text.Trim(), out maxQty);

            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = @"INSERT INTO Products(ProductName, MinimumQty, MaximumQty)
                                VALUES(@name, @min, @max)";
            cmd.Parameters.AddWithValue("@name", txtProductName.Text.Trim());
            cmd.Parameters.AddWithValue("@min", minQty);
            cmd.Parameters.AddWithValue("@max", maxQty);
            cmd.ExecuteNonQuery();

            txtProductName.Clear();
            txtMinQty.Clear();
            txtMaxQty.Clear();
            LoadProducts();
        }
    }
}
