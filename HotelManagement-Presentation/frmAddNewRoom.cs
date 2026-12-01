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
        private clsRoom _Room;

        // Add mode
        public frmAddNewRoom()
        {
            InitializeComponent();
            _Room = new clsRoom();
        }

        // Edit mode
        public frmAddNewRoom(int roomID)
        {
            InitializeComponent();
            _Room = clsRoom.Find(roomID);
        }

        private void frmAddNewRoom_Load(object sender, EventArgs e)
        {
            if (_Room == null)
            {
                MessageBox.Show("Room not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            if (_Room.RoomID != -1)
            {
                this.Text = "Edit Room";
                lblTitle.Text = "Edit Room";
                txtRoomNumber.Text = _Room.RoomNumber.ToString();
                txtRoomType.Text = _Room.RoomType;
                txtPricePerNight.Text = _Room.PricePerNight.ToString();
                chkIsAvailable.Checked = _Room.IsAvailable;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtRoomNumber.Text.Trim(), out int roomNumber))
            {
                MessageBox.Show("Room number must be a whole number.", "Invalid data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRoomNumber.Focus();
                return;
            }

            if (!decimal.TryParse(txtPricePerNight.Text.Trim(), out decimal price))
            {
                MessageBox.Show("Price must be a valid number.", "Invalid data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPricePerNight.Focus();
                return;
            }

            _Room.RoomNumber = roomNumber;
            _Room.RoomType = txtRoomType.Text.Trim();
            _Room.PricePerNight = price;
            _Room.IsAvailable = chkIsAvailable.Checked;

            try
            {
                _Room.Save();
                MessageBox.Show("Room saved. ID: " + _Room.RoomID, "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
