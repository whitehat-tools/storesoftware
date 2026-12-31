namespace storesoftware
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelFooter;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCredits;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblPass;

        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;

        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelMain = new System.Windows.Forms.Panel();
            panelHeader = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            panelFooter = new System.Windows.Forms.Panel();
            lblCredits = new System.Windows.Forms.Label();
            lblUser = new System.Windows.Forms.Label();
            lblPass = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            txtPassword = new System.Windows.Forms.TextBox();
            btnLogin = new System.Windows.Forms.Button();
            btnExit = new System.Windows.Forms.Button();
            panelMain.SuspendLayout();
            panelHeader.SuspendLayout();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = System.Drawing.Color.White;
            panelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelMain.Controls.Add(panelHeader);
            panelMain.Controls.Add(panelFooter);
            panelMain.Controls.Add(lblUser);
            panelMain.Controls.Add(lblPass);
            panelMain.Controls.Add(txtUsername);
            panelMain.Controls.Add(txtPassword);
            panelMain.Controls.Add(btnLogin);
            panelMain.Controls.Add(btnExit);
            panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMain.Location = new System.Drawing.Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new System.Drawing.Size(422, 345);
            panelMain.TabIndex = 0;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = System.Drawing.Color.FromArgb(80, 170, 200);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            panelHeader.Location = new System.Drawing.Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new System.Drawing.Size(420, 50);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(420, 70);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "STOCK SOFTWARE";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelFooter
            // 
            panelFooter.BackColor = System.Drawing.Color.FromArgb(80, 170, 200);
            panelFooter.Controls.Add(lblCredits);
            panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            panelFooter.Location = new System.Drawing.Point(0, 315);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new System.Drawing.Size(420, 28);
            panelFooter.TabIndex = 1;
            // 
            // lblCredits
            // 
            lblCredits.Dock = System.Windows.Forms.DockStyle.Fill;
            lblCredits.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblCredits.ForeColor = System.Drawing.Color.White;
            lblCredits.Location = new System.Drawing.Point(0, 0);
            lblCredits.Name = "lblCredits";
            lblCredits.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            lblCredits.Size = new System.Drawing.Size(420, 28);
            lblCredits.TabIndex = 0;
            lblCredits.Text = "© 2026 Stock Software | Developed by Mandeep Singh";
            lblCredits.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUser
            // 
            lblUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblUser.Location = new System.Drawing.Point(40, 95);
            lblUser.Name = "lblUser";
            lblUser.Size = new System.Drawing.Size(100, 23);
            lblUser.TabIndex = 2;
            lblUser.Text = "Username";
            // 
            // lblPass
            // 
            lblPass.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblPass.Location = new System.Drawing.Point(40, 155);
            lblPass.Name = "lblPass";
            lblPass.Size = new System.Drawing.Size(100, 23);
            lblPass.TabIndex = 3;
            lblPass.Text = "Password";
            // 
            // txtUsername
            // 
            txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtUsername.Location = new System.Drawing.Point(40, 120);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(340, 25);
            txtUsername.TabIndex = 4;
            // 
            // txtPassword
            // 
            txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtPassword.Location = new System.Drawing.Point(40, 180);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new System.Drawing.Size(340, 25);
            txtPassword.TabIndex = 5;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = System.Drawing.Color.FromArgb(80, 170, 200);
            btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogin.ForeColor = System.Drawing.Color.White;
            btnLogin.Location = new System.Drawing.Point(40, 235);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new System.Drawing.Size(150, 38);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = System.Drawing.Color.FromArgb(120, 120, 120);
            btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExit.ForeColor = System.Drawing.Color.White;
            btnExit.Location = new System.Drawing.Point(230, 235);
            btnExit.Name = "btnExit";
            btnExit.Size = new System.Drawing.Size(150, 38);
            btnExit.TabIndex = 7;
            btnExit.Text = "EXIT";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // LoginForm
            // 
            ClientSize = new System.Drawing.Size(422, 345);
            Controls.Add(panelMain);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Store Software - Login";
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelFooter.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
