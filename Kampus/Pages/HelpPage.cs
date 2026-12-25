using System;
using System.Windows.Forms;

namespace Kampus
{
    // Phone numbers, websites and useful information for students
    public partial class HelpPage : UserControl
    {
        public HelpPage()
        {
            InitializeComponent();
        }

        // One card for each contact. The cards are created in code because the list comes from KbuData.
        private void HelpPage_Load(object sender, EventArgs e)
        {
            foreach (InfoItem info in KbuData.Contacts)
            {
                RecordCard card = new RecordCard();
                card.SetText(info.Title, "", info.Body);
                card.Tag = info.Url;   // the website of this card

                if (info.Url.Length == 0) card.ShowButtons("", false, false);
                else if (info.LinkText.Length == 0) card.ShowButtons("Open", false, false);
                else card.ShowButtons(info.LinkText, false, false);

                card.ExtraClicked += card_ExtraClicked;
                grid.AddItem(card);
            }

            grid.Rearrange();
        }

        // The website button of a card
        private void card_ExtraClicked(object sender, EventArgs e)
        {
            RecordCard card = (RecordCard)sender;
            Ui.OpenUrl((string)card.Tag);
        }
    }
}
