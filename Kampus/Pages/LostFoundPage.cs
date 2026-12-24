using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Kampus
{
    public class LostFoundPage : CrudPage<LostItem>
    {
        public LostFoundPage() : base(DataStore.LostItems)
        {
        }

        // Add and edit use the designed LostItemForm window
        protected override Form CreateDesignedDialog(LostItem item)
        {
            return new LostItemForm(item);
        }

        protected override string Heading { get { return "Lost & found"; } }
        protected override string Subheading { get { return "Report lost things and things you have found."; } }
        protected override string ItemName { get { return "lost or found item"; } }
        protected override string AddText { get { return "+ Report item"; } }

        protected override FieldSpec[] Fields
        {
            get
            {
                return new[]
                {
                    new FieldSpec("Type", "Type", FieldKind.Choice, true, new[] { "Lost", "Found" }),
                    new FieldSpec("Title", "Item", FieldKind.Text, true),
                    new FieldSpec("Location", "Where", FieldKind.Text, true),
                    new FieldSpec("Date", "Date", FieldKind.Date, true),
                    new FieldSpec("Contact", "Contact", FieldKind.Text, false),
                    new FieldSpec("Description", "Description", FieldKind.Multiline, false)
                };
            }
        }

        protected override Dictionary<string, string> ToValues(LostItem item)
        {
            return new Dictionary<string, string>
            {
                { "Type", item.IsLost ? "Lost" : "Found" },
                { "Title", item.Title },
                { "Location", item.Location },
                { "Date", FieldSpec.FromDate(item.Date) },
                { "Contact", item.Contact },
                { "Description", item.Description }
            };
        }

        protected override LostItem FromValues(Dictionary<string, string> v, LostItem existing)
        {
            LostItem item = existing ?? new LostItem();
            item.IsLost = v["Type"] == "Lost";
            item.Title = v["Title"];
            item.Location = v["Location"];
            item.Date = FieldSpec.ToDate(v["Date"]);
            item.Contact = v["Contact"];
            item.Description = v["Description"];
            return item;
        }

        // Only the student who made a report edits it
        protected override bool CanModify(LostItem item)
        {
            return item.StudentId > 0 && item.StudentId == Session.CurrentStudentId;
        }

        // The reporter deletes their own report; an administrator can delete any report (moderation)
        protected override bool CanDelete(LostItem item)
        {
            return CanModify(item) || Session.IsAdmin;
        }

        protected override string CardTitle(LostItem item)
        {
            return (item.IsLost ? "LOST: " : "FOUND: ") + item.Title;
        }

        protected override string CardMeta(LostItem item)
        {
            return item.Date.ToString("dd MMM yyyy") + " | " + item.Location;
        }

        protected override string CardBody(LostItem item)
        {
            return (item.Contact.Length > 0 ? "Contact: " + item.Contact + ". " : "") + item.Description;
        }

        protected override IEnumerable<LostItem> Sort(IEnumerable<LostItem> items)
        {
            return items.OrderByDescending(i => i.Date);
        }
    }
}
