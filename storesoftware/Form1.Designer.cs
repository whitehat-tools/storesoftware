using System.Windows.Forms;

namespace storesoftware
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip1;

        private ToolStripMenuItem masterToolStripMenuItem;
        private ToolStripMenuItem productMasterToolStripMenuItem;
        private ToolStripMenuItem partyMasterToolStripMenuItem;

        private ToolStripMenuItem transactionToolStripMenuItem;
        private ToolStripMenuItem stockInToolStripMenuItem;
        private ToolStripMenuItem saleToolStripMenuItem;

        private ToolStripMenuItem reportsToolStripMenuItem;
        private ToolStripMenuItem stockReportToolStripMenuItem;
        private ToolStripMenuItem partyWiseReportToolStripMenuItem;
        private ToolStripMenuItem stockPackingWiseToolStripMenuItem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            masterToolStripMenuItem = new ToolStripMenuItem();
            productMasterToolStripMenuItem = new ToolStripMenuItem();
            partyMasterToolStripMenuItem = new ToolStripMenuItem();
            transactionToolStripMenuItem = new ToolStripMenuItem();
            stockInToolStripMenuItem = new ToolStripMenuItem();
            saleToolStripMenuItem = new ToolStripMenuItem();
            reportsToolStripMenuItem = new ToolStripMenuItem();
            stockReportToolStripMenuItem = new ToolStripMenuItem();
            partyWiseReportToolStripMenuItem = new ToolStripMenuItem();
            stockPackingWiseToolStripMenuItem = new ToolStripMenuItem();
            userCreateToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { masterToolStripMenuItem, transactionToolStripMenuItem, reportsToolStripMenuItem });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(900, 24);
            menuStrip1.TabIndex = 0;
            // 
            // masterToolStripMenuItem
            // 
            masterToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { productMasterToolStripMenuItem, partyMasterToolStripMenuItem, userCreateToolStripMenuItem });
            masterToolStripMenuItem.Name = "masterToolStripMenuItem";
            masterToolStripMenuItem.Size = new System.Drawing.Size(55, 20);
            masterToolStripMenuItem.Text = "Master";
            // 
            // productMasterToolStripMenuItem
            // 
            productMasterToolStripMenuItem.Name = "productMasterToolStripMenuItem";
            productMasterToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            productMasterToolStripMenuItem.Text = "Product Master";
            productMasterToolStripMenuItem.Click += productMasterToolStripMenuItem_Click;
            // 
            // partyMasterToolStripMenuItem
            // 
            partyMasterToolStripMenuItem.Name = "partyMasterToolStripMenuItem";
            partyMasterToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            partyMasterToolStripMenuItem.Text = "Party Master";
            partyMasterToolStripMenuItem.Click += partyMasterToolStripMenuItem_Click;
            // 
            // transactionToolStripMenuItem
            // 
            transactionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { stockInToolStripMenuItem, saleToolStripMenuItem });
            transactionToolStripMenuItem.Name = "transactionToolStripMenuItem";
            transactionToolStripMenuItem.Size = new System.Drawing.Size(79, 20);
            transactionToolStripMenuItem.Text = "Transaction";
            // 
            // stockInToolStripMenuItem
            // 
            stockInToolStripMenuItem.Name = "stockInToolStripMenuItem";
            stockInToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            stockInToolStripMenuItem.Text = "Stock In";
            stockInToolStripMenuItem.Click += stockInToolStripMenuItem_Click;
            // 
            // saleToolStripMenuItem
            // 
            saleToolStripMenuItem.Name = "saleToolStripMenuItem";
            saleToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            saleToolStripMenuItem.Text = "Sale";
            saleToolStripMenuItem.Click += saleToolStripMenuItem_Click;
            // 
            // reportsToolStripMenuItem
            // 
            reportsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { stockReportToolStripMenuItem, partyWiseReportToolStripMenuItem, stockPackingWiseToolStripMenuItem });
            reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            reportsToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            reportsToolStripMenuItem.Text = "Reports";
            // 
            // stockReportToolStripMenuItem
            // 
            stockReportToolStripMenuItem.Name = "stockReportToolStripMenuItem";
            stockReportToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            stockReportToolStripMenuItem.Text = "Stock Report";
            stockReportToolStripMenuItem.Click += stockReportToolStripMenuItem_Click;
            // 
            // partyWiseReportToolStripMenuItem
            // 
            partyWiseReportToolStripMenuItem.Name = "partyWiseReportToolStripMenuItem";
            partyWiseReportToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            partyWiseReportToolStripMenuItem.Text = "Party Wise Report";
            partyWiseReportToolStripMenuItem.Click += partyWiseReportToolStripMenuItem_Click;
            // 
            // stockPackingWiseToolStripMenuItem
            // 
            stockPackingWiseToolStripMenuItem.Name = "stockPackingWiseToolStripMenuItem";
            stockPackingWiseToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            stockPackingWiseToolStripMenuItem.Text = "Stock Packing Wise";
            stockPackingWiseToolStripMenuItem.Click += stockPackingWiseToolStripMenuItem_Click;
            // 
            // userCreateToolStripMenuItem
            // 
            userCreateToolStripMenuItem.Name = "userCreateToolStripMenuItem";
            userCreateToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            userCreateToolStripMenuItem.Text = "User Create";
            userCreateToolStripMenuItem.Click += userCreateToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 600);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Store Software";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private ToolStripMenuItem userCreateToolStripMenuItem;
    }
}
