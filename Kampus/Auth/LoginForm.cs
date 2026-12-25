using System;
using System.Windows.Forms;

namespace Kampus
{
    // The first window of the application.
    // A correct login hides this form and opens the main window (KampusInterface).
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        // Login button (the Enter key also presses it, because AcceptButton = btnLogin)
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter both your student email and password.", "Missing information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!AuthService.IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address.", "Invalid email",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            // AuthService checks the password hash in the database and starts the Session
            AuthResult result = AuthService.Login(txtEmail.Text, txtPassword.Text);
            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            OpenMainWindow();
        }

        // "Don't have an account? Register" link
        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm register = new RegisterForm();
            register.ShowDialog(this);
        }

        // Loads the student's settings, shows the main window and hides this form (Week 7: Hide, not Close)
        private void OpenMainWindow()
        {
            AppSettings.Load();
            txtPassword.Clear();

            KampusInterface main = new KampusInterface(this);
            main.Show();
            this.Hide();
        }

        // Called by the main window after Logout
        public void ShowAgain()
        {
            txtEmail.Clear();
            txtPassword.Clear();
            this.Show();
            txtEmail.Focus();
        }
    }
}
