using System;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;

namespace storesoftware
{
    public partial class LoginForm : Form
    {
        string db = "store.db";

        public LoginForm()
        {
            InitializeComponent();
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            bool isValid = false;

            using (var con = new SqliteConnection($"Data Source={db}"))
            {
                con.Open();

                // 🔒 LOCK FIX
                using (var pragma = con.CreateCommand())
                {
                    pragma.CommandText = "PRAGMA busy_timeout = 5000;";
                    pragma.ExecuteNonQuery();
                }

                using (var cmd = con.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT u.UserId, u.UserName, r.RoleId, r.RoleName
                        FROM Users u
                        JOIN Roles r ON u.RoleId = r.RoleId
                        WHERE u.UserName = @u AND u.Password = @p";

                    cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPassword.Text.Trim());

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            UserSession.UserId = reader.GetInt32(0);
                            UserSession.UserName = reader.GetString(1);
                            UserSession.RoleId = reader.GetInt32(2);
                            UserSession.RoleName = reader.GetString(3);
                            isValid = true;
                        }
                    } // reader CLOSED here
                }
            } // connection CLOSED here

            if (isValid)
            {
                Hide();
                using (Form1 frm = new Form1())
                {
                    frm.ShowDialog();
                }
                Close();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ❌ X = FULL EXIT
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.CloseReason == CloseReason.UserClosing)
                Application.Exit();
        }
    }
}
