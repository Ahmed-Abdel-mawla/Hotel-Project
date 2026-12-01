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
    public partial class frmAddNewReservation : Form
    {
        public frmAddNewReservation()
        {
            InitializeComponent();
        }

        private void lblRoom_Click(object sender, EventArgs e)
        {

        }
        private void _LoadClients()
        {
            cbClient.DataSource = clsClient.GetAllClients();
            cbClient.DisplayMember = "ClientName";
            cbClient.ValueMember = "ClientID";
            cbClient.SelectedIndex = -1;
        }

        private void _LoadRooms()
        {
            DataTable dtRooms = clsRoom.GetAllRooms();
            dtRooms.Columns.Add("RoomDisplay", typeof(string), "RoomNumber + ' - ' + RoomType");

            cbRoom.DataSource = dtRooms;
            cbRoom.DisplayMember = "RoomDisplay";
            cbRoom.ValueMember = "RoomID";
            cbRoom.SelectedIndex = -1;
        }
        private void frmAddNewReservation_Load(object sender, EventArgs e)
        {
            _LoadClients();
            _LoadRooms();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            clsReservation reservation = new clsReservation();

            reservation.ClientID = (cbClient.SelectedIndex == -1) ? -1 : (int)cbClient.SelectedValue;
            reservation.RoomID = (cbRoom.SelectedIndex == -1) ? -1 : (int)cbRoom.SelectedValue;
            reservation.CheckInDateTime = dtpCheckIn.Value.Date;
            reservation.CheckOutDateTime = dtpCheckOut.Value.Date;

            if (!reservation.Save())
            {
                MessageBox.Show(reservation.ErrorMessage, "Cannot save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Reservation saved. ID = " + reservation.ReservationID, "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
        }
    }
}
