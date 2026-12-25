using System;
using System.Text;
using System.Windows.Forms;

namespace Kampus
{
    // Shows a post with its replies, and lets the student write a reply (Week 7: dialog with ShowDialog)
    public partial class PostDetailForm : Form
    {
        private Post post;                  // the post we show
        public bool Changed = false;        // true when the student wrote a reply (the page then saves the post)

        public PostDetailForm(Post post)
        {
            InitializeComponent();
            this.post = post;
        }

        private void PostDetailForm_Load(object sender, EventArgs e)
        {
            lblTitle.Text = post.Title;
            lblMeta.Text = post.Category + " | " + post.Department + " | " + post.Author + " | " +
                post.CreatedAt.ToString("dd MMM yyyy");
            txtBody.Text = post.Body;
            ShowReplies();
        }

        // Reply: add the text to the post and show it in the list
        private void btnReply_Click(object sender, EventArgs e)
        {
            string text = txtReply.Text.Trim();
            if (text == "") return;

            Reply reply = new Reply();
            reply.Author = AppSettings.DisplayName;
            reply.Body = text;
            reply.CreatedAt = DateTime.Now;
            post.Replies.Add(reply);

            Changed = true;
            txtReply.Clear();
            ShowReplies();
        }

        // Writes all replies, one under the other, into the big box
        private void ShowReplies()
        {
            lblReplies.Text = "Replies (" + post.Replies.Count + ")";

            if (post.Replies.Count == 0)
            {
                txtReplies.Text = "No replies yet.";
                return;
            }

            StringBuilder text = new StringBuilder();
            foreach (Reply reply in post.Replies)
            {
                text.AppendLine(reply.Author + " - " + reply.CreatedAt.ToString("dd MMM HH:mm"));
                text.AppendLine(reply.Body);
                text.AppendLine();
            }
            txtReplies.Text = text.ToString();
        }
    }
}
