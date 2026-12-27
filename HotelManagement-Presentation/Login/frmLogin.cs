using HotelManagement_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelManagement_BusinessLayer;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            lblUserIcon.Text = ((char)0xE77B).ToString();
            lblPassIcon.Text = ((char)0xE72E).ToString();
            lblEye.Text = ((char)0xE7B3).ToString();

            lblEye.Click += lblEye_Click;
            lblEye.Cursor = Cursors.Hand;
            txtUser.Text = clsAppSettings.GetLastUsername();

        }

        private void lblEye_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter the username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;

            try
            {
                clsUser user = clsUser.Find(username);

                if (user == null || !user.CheckPassword(password))
                {
                    MessageBox.Show("Incorrect username or password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                if (!user.IsActive)
                {
                    MessageBox.Show("This account is disabled.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                clsAppSettings.SaveLastUsername(username);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}
