using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Kampus
{
    // Shows a post with its replies, and lets the student reply
    public class PostDetailDialog : Form
    {
        private readonly Post post;
        private readonly TextBox repliesBox;
        private readonly TextBox replyBox;
        private readonly Label repliesTitle;

        public bool Changed { get; private set; }

        public PostDetailDialog(Post post)
        {
            this.post = post;

            Text = "Post";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Theme.Surface;
            Font = Theme.BodyFont;
            ClientSize = new Size(580, 640);

            Label title = Ui.Lbl(post.Title, Theme.HeadingFont, Theme.TextDark, 24, 20);
            title.AutoSize = false;
            title.Size = new Size(532, 48);

            Label meta = Ui.Muted(post.Category + " | " + post.Department + " | " + post.Author + " | " +
                post.CreatedAt.ToString("dd MMM yyyy"), 24, 70);

            TextBox body = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Location = new Point(24, 100),
                Size = new Size(532, 110),
                Text = post.Body
            };

            repliesTitle = Ui.Heading("", 24, 228);
            repliesBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Location = new Point(24, 258),
                Size = new Size(532, 260),
                Text = BuildReplies()
            };

            replyBox = new TextBox
            {
                Location = new Point(24, 540),
                Size = new Size(420, 28),
                Font = Theme.BodyFont
            };

            Guna2Button send = Ui.PrimaryButton("Reply", 456, 536, 100);
            send.Click += (s, e) => SendReply();

            Button close = new Button
            {
                Text = "Close",
                Location = new Point(440, 586),
                Size = new Size(116, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Surface,
                ForeColor = Theme.TextMuted,
                DialogResult = DialogResult.OK
            };

            Controls.Add(title);
            Controls.Add(meta);
            Controls.Add(body);
            Controls.Add(repliesTitle);
            Controls.Add(repliesBox);
            Controls.Add(replyBox);
            Controls.Add(send);
            Controls.Add(close);

            UpdateTitle();
        }

        private void SendReply()
        {
            string text = replyBox.Text.Trim();
            if (text.Length == 0) return;

            post.Replies.Add(new Reply
            {
                Author = AppSettings.DisplayName,
                Body = text,
                CreatedAt = DateTime.Now
            });

            Changed = true;
            replyBox.Clear();
            repliesBox.Text = BuildReplies();
            UpdateTitle();
        }

        private void UpdateTitle()
        {
            repliesTitle.Text = "Replies (" + post.Replies.Count + ")";
        }

        private string BuildReplies()
        {
            if (post.Replies.Count == 0) return "No replies yet.";

            StringBuilder text = new StringBuilder();
            foreach (Reply reply in post.Replies)
            {
                text.AppendLine(reply.Author + " - " + reply.CreatedAt.ToString("dd MMM HH:mm"));
                text.AppendLine(reply.Body);
                text.AppendLine();
            }
            return text.ToString();
        }
    }
}
