using System.Windows.Forms;

namespace storesoftware
{
    partial class StockForm
    {
        private ComboBox cmbProduct;
        private TextBox txtQty;
        private TextBox txtLocation;
        private DateTimePicker dtExpiry;
        private Button btnStockIn;
        private Button btnDelete;
        private DataGridView gridStock;

        private void InitializeComponent()
        {
            cmbProduct = new ComboBox();
            txtQty = new TextBox();
            dtExpiry = new DateTimePicker();
            txtLocation = new TextBox();
            btnStockIn = new Button();
            btnDelete = new Button();
            gridStock = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)gridStock).BeginInit();
            SuspendLayout();

            // ================= cmbProduct =================
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.Location = new System.Drawing.Point(20, 20);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new System.Drawing.Size(180, 23);
            cmbProduct.TabIndex = 0;

            // ================= txtQty =================
            txtQty.Location = new System.Drawing.Point(210, 20);
            txtQty.Name = "txtQty";
            txtQty.PlaceholderText = "Qty";
            txtQty.Size = new System.Drawing.Size(60, 23);
            txtQty.TabIndex = 1;

            // ================= dtExpiry =================
            dtExpiry.Format = DateTimePickerFormat.Short;
            dtExpiry.Location = new System.Drawing.Point(280, 20);
            dtExpiry.Name = "dtExpiry";
            dtExpiry.Size = new System.Drawing.Size(110, 23);
            dtExpiry.TabIndex = 2;

            // ================= txtLocation =================
            txtLocation.Location = new System.Drawing.Point(400, 20);
            txtLocation.Name = "txtLocation";
            txtLocation.PlaceholderText = "Location";
            txtLocation.Size = new System.Drawing.Size(120, 23);
            txtLocation.TabIndex = 3;

            // ================= btnStockIn =================
            btnStockIn.Location = new System.Drawing.Point(530, 18);
            btnStockIn.Name = "btnStockIn";
            btnStockIn.Size = new System.Drawing.Size(90, 27);
            btnStockIn.TabIndex = 4;
            btnStockIn.Text = "Stock In";
            btnStockIn.UseVisualStyleBackColor = true;
            btnStockIn.Click += btnStockIn_Click;

            // ================= btnDelete =================
            btnDelete.Location = new System.Drawing.Point(630, 18);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(90, 27);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            // ================= gridStock =================
            gridStock.AllowUserToAddRows = false;
            gridStock.AllowUserToDeleteRows = false;
            gridStock.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridStock.Location = new System.Drawing.Point(20, 65);
            gridStock.MultiSelect = false;
            gridStock.Name = "gridStock";
            gridStock.ReadOnly = true;
            gridStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridStock.Size = new System.Drawing.Size(760, 300);
            gridStock.TabIndex = 6;
            gridStock.CellDoubleClick += gridStock_CellDoubleClick;

            // ================= StockForm =================
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(804, 391);
            Controls.Add(gridStock);
            Controls.Add(btnDelete);
            Controls.Add(btnStockIn);
            Controls.Add(txtLocation);
            Controls.Add(dtExpiry);
            Controls.Add(txtQty);
            Controls.Add(cmbProduct);
            Name = "StockForm";
            Text = "Stock In / Stock Report";

            ((System.ComponentModel.ISupportInitialize)gridStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
