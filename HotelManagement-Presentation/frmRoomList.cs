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
    public partial class frmRoomsList : Form
    {
        public frmRoomsList()
        {
            InitializeComponent();
        }

        private void frmRoomsList_Load(object sender, EventArgs e)
        {
            dgvRooms.DataSource = clsRoom.GetAllRooms();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddNewRoom frm = new frmAddNewRoom();
            if (frm.ShowDialog() == DialogResult.OK)
                dgvRooms.DataSource = clsRoom.GetAllRooms();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRooms.CurrentRow == null)
            {
                MessageBox.Show("Please select a room first.");
                return;
            }

            int roomID = (int)dgvRooms.CurrentRow.Cells["RoomID"].Value;

            if (MessageBox.Show("Are you sure you want to delete room " + roomID + "?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            try
            {
                if (clsRoom.DeleteRoom(roomID))
                {
                    MessageBox.Show("Room deleted successfully.");
                    dgvRooms.DataSource = clsRoom.GetAllRooms();
                }
                else
                {
                    MessageBox.Show("Room was not deleted.");
                }
            }
            catch (ApplicationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvRooms.CurrentRow == null)
            {
                MessageBox.Show("Please select a room first.");
                return;
            }

            int roomID = (int)dgvRooms.CurrentRow.Cells["RoomID"].Value;

            frmAddNewRoom frm = new frmAddNewRoom(roomID);
            if (frm.ShowDialog() == DialogResult.OK)
                dgvRooms.DataSource = clsRoom.GetAllRooms();
        }
    }
}
