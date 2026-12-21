using System;
using System.Windows.Forms;

namespace Kampus
{
    // Create a new student account. LoginForm opens this form with ShowDialog().
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        // Fill the two drop-down lists when the form opens
        private void RegisterForm_Load(object sender, EventArgs e)
        {
            cmbYear.Items.AddRange(AppSettings.Years);
            cmbDepartment.Items.AddRange(AppSettings.Departments);
        }

        // Register button: check every field first, then create the account in the database
        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtStudentNo.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirm.Text) ||
                cmbDepartment.SelectedIndex < 0 ||
                cmbYear.SelectedIndex < 0)
            {
                MessageBox.Show("Please complete all registration fields.", "Missing information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!AuthService.IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid student email address.", "Invalid email",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (txtPassword.Text.Length < AuthService.MinPasswordLength)
            {
                MessageBox.Show("Your password must contain at least 8 characters.", "Password too short",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("The passwords do not match.", "Check password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirm.Focus();
                return;
            }

            // AuthService hashes the password and saves the student with default settings
            AuthResult result = AuthService.Register(
                txtFullName.Text, txtStudentNo.Text, txtEmail.Text,
                cmbDepartment.SelectedItem.ToString(), cmbYear.SelectedItem.ToString(), txtPassword.Text);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Your account was created. You can log in now.",
                "Account created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();   // back to the login form
        }

        // "Already have an account? Login" link
        private void linkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

    }
}
