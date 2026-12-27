using HotelManagement_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class frmAddNewClient : Form
    {

        private clsClient _Client;
        public frmAddNewClient()
        {
            InitializeComponent();
            _Client = new clsClient();
        }
        public frmAddNewClient(int clientID)
        {
            InitializeComponent();
            _Client = clsClient.Find(clientID);
        }
        private void frmAddNewClient_Load(object sender, EventArgs e)
        {
            if (_Client == null)
            {
                MessageBox.Show("Client not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            if (_Client.ClientID != -1)
            {
                lblTitle.Text = "Edit Client";
                this.Text = "Edit Client";
                txtClientName.Text = _Client.ClientName;
                txtClientPhone.Text = _Client.ClientPhone;
                txtClientCountry.Text = _Client.ClientCountry;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtClientName.Text) ||
           string.IsNullOrWhiteSpace(txtClientPhone.Text) ||
           string.IsNullOrWhiteSpace(txtClientCountry.Text))
            {
                MessageBox.Show("Please fill in name, phone and country.",
                    "Missing data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _Client.ClientName = txtClientName.Text.Trim();
            _Client.ClientPhone = txtClientPhone.Text.Trim();
            _Client.ClientCountry = txtClientCountry.Text.Trim();

            try
            {
                _Client.Save();
                MessageBox.Show("Client saved. ID: " + _Client.ClientID,
                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the client.\n" + ex.Message,
                    "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    } 
}

