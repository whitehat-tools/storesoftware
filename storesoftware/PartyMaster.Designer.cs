using System.Windows.Forms;

namespace storesoftware
{
    partial class PartyMaster
    {
        private TextBox txtPartyName, txtContact, txtAddress;
        private Button btnAdd;
        private DataGridView gridParty;

        private void InitializeComponent()
        {
            txtPartyName = new TextBox { Left = 10, Top = 10, Width = 150, PlaceholderText = "Party Name" };
            txtContact = new TextBox { Left = 170, Top = 10, Width = 100, PlaceholderText = "Contact" };
            txtAddress = new TextBox { Left = 280, Top = 10, Width = 150, PlaceholderText = "Address" };
            btnAdd = new Button { Left = 440, Top = 10, Text = "Add" };
            btnAdd.Click += btnAdd_Click;
            gridParty = new DataGridView { Left = 10, Top = 50, Width = 560, Height = 300 };

            Controls.AddRange(new Control[] { txtPartyName, txtContact, txtAddress, btnAdd, gridParty });
            Text = "Party Master";
            Width = 600;
            Height = 400;
        }
    }
}
