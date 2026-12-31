namespace storesoftware
{
    partial class SaleForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbParty;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.DateTimePicker dtpSaleDate;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Button btnAddSale;
        private System.Windows.Forms.DataGridView gridSales;
        private System.Windows.Forms.Label lblParty, lblProduct, lblDate, lblQuantity;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbParty = new System.Windows.Forms.ComboBox();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.dtpSaleDate = new System.Windows.Forms.DateTimePicker();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.btnAddSale = new System.Windows.Forms.Button();
            this.gridSales = new System.Windows.Forms.DataGridView();
            this.lblParty = new System.Windows.Forms.Label();
            this.lblProduct = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridSales)).BeginInit();
            this.SuspendLayout();
            // 
            // Labels
            this.lblParty.Text = "Party:";
            this.lblParty.Location = new System.Drawing.Point(20, 20);

            this.lblProduct.Text = "Product:";
            this.lblProduct.Location = new System.Drawing.Point(20, 60);

            this.lblDate.Text = "Sale Date:";
            this.lblDate.Location = new System.Drawing.Point(20, 100);

            this.lblQuantity.Text = "Quantity:";
            this.lblQuantity.Location = new System.Drawing.Point(20, 140);

            // 
            // ComboBoxes
            this.cmbParty.Location = new System.Drawing.Point(100, 20);
            this.cmbParty.Size = new System.Drawing.Size(200, 24);

            this.cmbProduct.Location = new System.Drawing.Point(100, 60);
            this.cmbProduct.Size = new System.Drawing.Size(200, 24);
            // 
            // DateTimePicker
            this.dtpSaleDate.Location = new System.Drawing.Point(100, 100);
            this.dtpSaleDate.Size = new System.Drawing.Size(200, 22);
            // 
            // TextBox
            this.txtQuantity.Location = new System.Drawing.Point(100, 140);
            this.txtQuantity.Size = new System.Drawing.Size(200, 22);
            // 
            // Button
            this.btnAddSale.Text = "Add Sale";
            this.btnAddSale.Location = new System.Drawing.Point(100, 180);
            this.btnAddSale.Click += new System.EventHandler(this.btnAddSale_Click);
            // 
            // DataGridView
            this.gridSales.Location = new System.Drawing.Point(20, 220);
            this.gridSales.Size = new System.Drawing.Size(600, 200);
            this.gridSales.ReadOnly = true;
            this.gridSales.AllowUserToAddRows = false;
            this.gridSales.AllowUserToDeleteRows = false;
            // 
            // Form
            this.ClientSize = new System.Drawing.Size(650, 450);
            this.Controls.Add(this.cmbParty);
            this.Controls.Add(this.cmbProduct);
            this.Controls.Add(this.dtpSaleDate);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.btnAddSale);
            this.Controls.Add(this.gridSales);
            this.Controls.Add(this.lblParty);
            this.Controls.Add(this.lblProduct);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblQuantity);
            this.Text = "Sale Entry Form";
            ((System.ComponentModel.ISupportInitialize)(this.gridSales)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
