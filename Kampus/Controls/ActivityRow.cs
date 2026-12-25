using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Kampus
{
    // One line of "Recent activity" on the dashboard: a colored dot, a text and a date
    public partial class ActivityRow : UserControl
    {
        public ActivityRow()
        {
            InitializeComponent();
        }

        // Makes the small square panel a round dot
        private void ActivityRow_Load(object sender, EventArgs e)
        {
            GraphicsPath circle = new GraphicsPath();
            circle.AddEllipse(0, 0, panelDot.Width, panelDot.Height);
            panelDot.Region = new Region(circle);
        }

        public void SetEntry(string text, string date, Color dotColor)
        {
            lblText.Text = text;
            lblTime.Text = date;
            panelDot.BackColor = dotColor;
        }
    }
}
