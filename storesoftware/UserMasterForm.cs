using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace storesoftware
{
    public partial class UserMasterForm : Form
    {
        string db = "store.db";
        int editUserId = 0;
        bool isLoadingUser = false; // 🔑 MAIN FIX FLAG

        Dictionary<string, string> menuMap = new Dictionary<string, string>()
{
    { "Product Master", "productMasterToolStripMenuItem" },
    { "Party Master", "partyMasterToolStripMenuItem" },
    { "User Master", "userCreateToolStripMenuItem" }, // ✅ missing added

    { "Stock In", "stockInToolStripMenuItem" },
    { "Sale", "saleToolStripMenuItem" },

    { "Stock Report", "stockReportToolStripMenuItem" },
    { "Party Wise Report", "partyWiseReportToolStripMenuItem" },
    { "Stock Packing Wise", "stockPackingWiseToolStripMenuItem" } // ✅ missing added
};


        public UserMasterForm()
        {
            InitializeComponent();
            EnsureDefaultRoles();
            LoadRoles();
            LoadPermissions();
            LoadUsersGrid();
        }

        // ================= ROLES =================
        private void EnsureDefaultRoles()
        {
            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();

            foreach (var r in new[] { "Admin", "User" })
            {
                var cmd = con.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO Roles(RoleName)
                    SELECT @r
                    WHERE NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName=@r)";
                cmd.Parameters.AddWithValue("@r", r);
                cmd.ExecuteNonQuery();
            }
        }

        private void LoadRoles()
        {
            cmbRole.Items.Clear();

            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT RoleId,RoleName FROM Roles";

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
                cmbRole.Items.Add(new ComboItem(rd.GetInt32(0), rd.GetString(1)));

            cmbRole.DisplayMember = "Text";
        }

        // ================= PERMISSIONS =================
        private void LoadPermissions()
        {
            clbPermissions.Items.Clear();
            foreach (var m in menuMap.Keys)
                clbPermissions.Items.Add(m);
        }

        private void LoadRolePermissions(int roleId)
        {
            for (int i = 0; i < clbPermissions.Items.Count; i++)
                clbPermissions.SetItemChecked(i, false);

            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText =
                "SELECT MenuName FROM MenuPermissions WHERE RoleId=@r AND IsAllowed=1";
            cmd.Parameters.AddWithValue("@r", roleId);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                foreach (var kv in menuMap)
                {
                    if (kv.Value == rd.GetString(0))
                        clbPermissions.SetItemChecked(
                            clbPermissions.Items.IndexOf(kv.Key), true);
                }
            }
        }

        // ================= USER GRID =================
        private void LoadUsersGrid()
        {
            dgvUsers.Rows.Clear();
            dgvUsers.Columns.Clear();

            dgvUsers.Columns.Add("UserId", "UserId");
            dgvUsers.Columns.Add("UserName", "Username");
            dgvUsers.Columns.Add("Password", "Password");

            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT UserId,UserName,Password FROM Users";

            int count = 0;
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                dgvUsers.Rows.Add(
                    rd.GetInt32(0),
                    rd.GetString(1),
                    rd.GetString(2));
                count++;
            }

            lblUserCount.Text = $"Total Users : {count}";
        }

        // ================= SAVE / UPDATE =================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Select Role");
                return;
            }

            var role = (ComboItem)cmbRole.SelectedItem;

            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();

            if (editUserId == 0)
            {
                if (txtUser.Text == "" || txtPass.Text == "")
                {
                    MessageBox.Show("Username & Password required");
                    return;
                }

                var cmd = con.CreateCommand();
                cmd.CommandText =
                    "INSERT INTO Users(UserName,Password,RoleId) VALUES(@u,@p,@r)";
                cmd.Parameters.AddWithValue("@u", txtUser.Text.Trim());
                cmd.Parameters.AddWithValue("@p", txtPass.Text.Trim());
                cmd.Parameters.AddWithValue("@r", role.Value);
                cmd.ExecuteNonQuery();
            }
            else
            {
                var cmd = con.CreateCommand();
                cmd.CommandText =
                    "UPDATE Users SET Password=@p WHERE UserId=@id";
                cmd.Parameters.AddWithValue("@p", txtPass.Text.Trim());
                cmd.Parameters.AddWithValue("@id", editUserId);
                cmd.ExecuteNonQuery();
            }

            // ===== SAVE ROLE PERMISSIONS =====
            var del = con.CreateCommand();
            del.CommandText = "DELETE FROM MenuPermissions WHERE RoleId=@r";
            del.Parameters.AddWithValue("@r", role.Value);
            del.ExecuteNonQuery();

            foreach (var item in clbPermissions.CheckedItems)
            {
                var ins = con.CreateCommand();
                ins.CommandText =
                    "INSERT INTO MenuPermissions(RoleId,MenuName,IsAllowed) VALUES(@r,@m,1)";
                ins.Parameters.AddWithValue("@r", role.Value);
                ins.Parameters.AddWithValue("@m", menuMap[item.ToString()]);
                ins.ExecuteNonQuery();
            }

            MessageBox.Show("Saved Successfully");

            ClearForm();
            LoadUsersGrid();
        }

        // ================= GRID CLICK =================
        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            isLoadingUser = true;

            editUserId = Convert.ToInt32(dgvUsers.Rows[e.RowIndex].Cells[0].Value);
            txtUser.Text = dgvUsers.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtPass.Text = dgvUsers.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtUser.Enabled = false;

            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT RoleId FROM Users WHERE UserId=@id";
            cmd.Parameters.AddWithValue("@id", editUserId);

            int roleId = Convert.ToInt32(cmd.ExecuteScalar());

            foreach (ComboItem r in cmbRole.Items)
            {
                if (r.Value == roleId)
                {
                    cmbRole.SelectedItem = r;
                    break;
                }
            }

            LoadRolePermissions(roleId); // ✅ KEEP TICKS
            isLoadingUser = false;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingUser) return; // 🔥 MAIN FIX

            if (cmbRole.SelectedItem != null)
                LoadRolePermissions(((ComboItem)cmbRole.SelectedItem).Value);
        }

        private void ClearForm()
        {
            txtUser.Clear();
            txtPass.Clear();
            txtUser.Enabled = true;
            cmbRole.SelectedIndex = -1;
            editUserId = 0;

            for (int i = 0; i < clbPermissions.Items.Count; i++)
                clbPermissions.SetItemChecked(i, false);
        }
    }

    public class ComboItem
    {
        public int Value { get; }
        public string Text { get; }
        public ComboItem(int v, string t) { Value = v; Text = t; }
        public override string ToString() => Text;
    }
}
