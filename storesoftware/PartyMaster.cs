using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;

namespace storesoftware
{
    public partial class PartyMaster : Form
    {
        string db = "store.db";

        public PartyMaster()
        {
            InitializeComponent();
            InitDb();
            LoadParties();
        }

        void InitDb()
        {
            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Party(
                PartyId INTEGER PRIMARY KEY AUTOINCREMENT,
                PartyName TEXT NOT NULL,
                Contact TEXT,
                Address TEXT
            );";
            cmd.ExecuteNonQuery();
        }

        void LoadParties()
        {
            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT PartyId, PartyName, Contact, Address FROM Party";
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            gridParty.DataSource = dt;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPartyName.Text)) return;

            using var con = new SqliteConnection($"Data Source={db}");
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = @"INSERT INTO Party(PartyName, Contact, Address)
                                VALUES(@name,@contact,@address)";
            cmd.Parameters.AddWithValue("@name", txtPartyName.Text.Trim());
            cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim());
            cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
            cmd.ExecuteNonQuery();

            txtPartyName.Clear();
            txtContact.Clear();
            txtAddress.Clear();
            LoadParties();
        }
    }
}
