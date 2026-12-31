namespace storesoftware
{
    partial class SaleStockHistoryReportForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.CheckedListBox chkProducts;
        private System.Windows.Forms.Label lblProductFilter;
        private System.Windows.Forms.Label lblDateFilter;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Button btnDeselectAll;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvReport = new System.Windows.Forms.DataGridView();
            lblTitle = new System.Windows.Forms.Label();
            chkProducts = new System.Windows.Forms.CheckedListBox();
            lblProductFilter = new System.Windows.Forms.Label();
            lblDateFilter = new System.Windows.Forms.Label();
            dtpFrom = new System.Windows.Forms.DateTimePicker();
            dtpTo = new System.Windows.Forms.DateTimePicker();
            btnApplyFilter = new System.Windows.Forms.Button();
            btnSelectAll = new System.Windows.Forms.Button();
            btnDeselectAll = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.Location = new System.Drawing.Point(240, 50);
            dgvReport.MultiSelect = false;
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;
            dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new System.Drawing.Size(670, 400);
            dgvReport.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(15, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(234, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SALE STOCK HISTORY REPORT";
            // 
            // chkProducts
            // 
            chkProducts.CheckOnClick = true;
            chkProducts.FormattingEnabled = true;
            chkProducts.Location = new System.Drawing.Point(15, 75);
            chkProducts.Name = "chkProducts";
            chkProducts.Size = new System.Drawing.Size(200, 184);
            chkProducts.TabIndex = 3;
            // 
            // lblProductFilter
            // 
            lblProductFilter.AutoSize = true;
            lblProductFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblProductFilter.Location = new System.Drawing.Point(15, 50);
            lblProductFilter.Name = "lblProductFilter";
            lblProductFilter.Size = new System.Drawing.Size(91, 15);
            lblProductFilter.TabIndex = 2;
            lblProductFilter.Text = "Filter Products:";
            // 
            // lblDateFilter
            // 
            lblDateFilter.AutoSize = true;
            lblDateFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblDateFilter.Location = new System.Drawing.Point(15, 285);
            lblDateFilter.Name = "lblDateFilter";
            lblDateFilter.Size = new System.Drawing.Size(131, 15);
            lblDateFilter.TabIndex = 4;
            lblDateFilter.Text = "Filter by Packing Date:";
            // 
            // dtpFrom
            // 
            dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpFrom.Location = new System.Drawing.Point(15, 310);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new System.Drawing.Size(200, 23);
            dtpFrom.TabIndex = 5;
            // 
            // dtpTo
            // 
            dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpTo.Location = new System.Drawing.Point(15, 339);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new System.Drawing.Size(200, 23);
            dtpTo.TabIndex = 6;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.Location = new System.Drawing.Point(12, 420);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new System.Drawing.Size(200, 30);
            btnApplyFilter.TabIndex = 7;
            btnApplyFilter.Text = "Apply Filter";
            // 
            // btnSelectAll
            // 
            btnSelectAll.Location = new System.Drawing.Point(15, 386);
            btnSelectAll.Name = "btnSelectAll";
            btnSelectAll.Size = new System.Drawing.Size(95, 28);
            btnSelectAll.TabIndex = 8;
            btnSelectAll.Text = "Select All";
            // 
            // btnDeselectAll
            // 
            btnDeselectAll.Location = new System.Drawing.Point(120, 386);
            btnDeselectAll.Name = "btnDeselectAll";
            btnDeselectAll.Size = new System.Drawing.Size(95, 28);
            btnDeselectAll.TabIndex = 9;
            btnDeselectAll.Text = "Deselect All";
            // 
            // SaleStockHistoryReportForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(930, 470);
            Controls.Add(lblTitle);
            Controls.Add(dgvReport);
            Controls.Add(lblProductFilter);
            Controls.Add(chkProducts);
            Controls.Add(lblDateFilter);
            Controls.Add(dtpFrom);
            Controls.Add(dtpTo);
            Controls.Add(btnApplyFilter);
            Controls.Add(btnSelectAll);
            Controls.Add(btnDeselectAll);
            Name = "SaleStockHistoryReportForm";
            Text = "Sale Stock History Report";
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
