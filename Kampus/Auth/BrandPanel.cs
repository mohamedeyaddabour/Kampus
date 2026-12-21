using System;
using System.Windows.Forms;

namespace Kampus
{
    // The blue panel with the logo. LoginForm and RegisterForm both place it on their right side.
    public partial class BrandPanel : UserControl
    {
        public BrandPanel()
        {
            InitializeComponent();
        }

        private void BrandPanel_Load(object sender, EventArgs e)
        {
            // Assets\logo.png sits next to the .exe. If it is missing, show the name as text instead.
            picLogo.Image = Ui.LoadLogo();
            if (picLogo.Image == null)
            {
                lblBrandName.Visible = true;
            }
        }
    }
}
