using System;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Kampus
{
    // Tiles that open every part of the app
    public partial class HomePage : UserControl
    {
        private Action<string> navigate;   // asks the main window to show another page

        public HomePage(Action<string> navigate)
        {
            InitializeComponent();
            this.navigate = navigate;
        }

        // All 12 tiles use this one handler. The page name is saved in the Tag of each button (see the Designer).
        private void tile_Click(object sender, EventArgs e)
        {
            Guna2Button tile = (Guna2Button)sender;
            navigate((string)tile.Tag);
        }
    }
}
