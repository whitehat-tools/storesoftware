using System.Windows.Forms;
using System.Drawing;

namespace storesoftware
{
    partial class SaleReportForm
    {
        private ComboBox cmbParty;
        private DateTimePicker dtStart, dtEnd;
        private Button btnFilter;
        private DataGridView gridReport;
        private Label lblParty, lblDate;

        private void InitializeComponent()
        {
            cmbParty = new ComboBox();
            dtStart = new DateTimePicker();
            dtEnd = new DateTimePicker();
            btnFilter = new Button();
            gridReport = new DataGridView();
            lblParty = new Label();
            lblDate = new Label();

            ((System.ComponentModel.ISupportInitialize)(gridReport)).BeginInit();
            SuspendLayout();

            // lblParty
            lblParty.AutoSize = true;
            lblParty.Location = new Point(20, 20);
            lblParty.Text = "Select Party:";

            // cmbParty
            cmbParty.Location = new Point(100, 17);
            cmbParty.Size = new Size(200, 23);
            cmbParty.DropDownStyle = ComboBoxStyle.DropDownList;

            // lblDate
            lblDate.AutoSize = true;
            lblDate.Location = new Point(320, 20);
            lblDate.Text = "From / To:";

            // dtStart
            dtStart.Location = new Point(390, 17);
            dtStart.Size = new Size(120, 23);

            // dtEnd
            dtEnd.Location = new Point(520, 17);
            dtEnd.Size = new Size(120, 23);

            // btnFilter
            btnFilter.Location = new Point(650, 17);
            btnFilter.Size = new Size(100, 25);
            btnFilter.Text = "Show Report";
            btnFilter.Click += btnFilter_Click;

            // gridReport
            gridReport.Location = new Point(20, 60);
            gridReport.Size = new Size(730, 350);
            gridReport.ReadOnly = true;
            gridReport.AllowUserToAddRows = false;
            gridReport.AllowUserToDeleteRows = false;
            gridReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridReport.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            gridReport.RowTemplate.Height = 25;

            // SaleReportForm
            ClientSize = new Size(780, 430);
            Controls.Add(lblParty);
            Controls.Add(cmbParty);
            Controls.Add(lblDate);
            Controls.Add(dtStart);
            Controls.Add(dtEnd);
            Controls.Add(btnFilter);
            Controls.Add(gridReport);
            Name = "SaleReportForm";
            Text = "Party-wise Sale Report";

            ((System.ComponentModel.ISupportInitialize)(gridReport)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
