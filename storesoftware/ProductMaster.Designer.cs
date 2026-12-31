using System.Windows.Forms;

namespace storesoftware
{
    partial class ProductMaster
    {
        private TextBox txtProductName, txtMinQty, txtMaxQty;
        private Button btnAdd;
        private DataGridView gridProducts;

        private void InitializeComponent()
        {
            txtProductName = new TextBox { Left = 20, Top = 20, Width = 150, PlaceholderText = "Product Name" };
            txtMinQty = new TextBox { Left = 180, Top = 20, Width = 60, PlaceholderText = "Min Qty" };
            txtMaxQty = new TextBox { Left = 250, Top = 20, Width = 60, PlaceholderText = "Max Qty" };
            btnAdd = new Button { Left = 320, Top = 20, Width = 100, Text = "Add Product" };
            btnAdd.Click += btnAdd_Click;

            gridProducts = new DataGridView
            {
                Left = 20,
                Top = 60,
                Width = 500,
                Height = 300,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Controls.AddRange(new Control[] { txtProductName, txtMinQty, txtMaxQty, btnAdd, gridProducts });

            Text = "Product Master";
            ClientSize = new System.Drawing.Size(560, 380);
        }
    }
}
