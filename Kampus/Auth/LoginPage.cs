using System;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Kampus
{
    public class LoginPage : AuthPage
    {
        public LoginPage(Action onLogin, Action onRegister) : base(440)
        {
            Guna2TextBox email = Ui.Input(40, 160, 300);
            email.PlaceholderText = "name@campus.edu";

            Guna2TextBox password = Ui.Input(40, 246, 300);
            password.PasswordChar = '•';
            password.PlaceholderText = "Enter your password";

            Guna2Button login = Ui.PrimaryButton("Login", 40, 316, 300);

            // The button and the Enter key run the same checks
            Action tryLogin = () =>
            {
                if (string.IsNullOrWhiteSpace(email.Text) || string.IsNullOrWhiteSpace(password.Text))
                {
                    MessageBox.Show("Please enter both your student email and password.", "Missing information",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!AuthService.IsValidEmail(email.Text))
                {
                    MessageBox.Show("Please enter a valid email address.", "Invalid email",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    email.Focus();
                    return;
                }

                AuthResult result = AuthService.Login(email.Text, password.Text);
                if (!result.Success)
                {
                    MessageBox.Show(result.Error, "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    password.Clear();
                    password.Focus();
                    return;
                }

                password.Clear();
                onLogin();
            };

            login.Click += (s, e) => tryLogin();

            email.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    password.Focus();
                }
            };

            password.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    tryLogin();
                }
            };

            LinkLabel register = Ui.Link("Don't have an account? Register", 40, 382);
            register.LinkClicked += (s, e) => onRegister();

            Card.Controls.Add(Ui.Lbl("Welcome back", Theme.TitleFont, Theme.TextDark, 40, 36));
            Card.Controls.Add(Ui.Lbl("Sign in with your campus account", Theme.BodyFont, Theme.TextMuted, 40, 84));
            Card.Controls.Add(Ui.FieldLabel("Student email", 40, 134));
            Card.Controls.Add(email);
            Card.Controls.Add(Ui.FieldLabel("Password", 40, 220));
            Card.Controls.Add(password);
            Card.Controls.Add(login);
            Card.Controls.Add(register);

            Ui.StretchWidth(Card, 40, email, password, login);
        }
    }
}
