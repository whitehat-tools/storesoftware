using System.Drawing;
using System.Windows.Forms;

namespace storesoftware
{
    partial class ReportForm
    {
        private DataGridView gridReport;
        private CheckedListBox chkProducts;
        private Button btnApplyFilter;
        private Label lblFilter;
        private Button btnSelectAll;
        private Button btnDeselectAll;

        private void InitializeComponent()
        {
            gridReport = new DataGridView();
            chkProducts = new CheckedListBox();
            btnApplyFilter = new Button();
            lblFilter = new Label();
            btnSelectAll = new Button();
            btnDeselectAll = new Button();
            ((System.ComponentModel.ISupportInitialize)gridReport).BeginInit();
            SuspendLayout();
            // 
            // gridReport
            // 
            gridReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridReport.EnableHeadersVisualStyles = false;
            gridReport.Location = new Point(220, 10);
            gridReport.MultiSelect = false;
            gridReport.Name = "gridReport";
            gridReport.ReadOnly = true;
            gridReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridReport.Size = new Size(550, 450);
            gridReport.TabIndex = 5;
            // 
            // chkProducts
            // 
            chkProducts.CheckOnClick = true;
            chkProducts.Font = new Font("Segoe UI", 9F);
            chkProducts.FormattingEnabled = true;
            chkProducts.Location = new Point(10, 35);
            chkProducts.Name = "chkProducts";
            chkProducts.Size = new Size(200, 184);
            chkProducts.TabIndex = 1;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.Location = new Point(10, 280);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(200, 30);
            btnApplyFilter.TabIndex = 4;
            btnApplyFilter.Text = "Apply Filter";
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFilter.Location = new Point(10, 10);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(91, 15);
            lblFilter.TabIndex = 0;
            lblFilter.Text = "Filter Products:";
            // 
            // btnSelectAll
            // 
            btnSelectAll.Location = new Point(10, 240);
            btnSelectAll.Name = "btnSelectAll";
            btnSelectAll.Size = new Size(95, 28);
            btnSelectAll.TabIndex = 2;
            btnSelectAll.Text = "Select All";
            // 
            // btnDeselectAll
            // 
            btnDeselectAll.Location = new Point(115, 240);
            btnDeselectAll.Name = "btnDeselectAll";
            btnDeselectAll.Size = new Size(95, 28);
            btnDeselectAll.TabIndex = 3;
            btnDeselectAll.Text = "Deselect All";
            // 
            // ReportForm
            // 
            ClientSize = new Size(800, 470);
            Controls.Add(lblFilter);
            Controls.Add(chkProducts);
            Controls.Add(btnSelectAll);
            Controls.Add(btnDeselectAll);
            Controls.Add(btnApplyFilter);
            Controls.Add(gridReport);
            Name = "ReportForm";
            Text = "Stock Report";
            ((System.ComponentModel.ISupportInitialize)gridReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
