using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace storesoftware
{
    public partial class SaleStockHistoryReportForm : Form
    {
        string db = "store.db";

        public SaleStockHistoryReportForm()
        {
            InitializeComponent();
            LoadProducts();
            LoadStockHistory();

            btnApplyFilter.Click += BtnApplyFilter_Click;
            btnSelectAll.Click += BtnSelectAll_Click;
            btnDeselectAll.Click += BtnDeselectAll_Click;
        }

        private void BtnApplyFilter_Click(object sender, EventArgs e) => LoadStockHistory();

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
                chkProducts.Items.Add(new ReportProductItem
                {
                    ProductId = Convert.ToInt32(row["ProductId"]),
                    ProductName = row["ProductName"].ToString()
                });
            }
        }

        private void LoadStockHistory()
        {
            var selectedProducts = chkProducts.CheckedItems
                .Cast<ReportProductItem>()
                .Select(x => x.ProductId)
                .ToList();

            string dateFrom = dtpFrom.Value.Date.ToString("yyyy-MM-dd");
            string dateTo = dtpTo.Value.Date.ToString("yyyy-MM-dd");

            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();

            string productFilter = "";
            if (selectedProducts.Count > 0)
                productFilter = $"AND st.ProductId IN ({string.Join(",", selectedProducts)})";

            cmd.CommandText = $@"
                SELECT 
                    p.ProductName AS 'Product Name',
                    st.PackingDate AS 'Stock In Date',
                    st.Quantity AS 'Stock Quantity',
                    st.Location,
                    st.Quantity - IFNULL(sold_total.TotalSold, 0) AS RemainingQty
                FROM Stock st
                JOIN Products p ON st.ProductId = p.ProductId
                LEFT JOIN (
                    SELECT s.StockId, SUM(sl.Quantity) AS TotalSold
                    FROM Stock s
                    LEFT JOIN Sale sl 
                        ON sl.ProductId = s.ProductId
                        AND date(sl.SaleDate) >= date(s.PackingDate)
                    GROUP BY s.StockId
                ) AS sold_total ON sold_total.StockId = st.StockId
                WHERE date(st.PackingDate) BETWEEN @dateFrom AND @dateTo
                " + productFilter + @"
                ORDER BY p.ProductName, date(st.PackingDate);
            ";

            cmd.Parameters.AddWithValue("@dateFrom", dateFrom);
            cmd.Parameters.AddWithValue("@dateTo", dateTo);

            var dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            // Clear previous columns to avoid type conflicts
            dgvReport.SuspendLayout();
            dgvReport.Columns.Clear();
            dgvReport.DataSource = dt;
            dgvReport.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            dgvReport.RowTemplate.Height = 25;

            // Ensure numeric columns are treated correctly
            if (dgvReport.Columns.Contains("Stock Quantity"))
                dgvReport.Columns["Stock Quantity"].ValueType = typeof(int);
            if (dgvReport.Columns.Contains("RemainingQty"))
                dgvReport.Columns["RemainingQty"].ValueType = typeof(int);
            if (dgvReport.Columns.Contains("Stock In Date"))
                dgvReport.Columns["Stock In Date"].ValueType = typeof(string);

            dgvReport.ResumeLayout();
        }

        public class ReportProductItem
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public override string ToString() => ProductName;
        }
    }
}
