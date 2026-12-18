using System;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Kampus
{
    public class RegisterPage : AuthPage
    {
        private readonly Guna2TextBox fullName;
        private readonly Guna2TextBox studentNo;
        private readonly ComboBox year;
        private readonly ComboBox department;
        private readonly Guna2TextBox email;
        private readonly Guna2TextBox password;
        private readonly Guna2TextBox confirm;
        private readonly Action onBackToLogin;

        public RegisterPage(Action onBackToLogin) : base(600)
        {
            this.onBackToLogin = onBackToLogin;

            Card.Controls.Add(Ui.Lbl("Create account", Theme.TitleFont, Theme.TextDark, 40, 30));
            Card.Controls.Add(Ui.Lbl("Join the Kampüs community", Theme.BodyFont, Theme.TextMuted, 40, 78));

            // Full name
            Label lblName = Ui.FieldLabel("Full name", 40, 120);
            fullName = Ui.Input(40, 144, 300);
            fullName.PlaceholderText = "As written on your student card";
            Card.Controls.Add(lblName);
            Card.Controls.Add(fullName);

            // Student number | Year
            Label lblNumber = Ui.FieldLabel("Student number", 40, 194);
            Label lblYear = Ui.FieldLabel("Year", 40, 194);
            studentNo = Ui.Input(40, 218, 130);
            year = Ui.Combo(40, 218, 130, AppSettings.Years);
            Card.Controls.Add(lblNumber);
            Card.Controls.Add(lblYear);
            Card.Controls.Add(studentNo);
            Card.Controls.Add(year);
            Ui.StretchRow(Card, 40, 16, lblNumber, lblYear);
            Ui.StretchRow(Card, 40, 16, studentNo, year);

            // Faculty / department
            Card.Controls.Add(Ui.FieldLabel("Faculty / department", 40, 268));
            department = Ui.Combo(40, 292, 300, AppSettings.Departments);
            Card.Controls.Add(department);

            // Email
            Card.Controls.Add(Ui.FieldLabel("Student email", 40, 342));
            email = Ui.Input(40, 366, 300);
            email.PlaceholderText = "name@campus.edu";
            Card.Controls.Add(email);

            // Password | Confirm password
            Label lblPassword = Ui.FieldLabel("Password", 40, 416);
            Label lblConfirm = Ui.FieldLabel("Confirm password", 40, 416);
            password = Ui.Input(40, 440, 130);
            password.PasswordChar = '•';
            confirm = Ui.Input(40, 440, 130);
            confirm.PasswordChar = '•';
            Card.Controls.Add(lblPassword);
            Card.Controls.Add(lblConfirm);
            Card.Controls.Add(password);
            Card.Controls.Add(confirm);
            Ui.StretchRow(Card, 40, 16, lblPassword, lblConfirm);
            Ui.StretchRow(Card, 40, 16, password, confirm);

            Guna2Button register = Ui.PrimaryButton("Register", 40, 504, 300);
            register.Click += (s, e) => TryRegister();
            Card.Controls.Add(register);

            LinkLabel login = Ui.Link("Already have an account? Login", 40, 562);
            login.LinkClicked += (s, e) => onBackToLogin();
            Card.Controls.Add(login);

            Ui.StretchWidth(Card, 40, fullName, department, email, register);
        }

        private void TryRegister()
        {
            if (string.IsNullOrWhiteSpace(fullName.Text) ||
                string.IsNullOrWhiteSpace(studentNo.Text) ||
                string.IsNullOrWhiteSpace(email.Text) ||
                string.IsNullOrWhiteSpace(password.Text) ||
                string.IsNullOrWhiteSpace(confirm.Text) ||
                department.SelectedIndex < 0 ||
                year.SelectedIndex < 0)
            {
                MessageBox.Show("Please complete all registration fields.", "Missing information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!AuthService.IsValidEmail(email.Text))
            {
                MessageBox.Show("Please enter a valid student email address.", "Invalid email",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                email.Focus();
                return;
            }

            if (password.Text.Length < AuthService.MinPasswordLength)
            {
                MessageBox.Show("Your password must contain at least 8 characters.", "Password too short",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                password.Focus();
                return;
            }

            if (password.Text != confirm.Text)
            {
                MessageBox.Show("The passwords do not match.", "Check password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                confirm.Focus();
                return;
            }

            // Creates the account (hashed password and default settings) in the database
            AuthResult result = AuthService.Register(
                fullName.Text, studentNo.Text, email.Text,
                department.SelectedItem.ToString(), year.SelectedItem.ToString(), password.Text);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Your account was created. You can log in now.",
                "Account created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            onBackToLogin();
        }
    }
}
