using System;
using System.Windows.Forms;
using HotelManagement_BusinessLayer;

namespace WindowsFormsApp1
{
    public partial class frmInvoice : Form
    {
        private int _ReservationID;
        private clsInvoice _Invoice;

        public frmInvoice(int reservationID)
        {
            InitializeComponent();
            _ReservationID = reservationID;
        }

        private void frmInvoice_Load(object sender, EventArgs e)
        {
            // لو فيه فاتورة قديمة نعرضها، وإلا نجهز واحدة جديدة
            _Invoice = clsInvoice.FindByReservation(_ReservationID);
            bool alreadyIssued = (_Invoice != null);

            if (!alreadyIssued)
                _Invoice = clsInvoice.PrepareFromReservation(_ReservationID);

            if (_Invoice == null)
            {
                MessageBox.Show("Reservation not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            FillData();
            btnIssue.Enabled = !alreadyIssued;
        }

        private void FillData()
        {
            lblInvoiceNo.Text = _Invoice.InvoiceID > 0 ? _Invoice.InvoiceID.ToString() : "Not issued";
            lblClient.Text = _Invoice.ClientName;
            lblRoom.Text = _Invoice.RoomNumber + " (" + _Invoice.RoomType + ")";
            lblCheckIn.Text = _Invoice.CheckIn.ToString("yyyy-MM-dd");
            lblCheckOut.Text = _Invoice.CheckOut.ToString("yyyy-MM-dd");
            lblNights.Text = _Invoice.Nights.ToString();
            lblTotal.Text = _Invoice.TotalAmount.ToString("N2");
        }
        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (_Invoice.Save())
            {
                MessageBox.Show("Invoice issued successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                FillData();
                btnIssue.Enabled = false;
            }
            else
            {
                MessageBox.Show(_Invoice.ErrorMessage, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}