using System;
using System.Windows.Forms;

namespace Kampus
{
    // Shown once, before the login form, while the database has no administrator.
    // The person who sets up the application chooses the name, email and password; nothing is built in.
    public partial class AdminSetupForm : Form
    {
        public AdminSetupForm()
        {
            InitializeComponent();
        }

        // "Create administrator" button (the Exit button needs no code: its DialogResult is Cancel)
        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("The passwords do not match.", "Check password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirm.Focus();
                return;
            }

            // AuthService checks the rules, hashes the password and saves the administrator
            AuthResult result = AuthService.CreateInitialAdmin(txtFullName.Text, txtEmail.Text, txtPassword.Text);
            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Administrator account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("The administrator account was created. Log in with " + result.Student.Email + ".",
                "Administrator account", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to exit Kampüs?",
                "Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            Application.Exit();
            Environment.Exit(0);
        
    }

    }
}
