
using System;
using System.Windows.Forms;
using HotelManagement_BusinessLayer;


namespace WindowsFormsApp1.User
{
    public partial class frmCreateFirstUser : Form
    {

        public frmCreateFirstUser()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmCreateFirstUser_Load(object sender, EventArgs e)
        {

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill in the user name and password.", "First setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("The two passwords do not match.", "First setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirm.Clear();
                txtConfirm.Focus();
                return;
            }

            clsUser user = new clsUser();
            user.Username = username;

            if (!user.SetPassword(password))
            {
                MessageBox.Show(user.ErrorMessage, "First setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!user.Save())
                {
                    MessageBox.Show(user.ErrorMessage, "First setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "First setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.DialogResult = DialogResult.OK;

        }
    }
}
