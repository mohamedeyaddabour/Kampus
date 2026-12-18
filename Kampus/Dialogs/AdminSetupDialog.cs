using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Kampus
{
    // Shown once, before the login screen, while the database has no administrator.
    // The person who sets the application up chooses the name, email and password; nothing is built in.
    public class AdminSetupDialog : Form
    {
        private readonly Guna2TextBox fullName;
        private readonly Guna2TextBox email;
        private readonly Guna2TextBox password;
        private readonly Guna2TextBox confirm;

        public AdminSetupDialog()
        {
            Text = "Kamp\u00fcs - first-time setup";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Theme.Surface;
            Font = Theme.BodyFont;
            ClientSize = new Size(460, 498);

            Panel body = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface };
            Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 72, BackColor = Theme.Background };

            body.Controls.Add(Ui.Heading("Create the administrator account", 24, 16));
            Label intro = Ui.Muted("There is no administrator yet. The administrator manages shared campus information " +
                "(events, announcements, cafeteria menus, buildings, transport and help). " +
                "Choose a strong password and keep it safe.", 24, 50);
            intro.AutoSize = false;
            intro.Size = new Size(412, 62);
            body.Controls.Add(intro);

            fullName = Field(body, "Full name", 120, false);
            email = Field(body, "Email (used to log in)", 198, false);
            password = Field(body, "Password", 276, true);
            confirm = Field(body, "Confirm password", 354, true);

            Button exit = new Button
            {
                Text = "Exit",
                Location = new Point(200, 16),
                Size = new Size(104, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Surface,
                ForeColor = Theme.TextMuted,
                DialogResult = DialogResult.Cancel
            };

            Guna2Button create = Ui.PrimaryButton("Create administrator", 312, 14, 130);
            create.Click += (s, e) => Create();

            footer.Controls.Add(exit);
            footer.Controls.Add(create);

            Controls.Add(body);
            Controls.Add(footer);
            CancelButton = exit;
        }

        private static Guna2TextBox Field(Panel body, string label, int y, bool secret)
        {
            body.Controls.Add(Ui.FieldLabel(label, 24, y));
            Guna2TextBox box = Ui.Input(24, y + 24, 412);
            if (secret) box.PasswordChar = '\u2022';
            body.Controls.Add(box);
            return box;
        }

        private void Create()
        {
            if (password.Text != confirm.Text)
            {
                MessageBox.Show("The passwords do not match.", "Check password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                confirm.Focus();
                return;
            }

            AuthResult result = AuthService.CreateInitialAdmin(fullName.Text, email.Text, password.Text);
            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Administrator account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("The administrator account was created. Log in with " + result.Student.Email + ".",
                "Administrator account", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
    }
}
