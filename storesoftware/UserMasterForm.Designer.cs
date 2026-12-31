using System.Windows.Forms;

namespace storesoftware
{
    partial class UserMasterForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblPerm;
        private System.Windows.Forms.Label lblUserCount;

        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.CheckedListBox clbPermissions;

        private System.Windows.Forms.Button btnSave;   // 👈 SAME NAME (UNCHANGED)

        private System.Windows.Forms.DataGridView dgvUsers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            lblRole = new Label();
            lblPerm = new Label();
            lblUserCount = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            cmbRole = new ComboBox();
            clbPermissions = new CheckedListBox();
            btnSave = new Button();
            dgvUsers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(100, 23);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "USER MASTER";
            // 
            // lblUser
            // 
            lblUser.Location = new System.Drawing.Point(20, 50);
            lblUser.Name = "lblUser";
            lblUser.Size = new System.Drawing.Size(100, 23);
            lblUser.TabIndex = 1;
            lblUser.Text = "Username";
            // 
            // lblPass
            // 
            lblPass.Location = new System.Drawing.Point(20, 100);
            lblPass.Name = "lblPass";
            lblPass.Size = new System.Drawing.Size(100, 23);
            lblPass.TabIndex = 3;
            lblPass.Text = "Password";
            // 
            // lblRole
            // 
            lblRole.Location = new System.Drawing.Point(20, 150);
            lblRole.Name = "lblRole";
            lblRole.Size = new System.Drawing.Size(100, 23);
            lblRole.TabIndex = 5;
            lblRole.Text = "Role";
            // 
            // lblPerm
            // 
            lblPerm.Location = new System.Drawing.Point(20, 200);
            lblPerm.Name = "lblPerm";
            lblPerm.Size = new System.Drawing.Size(100, 23);
            lblPerm.TabIndex = 7;
            lblPerm.Text = "Menu Permissions";
            // 
            // lblUserCount
            // 
            lblUserCount.Location = new System.Drawing.Point(310, 360);
            lblUserCount.Name = "lblUserCount";
            lblUserCount.Size = new System.Drawing.Size(300, 23);
            lblUserCount.TabIndex = 11;
            // 
            // txtUser
            // 
            txtUser.Location = new System.Drawing.Point(20, 70);
            txtUser.Name = "txtUser";
            txtUser.Size = new System.Drawing.Size(260, 23);
            txtUser.TabIndex = 2;
            // 
            // txtPass
            // 
            txtPass.Location = new System.Drawing.Point(20, 120);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.Size = new System.Drawing.Size(260, 23);
            txtPass.TabIndex = 4;
            // 
            // cmbRole
            // 
            cmbRole.Location = new System.Drawing.Point(20, 170);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new System.Drawing.Size(260, 23);
            cmbRole.TabIndex = 6;
            // 
            // clbPermissions
            // 
            clbPermissions.Location = new System.Drawing.Point(20, 220);
            clbPermissions.Name = "clbPermissions";
            clbPermissions.Size = new System.Drawing.Size(260, 112);
            clbPermissions.TabIndex = 8;
            // 
            // btnSave
            // 
            btnSave.Location = new System.Drawing.Point(20, 350);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(260, 35);
            btnSave.TabIndex = 9;
            btnSave.Text = "SAVE / UPDATE";
            btnSave.Click += btnSave_Click;
            // 
            // dgvUsers
            // 
            dgvUsers.Location = new System.Drawing.Point(310, 50);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new System.Drawing.Size(420, 300);
            dgvUsers.TabIndex = 10;
            dgvUsers.CellClick += dgvUsers_CellClick;
            // 
            // UserMasterForm
            // 
            ClientSize = new System.Drawing.Size(760, 420);
            Controls.Add(clbPermissions);
            Controls.Add(cmbRole);
            Controls.Add(txtPass);
            Controls.Add(txtUser);
            Controls.Add(lblTitle);
            Controls.Add(lblUser);
            Controls.Add(lblPass);
            Controls.Add(lblRole);
            Controls.Add(lblPerm);
            Controls.Add(btnSave);
            Controls.Add(dgvUsers);
            Controls.Add(lblUserCount);
            Name = "UserMasterForm";
            Text = "User Master";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
