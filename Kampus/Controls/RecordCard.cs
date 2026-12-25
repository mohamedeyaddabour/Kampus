using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Kampus
{
    // One card in a list page: a title, a small line, a text, and the Edit / Delete buttons.
    // The card does not know what it shows. The page fills it and listens to its events.
    public partial class RecordCard : UserControl
    {
        // The page that owns the card listens to these three events (Week 13: UserControl with events)
        public event EventHandler EditClicked;
        public event EventHandler DeleteClicked;
        public event EventHandler ExtraClicked;

        // The database Id of the record shown on this card.
        // The attributes tell the Designer not to save this value in RecordCard.Designer.cs.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int RecordId { get; set; }

        public RecordCard()
        {
            InitializeComponent();
        }

        // Puts the texts on the card
        public void SetText(string title, string meta, string body)
        {
            lblTitle.Text = title;
            lblMeta.Text = meta;
            lblBody.Text = body;
        }

        // Chooses which buttons are visible and places them from left to right.
        // extraText = "" means: no extra button (for example "Open" or "Open in Maps").
        public void ShowButtons(string extraText, bool canEdit, bool canDelete)
        {
            int x = 20;

            btnExtra.Visible = extraText != "";
            if (btnExtra.Visible)
            {
                btnExtra.Text = extraText;
                btnExtra.Left = x;
                x = x + 138;
            }

            btnEdit.Visible = canEdit;
            if (canEdit)
            {
                btnEdit.Left = x;
                x = x + 92;
            }

            btnDelete.Visible = canDelete;
            if (canDelete)
            {
                btnDelete.Left = x;
            }
        }

        // Each button only tells the page "I was clicked". The page decides what to do.
        private void btnExtra_Click(object sender, EventArgs e)
        {
            if (ExtraClicked != null) ExtraClicked(this, e);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (EditClicked != null) EditClicked(this, e);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (DeleteClicked != null) DeleteClicked(this, e);
        }
    }
}
