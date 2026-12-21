using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Kampus
{
    // Colors for the dropdown menus
    public class MenuColors : ProfessionalColorTable
    {
        public override Color MenuItemSelected { get { return Theme.SoftBlue; } }
        public override Color MenuItemSelectedGradientBegin { get { return Theme.SoftBlue; } }
        public override Color MenuItemSelectedGradientEnd { get { return Theme.SoftBlue; } }
        public override Color MenuItemBorder { get { return Theme.SoftBlue; } }
        public override Color MenuBorder { get { return Theme.Border; } }
        public override Color ToolStripDropDownBackground { get { return Theme.Surface; } }
        public override Color ImageMarginGradientBegin { get { return Theme.Surface; } }
        public override Color ImageMarginGradientMiddle { get { return Theme.Surface; } }
        public override Color ImageMarginGradientEnd { get { return Theme.Surface; } }
        public override Color SeparatorDark { get { return Theme.Border; } }
        public override Color SeparatorLight { get { return Theme.Surface; } }
    }

    // Dropdown look with a rounded highlight behind the selected item
    public class MenuRenderer : ToolStripProfessionalRenderer
    {
        public MenuRenderer() : base(new MenuColors())
        {
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Selected || !e.Item.Enabled)
            {
                base.OnRenderMenuItemBackground(e);
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle area = new Rectangle(6, 2, e.Item.Width - 12, e.Item.Height - 4);
            using (GraphicsPath path = Ui.RoundedPath(area, 8))
            using (Brush brush = new SolidBrush(Theme.SoftBlue))
            {
                e.Graphics.FillPath(brush, path);
            }
        }
    }
}
