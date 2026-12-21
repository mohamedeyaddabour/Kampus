using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Kampus
{
    // Phone numbers, websites and useful information for students
    public class HelpPage : UserControl
    {
        public HelpPage()
        {
            BackColor = Theme.Background;

            ResponsiveGrid grid = new ResponsiveGrid(360);

            foreach (InfoItem info in KbuData.Contacts)
            {
                CardPanel card = Ui.Card(360, 176);

                Label title = Ui.Lbl(info.Title, Theme.HeadingFont, Theme.TextDark, 20, 16);
                title.AutoSize = false;
                title.AutoEllipsis = true;
                title.Size = new Size(320, 22);

                Label body = Ui.Lbl(info.Body, Theme.BodyFont, Theme.TextMuted, 20, 46);
                body.AutoSize = false;
                body.Size = new Size(320, 78);

                card.Controls.Add(title);
                card.Controls.Add(body);
                Ui.StretchWidth(card, 20, title, body);

                if (info.Url.Length > 0)
                {
                    string url = info.Url;
                    Guna2Button open = Ui.OutlineButton(info.LinkText.Length > 0 ? info.LinkText : "Open", 20, 128, 160);
                    open.Click += (s, e) => Ui.OpenUrl(url);
                    card.Controls.Add(open);
                }

                grid.AddItem(card);
            }

            Controls.Add(grid);
            Controls.Add(Ui.PageHeader("Help & contacts", "Phone numbers, websites and useful information for students."));
        }
    }
}
