using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Kampus
{
    // Shared list page: search, add, edit, delete. A feature page only describes its fields and cards.
    public abstract class CrudPage<T> : UserControl where T : class, IEntity, new()
    {
        // A button shown on each card, for example "Open" or "Open in Maps"
        protected sealed class CardAction
        {
            public CardAction(string text, Action run)
            {
                Text = text;
                Run = run;
            }

            public string Text { get; }
            public Action Run { get; }
        }

        protected readonly IRepository<T> Repository;
        private readonly ResponsiveGrid grid;
        private readonly Guna2TextBox search;

        protected CrudPage(IRepository<T> repository)
        {
            Repository = repository;
            BackColor = Theme.Background;

            grid = new ResponsiveGrid(MinCardWidth);

            Panel header = Ui.PageHeader(Heading, Subheading);
            if (!IsReadOnly)
            {
                Guna2Button add = Ui.PrimaryButton(AddText, 0, 0, 180);
                add.Click += (s, e) => AddRecord();
                header.Controls.Add(add);
                Ui.AttachRight(header, add, 28);
            }

            Panel toolbar = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Theme.Background };
            search = Ui.Input(24, 12, 320);
            search.PlaceholderText = "Search...";
            toolbar.Controls.Add(search);
            toolbar.Resize += (s, e) => search.Width = Math.Max(200, Math.Min(480, toolbar.Width - 48));
            search.TextChanged += (s, e) => Reload();

            Panel info = InfoPanel();

            // Docking: the last control added is the topmost one
            Controls.Add(grid);
            if (info != null) Controls.Add(info);
            Controls.Add(toolbar);
            Controls.Add(header);

            Load += (s, e) => Reload();
        }

        protected abstract string Heading { get; }
        protected abstract string Subheading { get; }
        protected abstract string ItemName { get; }
        protected abstract FieldSpec[] Fields { get; }
        protected abstract Dictionary<string, string> ToValues(T item);
        protected abstract T FromValues(Dictionary<string, string> values, T existing);
        protected abstract string CardTitle(T item);
        protected abstract string CardMeta(T item);
        protected abstract string CardBody(T item);

        protected virtual string AddText { get { return "+ Add"; } }
        protected virtual bool ReadOnly { get { return false; } }
        protected virtual int MinCardWidth { get { return 340; } }

        protected virtual Panel InfoPanel() { return null; }

        // No Add/Edit/Delete buttons when the page is read-only, or when the data is shared campus
        // information and the signed-in student is not an administrator. (The repository enforces the same rule.)
        private bool IsReadOnly
        {
            get
            {
                IWriteProtected guarded = Repository as IWriteProtected;
                return ReadOnly || (guarded != null && guarded.WritesNeedAdmin && !Session.IsAdmin);
            }
        }

        // Who may delete a card (defaults to who may edit it). The database also enforces this.
        protected virtual bool CanDelete(T item) { return CanModify(item); }

        // Who may edit or delete a card. The database also enforces this.
        protected virtual bool CanModify(T item) { return true; }

        protected virtual IEnumerable<T> Source() { return Repository.GetAll(); }

        protected virtual IEnumerable<T> Sort(IEnumerable<T> items) { return items; }

        protected virtual IEnumerable<CardAction> ExtraActions(T item) { return new CardAction[0]; }

        protected virtual bool Matches(T item, string query)
        {
            if (query.Length == 0) return true;
            string text = CardTitle(item) + " " + CardMeta(item) + " " + CardBody(item);
            return text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // Rebuilds the cards from the current data and search text
        protected void Reload()
        {
            string query = search.Text.Trim();
            grid.ClearItems();

            List<T> items = Sort(Source()).Where(item => Matches(item, query)).ToList();
            if (items.Count == 0)
            {
                string hint = IsReadOnly
                    ? "Nothing here yet."
                    : "Nothing here yet. Click \"" + AddText + "\" to create the first one.";
                Label note = Ui.Muted(query.Length > 0 ? "No results for \"" + query + "\"." : hint, 0, 0);
                note.Tag = "wide";
                grid.AddItem(note);
            }

            foreach (T item in items)
            {
                grid.AddItem(BuildCard(item));
            }
            grid.Rearrange();
        }

        private CardPanel BuildCard(T item)
        {
            CardPanel card = Ui.Card(360, 186);

            Label title = Ui.Lbl(CardTitle(item), Theme.HeadingFont, Theme.TextDark, 20, 16);
            title.AutoSize = false;
            title.AutoEllipsis = true;
            title.Size = new Size(320, 22);

            Label meta = Ui.Lbl(CardMeta(item), Theme.SmallFont, Theme.TextMuted, 20, 42);
            meta.AutoSize = false;
            meta.AutoEllipsis = true;
            meta.Size = new Size(320, 18);

            Label body = Ui.Lbl(CardBody(item), Theme.BodyFont, Theme.TextDark, 20, 66);
            body.AutoSize = false;
            body.Size = new Size(320, 60);

            card.Controls.Add(title);
            card.Controls.Add(meta);
            card.Controls.Add(body);
            Ui.StretchWidth(card, 20, title, meta, body);

            int x = 20;
            foreach (CardAction action in ExtraActions(item))
            {
                CardAction current = action;
                Guna2Button extra = Ui.OutlineButton(current.Text, x, 132, 130);
                extra.Click += (s, e) => current.Run();
                card.Controls.Add(extra);
                x += 138;
            }

            if (!IsReadOnly && CanModify(item))
            {
                Guna2Button edit = Ui.OutlineButton("Edit", x, 132, 84);
                edit.Click += (s, e) => EditRecord(item);
                card.Controls.Add(edit);
                x += 92;
            }

            if (!IsReadOnly && CanDelete(item))
            {
                Guna2Button delete = Ui.DangerButton("Delete", x, 132, 84);
                delete.Click += (s, e) => DeleteRecord(item);
                card.Controls.Add(delete);
            }

            return card;
        }

        private void AddRecord()
        {
            T created;
            if (!ShowEditor("Add " + ItemName, null, out created)) return;

            TryRun(() => Repository.Add(created));
            Reload();
        }

        private void EditRecord(T item)
        {
            T updated;
            if (!ShowEditor("Edit " + ItemName, item, out updated)) return;

            TryRun(() => Repository.Update(updated));
            Reload();
        }

        private void DeleteRecord(T item)
        {
            DialogResult answer = MessageBox.Show("Delete this " + ItemName + "?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            TryRun(() => Repository.Delete(item.Id));
            Reload();
        }

        // Runs a database change and shows a message instead of crashing when it is refused
        protected bool TryRun(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception ex) when (ex is DataAccessException || ex is InvalidOperationException)
            {
                MessageBox.Show(ex.Message, "Could not save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        // A page with a designed (drag-and-drop) window returns it here.
        // Return null to use the generic editor built from the Fields list.
        protected virtual Form CreateDesignedDialog(T item)
        {
            return null;
        }

        private bool ShowEditor(string title, T existing, out T result)
        {
            result = null;

            // Designed window: it edits the record in place and returns OK only when saved
            T designedTarget = existing ?? new T();
            Form designed = CreateDesignedDialog(designedTarget);
            if (designed != null)
            {
                using (designed)
                {
                    if (designed.ShowDialog(FindForm()) != DialogResult.OK) return false;
                }

                result = designedTarget;
                return true;
            }

            // Otherwise the generic editor
            using (RecordEditor editor = new RecordEditor(title, Fields, existing == null ? null : ToValues(existing)))
            {
                if (editor.ShowDialog(FindForm()) != DialogResult.OK) return false;

                result = FromValues(editor.Values, existing);
                return true;
            }
        }

    }
}
