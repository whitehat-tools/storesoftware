using Microsoft.Data.Sqlite;
using System;
using System.Windows.Forms;

namespace storesoftware
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            IsMdiContainer = true;   // MDI Parent
        }

        // ================= MASTER =================

        private void productMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ProductMaster());
        }

        private void partyMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new PartyMaster());
        }

        // ================= TRANSACTION =================

        private void stockInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new StockForm());
        }

        private void saleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SaleForm());
        }

        // ================= REPORTS =================

        private void stockReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ReportForm());
        }

        private void partyWiseReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SaleReportForm());
        }

        private void stockPackingWiseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SaleStockHistoryReportForm());
        }

        // ================= COMMON MDI METHOD =================

        private void OpenChildForm(Form child)
        {
            foreach (Form f in MdiChildren)
            {
                if (f.GetType() == child.GetType())
                {
                    f.BringToFront();
                    return;
                }
            }

            child.MdiParent = this;
            child.WindowState = FormWindowState.Maximized; // better UX
            child.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ApplyMenuPermissions();
        }

        private void ApplyMenuPermissions()
        {
            // ✅ ADMIN = FULL ACCESS
            if (UserSession.RoleName == "Admin")
                return;

            string db = "store.db";

            using var con = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={db}");
            con.Open();

            foreach (ToolStripMenuItem mainMenu in menuStrip1.Items)
            {
                foreach (ToolStripItem sub in mainMenu.DropDownItems)
                {
                    if (sub is ToolStripMenuItem menu)
                    {
                        var cmd = con.CreateCommand();
                        cmd.CommandText = @"
                    SELECT IsAllowed 
                    FROM MenuPermissions 
                    WHERE RoleId=@r AND MenuName=@m";

                        cmd.Parameters.AddWithValue("@r", UserSession.RoleId);
                        cmd.Parameters.AddWithValue("@m", menu.Name);

                        var result = cmd.ExecuteScalar();

                        // ❗ permission nahi → hide
                        menu.Visible = result != null && result.ToString() == "1";
                    }
                }
            }
        }



        private void userCreateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new UserMasterForm());
        }


        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Application.Exit();
        }


    }
}
