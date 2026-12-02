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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlQuickAddClient_MouseClick(object sender, MouseEventArgs e)
        {
            using (frmAddNewClient frm = new frmAddNewClient())
            {
                frm.ShowDialog();
            }
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            frmClientsList frm = new frmClientsList();
            frm.ShowDialog();
        }

        private void pnlQuickRooms_MouseClick(object sender, MouseEventArgs e)
        {
            frmRoomsList frm = new frmRoomsList();
            frm.ShowDialog();
        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            frmRoomsList frm = new frmRoomsList();
            frm.ShowDialog();
        }

        private void pnlQuickReservations_MouseDoubleClick(object sender, MouseEventArgs e)
        {

            frmListReservation frm = new frmListReservation();
            frm.ShowDialog();

        }

        private void lblQuickReservationsNote_MouseDoubleClick(object sender, MouseEventArgs e)
        {


            frmListReservation frm = new frmListReservation();
            frm.ShowDialog();

        }

        private void lblQuickReservations_Click(object sender, EventArgs e)
        {

        }

        private void lblQuickReservations_MouseDoubleClick(object sender, MouseEventArgs e)
        {


            frmListReservation frm = new frmListReservation();
            frm.ShowDialog();

        }

        private void pnlQuickReservations_Click(object sender, EventArgs e)
        {

            frmListReservation frm = new frmListReservation();
            frm.ShowDialog();

        }

        private void pnlQuickReservations_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnReservations_Click(object sender, EventArgs e)
        {

            frmListReservation frm = new frmListReservation();
            frm.ShowDialog();

        }
    }
}
