using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Kampus
{
    // Change the password of the signed-in account: current password, new password and confirmation.
    // The checking and the hashing are done by AuthService.ChangePassword.
    public class ChangePasswordDialog : Form
    {
        private readonly Guna2TextBox current;
        private readonly Guna2TextBox newPassword;
        private readonly Guna2TextBox confirm;

        public ChangePasswordDialog()
        {
            Text = "Change password";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Theme.Surface;
            Font = Theme.BodyFont;
            ClientSize = new Size(460, 372);

            Panel body = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface };
            Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 72, BackColor = Theme.Background };

            current = PasswordField(body, "Current password", 16);
            newPassword = PasswordField(body, "New password", 94);
            confirm = PasswordField(body, "Confirm new password", 172);
            body.Controls.Add(Ui.Muted("At least " + AuthService.MinPasswordLength + " characters.", 24, 250));

            Button cancel = new Button
            {
                Text = "Cancel",
                Location = new Point(196, 16),
                Size = new Size(104, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Surface,
                ForeColor = Theme.TextMuted,
                DialogResult = DialogResult.Cancel
            };

            Guna2Button change = Ui.PrimaryButton("Change password", 308, 14, 132);
            change.Click += (s, e) => Change();

            footer.Controls.Add(cancel);
            footer.Controls.Add(change);

            Controls.Add(body);
            Controls.Add(footer);
            CancelButton = cancel;
        }

        private static Guna2TextBox PasswordField(Panel body, string label, int y)
        {
            body.Controls.Add(Ui.FieldLabel(label, 24, y));
            Guna2TextBox box = Ui.Input(24, y + 24, 412);
            box.PasswordChar = '\u2022';
            body.Controls.Add(box);
            return box;
        }

        private void Change()
        {
            AuthResult result = AuthService.ChangePassword(current.Text, newPassword.Text, confirm.Text);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Change password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                current.Focus();
                return;
            }

            MessageBox.Show("Your password was changed.", "Change password",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
    }
}
