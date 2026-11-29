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
    public partial class frmClientsList : Form
    {
        public frmClientsList()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmClientsList_Load(object sender, EventArgs e)
        {
            dgvClients.DataSource = clsClient.GetAllClients();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow == null)
            {
                MessageBox.Show("Please select a client first.");
                return;
            }
            int clientID = (int)dgvClients.CurrentRow.Cells["ClientID"].Value;

            if (MessageBox.Show("Are you sure you want to delete client " + clientID + "?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            try
            {
                if (clsClient.DeleteClient(clientID))
                {
                    MessageBox.Show("Client deleted successfully.");
                    dgvClients.DataSource = clsClient.GetAllClients();
                }
                else
                {
                    MessageBox.Show("Client was not deleted.");
                }
            }
            catch (ApplicationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow == null)
            {
                MessageBox.Show("Please select a client first.");
                return;
            }

            int clientID = (int)dgvClients.CurrentRow.Cells["ClientID"].Value;

            frmAddNewClient frm = new frmAddNewClient(clientID);
            if (frm.ShowDialog() == DialogResult.OK)
                dgvClients.DataSource = clsClient.GetAllClients();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddNewClient frm = new frmAddNewClient();
            if (frm.ShowDialog() == DialogResult.OK)
                dgvClients.DataSource = clsClient.GetAllClients();
        }
    }
}
