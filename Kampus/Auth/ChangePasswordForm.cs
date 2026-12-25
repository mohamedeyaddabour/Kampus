using System;
using System.Windows.Forms;

namespace Kampus
{
    // Change the password of the signed-in account: current password, new password and confirmation.
    // SettingsPage opens this form with ShowDialog(). AuthService does the checking and the hashing.
    public partial class ChangePasswordForm : Form
    {
        public ChangePasswordForm()
        {
            InitializeComponent();
        }

        // "Change password" button (the Cancel button needs no code: its DialogResult is Cancel)
        private void btnChange_Click(object sender, EventArgs e)
        {
            AuthResult result = AuthService.ChangePassword(txtCurrent.Text, txtNew.Text, txtConfirm.Text);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Change password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCurrent.Focus();
                return;
            }

            MessageBox.Show("Your password was changed.", "Change password",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
        }
    }
}
