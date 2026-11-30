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
    public partial class frmAddNewRoom : Form
    {
        public frmAddNewRoom()
        {
            InitializeComponent();
        }

        private void frmAddNewRoom_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtRoomNumber.Text.Trim(), out int roomNumber))
            {
                MessageBox.Show("Room number must be a whole number.", "Invalid data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPricePerNight.Text.Trim(), out decimal price))
            {
                MessageBox.Show("Price must be a valid number.", "Invalid data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRoomType.Text))
            {
                MessageBox.Show("Please enter room type.");
                txtRoomType.Focus();
                return;
            }
            if (price <= 0)
            {
                MessageBox.Show("Price must be greater than zero.");
                txtPricePerNight.Focus();
                return;
            }
            if (roomNumber <= 0)
            {
                MessageBox.Show("Room number must be greater than zero.");
                txtRoomNumber.Focus();
                return;
            }
            clsRoom room = new clsRoom
            {
                RoomNumber = roomNumber,
                RoomType = txtRoomType.Text.Trim(),
                PricePerNight = price,
                IsAvailable = chkIsAvailable.Checked
            };

            try
            {
                room.Save();
                MessageBox.Show("Room saved. ID: " + room.RoomID, "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the room.\n" + ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
