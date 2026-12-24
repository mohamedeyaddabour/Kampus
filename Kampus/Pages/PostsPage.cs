using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Kampus
{
    public class PostsPage : CrudPage<Post>
    {
        public PostsPage() : base(DataStore.Posts)
        {
        }

        // Add and edit use the designed PostForm window
        protected override Form CreateDesignedDialog(Post item)
        {
            // The author is the signed-in student's profile name. The post window has no author box,
            // so the name is filled in here for a new post (edits keep the original author).
            if (item.Id == 0 && string.IsNullOrWhiteSpace(item.Author))
            {
                item.Author = AppSettings.DisplayName;
            }

            return new PostForm(item);
        }

        protected override string Heading { get { return "Community posts"; } }
        protected override string Subheading { get { return "Ask questions, share news and help other students."; } }
        protected override string ItemName { get { return "post"; } }
        protected override string AddText { get { return "+ Ask for help"; } }

        protected override FieldSpec[] Fields
        {
            get
            {
                return new[]
                {
                    new FieldSpec("Title", "Title", FieldKind.Text, true),
                    new FieldSpec("Category", "Category", FieldKind.Choice, true, KbuData.PostCategories),
                    new FieldSpec("Department", "Department", FieldKind.Choice, true, KbuData.PostDepartments),
                    new FieldSpec("Body", "Message", FieldKind.Multiline, true)
                };
            }
        }

        protected override Dictionary<string, string> ToValues(Post item)
        {
            return new Dictionary<string, string>
            {
                { "Title", item.Title },
                { "Category", item.Category },
                { "Department", item.Department },
                { "Body", item.Body }
            };
        }

        protected override Post FromValues(Dictionary<string, string> v, Post existing)
        {
            Post post = existing ?? new Post { Author = AppSettings.DisplayName, CreatedAt = DateTime.Now };
            post.Title = v["Title"];
            post.Category = v["Category"];
            post.Department = v["Department"];
            post.Body = v["Body"];
            return post;
        }

        // Only the author edits a post. Anyone can open it and reply.
        protected override bool CanModify(Post item)
        {
            return item.StudentId > 0 && item.StudentId == Session.CurrentStudentId;
        }

        // The author deletes their own post; an administrator can delete any post (moderation)
        protected override bool CanDelete(Post item)
        {
            return CanModify(item) || Session.IsAdmin;
        }

        protected override string CardTitle(Post item) { return item.Title; }

        protected override string CardMeta(Post item)
        {
            return item.Category + " | " + item.Department + " | " + item.Replies.Count + " replies | " +
                item.CreatedAt.ToString("dd MMM yyyy");
        }

        protected override string CardBody(Post item) { return item.Body; }

        protected override IEnumerable<Post> Sort(IEnumerable<Post> items)
        {
            return items.OrderByDescending(p => p.CreatedAt);
        }

        protected override IEnumerable<CardAction> ExtraActions(Post item)
        {
            yield return new CardAction("Open", () => OpenPost(item));
        }

        private void OpenPost(Post post)
        {
            using (PostDetailForm dialog = new PostDetailForm(post))
            {
                dialog.ShowDialog(FindForm());
                if (dialog.Changed)
                {
                    TryRun(() => Repository.Update(post));
                    Reload();
                }
            }
        }
    }
}
