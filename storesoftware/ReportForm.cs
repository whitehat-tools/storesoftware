using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace storesoftware
{
    public partial class ReportForm : Form
    {
        string db = "store.db";

        public ReportForm()
        {
            InitializeComponent();
            LoadProducts();        // Load products into CheckedListBox
            LoadStockReport();     // Load initial report
            gridReport.CellFormatting += gridReport_CellFormatting;

            // Button events
            btnApplyFilter.Click += BtnApplyFilter_Click;
            btnSelectAll.Click += BtnSelectAll_Click;
            btnDeselectAll.Click += BtnDeselectAll_Click;
        }

        // ================= Load Products into CheckedListBox =================
        private void LoadProducts()
        {
            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT ProductId, ProductName FROM Products ORDER BY ProductName";
            var dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            chkProducts.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                // Store ProductId as item value using Tag
                chkProducts.Items.Add(new ProductItem
                {
                    ProductId = Convert.ToInt32(row["ProductId"]),
                    ProductName = row["ProductName"].ToString()
                });
            }
        }

        // ================= Apply Filter Button Click =================
        private void BtnApplyFilter_Click(object sender, EventArgs e)
        {
            LoadStockReport();
        }

        private void BtnSelectAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < chkProducts.Items.Count; i++)
                chkProducts.SetItemChecked(i, true);
        }

        private void BtnDeselectAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < chkProducts.Items.Count; i++)
                chkProducts.SetItemChecked(i, false);
        }

        // ================= Load Stock Report =================
        private void LoadStockReport()
        {
            var selectedProducts = chkProducts.CheckedItems
                .Cast<ProductItem>()
                .Select(x => x.ProductId)
                .ToList();

            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();

            string filterCondition = "";
            if (selectedProducts.Count > 0)
            {
                // Filter only selected products
                string ids = string.Join(",", selectedProducts);
                filterCondition = $"AND sw.ProductId IN ({ids})";
            }

            cmd.CommandText = $@"
    WITH StockWithSales AS (
        SELECT 
            s.StockId,
            s.ProductId,
            s.Quantity AS StockQty,
            IFNULL(SUM(sl.Quantity),0) AS SoldQty,
            s.Quantity - IFNULL(SUM(sl.Quantity),0) AS RemainingQty
        FROM Stock s
        LEFT JOIN Sale sl 
            ON sl.ProductId = s.ProductId
            AND date(sl.SaleDate) >= date(s.PackingDate)
        GROUP BY s.StockId
    )
    SELECT 
        p.ProductName,
        SUM(sw.RemainingQty) AS TotalQty,

        -- ✅ TOTAL SALE (FROM SaleForm DATA)
        IFNULL((
            SELECT SUM(sl2.Quantity) 
            FROM Sale sl2 
            WHERE sl2.ProductId = p.ProductId
        ), 0) AS TotalSale,

        p.MinimumQty,
        p.MaximumQty
    FROM StockWithSales sw
    JOIN Products p ON sw.ProductId = p.ProductId
    WHERE sw.RemainingQty > 0
    {filterCondition}
    GROUP BY p.ProductId, p.ProductName, p.MinimumQty, p.MaximumQty
    ORDER BY p.ProductName;
";


            var dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            gridReport.DataSource = dt;
        }

        // ================= Cell Formatting =================
        private void gridReport_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (gridReport.Columns[e.ColumnIndex].HeaderText == "TotalQty")
            {
                if (e.Value == DBNull.Value) return;

                int qty = Convert.ToInt32(e.Value);
                int min = Convert.ToInt32(gridReport.Rows[e.RowIndex].Cells["MinimumQty"].Value ?? 0);
                int max = Convert.ToInt32(gridReport.Rows[e.RowIndex].Cells["MaximumQty"].Value ?? int.MaxValue);

                if (qty <= min)
                    e.CellStyle.BackColor = System.Drawing.Color.Red;
                else if (qty >= max)
                    e.CellStyle.BackColor = System.Drawing.Color.LightGreen;
            }
        }
    }

    // Helper class to store ProductId and ProductName in CheckedListBox
    public class ProductItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public override string ToString() => ProductName;
    }
}
