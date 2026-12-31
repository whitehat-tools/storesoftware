using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;

namespace storesoftware
{
    public partial class SaleForm : Form
    {
        string db = "store.db";
        int editSaleId = 0; // 0 = Add mode, >0 = Edit mode

        public SaleForm()
        {
            InitializeComponent();
            InitDb();
            LoadParties();
            LoadProducts();
            LoadSalesReport();

            gridSales.CellDoubleClick += gridSales_CellDoubleClick;
        }

        void InitDb()
        {
            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Sale(
                SaleId INTEGER PRIMARY KEY AUTOINCREMENT,
                ProductId INTEGER NOT NULL,
                PartyId INTEGER NOT NULL,
                SaleDate TEXT NOT NULL,
                Quantity INTEGER NOT NULL
            );";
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

            cmbParty.DisplayMember = "PartyName";
            cmbParty.ValueMember = "PartyId";
            cmbParty.DataSource = dt;
        }

        void LoadProducts()
        {
            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT ProductId, ProductName FROM Products ORDER BY ProductName";
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductId";
            cmbProduct.DataSource = dt;
        }

        private void btnAddSale_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Invalid Quantity");
                return;
            }

            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();

            if (editSaleId == 0)
            {
                // INSERT
                cmd.CommandText = @"INSERT INTO Sale(ProductId, PartyId, SaleDate, Quantity)
                                    VALUES(@p, @pa, @d, @q)";
            }
            else
            {
                // UPDATE
                cmd.CommandText = @"UPDATE Sale SET
                                    ProductId=@p,
                                    PartyId=@pa,
                                    SaleDate=@d,
                                    Quantity=@q
                                    WHERE SaleId=@id";
                cmd.Parameters.AddWithValue("@id", editSaleId);
            }

            cmd.Parameters.AddWithValue("@p", cmbProduct.SelectedValue);
            cmd.Parameters.AddWithValue("@pa", cmbParty.SelectedValue);
            cmd.Parameters.AddWithValue("@d", dtpSaleDate.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@q", qty);
            cmd.ExecuteNonQuery();

            ClearForm();
            LoadSalesReport();
        }

        void LoadSalesReport()
        {
            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = @"SELECT 
                                s.SaleId,
                                p.PartyName,
                                pr.ProductName,
                                s.SaleDate,
                                s.Quantity,
                                s.PartyId,
                                s.ProductId
                                FROM Sale s
                                JOIN Party p ON s.PartyId = p.PartyId
                                JOIN Products pr ON s.ProductId = pr.ProductId
                                ORDER BY s.SaleId DESC";

            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            gridSales.DataSource = dt;

            // hide ids
            gridSales.Columns["SaleId"].Visible = false;
            gridSales.Columns["PartyId"].Visible = false;
            gridSales.Columns["ProductId"].Visible = false;
        }

        private void gridSales_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = gridSales.Rows[e.RowIndex];

            editSaleId = Convert.ToInt32(row.Cells["SaleId"].Value);

            cmbParty.SelectedValue = row.Cells["PartyId"].Value;
            cmbProduct.SelectedValue = row.Cells["ProductId"].Value;
            dtpSaleDate.Value = DateTime.Parse(row.Cells["SaleDate"].Value.ToString());
            txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
        }

        void ClearForm()
        {
            txtQuantity.Clear();
            editSaleId = 0;
        }
    }
}
