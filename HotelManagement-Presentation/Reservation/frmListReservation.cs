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
    public partial class frmListReservation : Form
    {
        public frmListReservation()
        {
            InitializeComponent();
        }
        private void _LoadReservations()
        {
            dgvReservations.DataSource = clsReservation.GetAllReservations();

            dgvReservations.Columns["ReservationID"].HeaderText = "ID";
            dgvReservations.Columns["ClientName"].HeaderText = "Client";
            dgvReservations.Columns["RoomNumber"].HeaderText = "Room";
            dgvReservations.Columns["RoomType"].HeaderText = "Type";
            dgvReservations.Columns["CheckInDateTime"].HeaderText = "Check-in";
            dgvReservations.Columns["CheckOutDateTime"].HeaderText = "Check-out";

            dgvReservations.Columns["CheckInDateTime"].DefaultCellStyle.Format = "yyyy-MM-dd";
            dgvReservations.Columns["CheckOutDateTime"].DefaultCellStyle.Format = "yyyy-MM-dd";
        }
        private void frmListReservation_Load(object sender, EventArgs e)
        {
            _LoadReservations();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddNewReservation frm = new frmAddNewReservation();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                _LoadReservations();
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (dgvReservations.CurrentRow == null)
            {
                MessageBox.Show("Please select a reservation first.");
                return;
            }

            int reservationID = (int)dgvReservations.CurrentRow.Cells["ReservationID"].Value;

            if (MessageBox.Show("Delete reservation " + reservationID + "?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (clsReservation.DeleteReservation(reservationID))
            {
                MessageBox.Show("Reservation deleted.");
                _LoadReservations();
            }
            else
            {
                MessageBox.Show("Delete failed.");

            }
        }

        private void btnInvoice_Click(object sender, EventArgs e)
        {
            if (dgvReservations.CurrentRow == null)
            {
                MessageBox.Show("Select a reservation first.", "Invoice",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int reservationID = Convert.ToInt32(dgvReservations.CurrentRow.Cells["ReservationID"].Value);

            frmInvoice frm = new frmInvoice(reservationID);
            frm.ShowDialog();
        }
    }
}
