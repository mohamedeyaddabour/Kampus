using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Kampus
{
    // Places its items in as many columns as fit the window.
    // Shows its own scrollbar only when the content is taller than the window.
    // Item.Tag = "wide" makes an item span the full width.
    // Call Rearrange() after showing or hiding items.
    public class ResponsiveGrid : Panel
    {
        private readonly int minItemWidth;
        private readonly int gap;
        private readonly VScrollBar scrollBar;
        private int maxScroll;
        private bool arranging;

        // Used by the Designer (drag the control from the Toolbox onto a page)
        public ResponsiveGrid() : this(340)
        {
        }

        public ResponsiveGrid(int minItemWidth, int gap = 20)
        {
            // The scrollbar is created first: layout can run while the constructor is still going
            scrollBar = new VScrollBar { Dock = DockStyle.Right, Visible = false, SmallChange = 30 };
            this.minItemWidth = minItemWidth;
            this.gap = gap;

            Dock = DockStyle.Fill;
            BackColor = Theme.Background;
            DoubleBuffered = true;
            Padding = new Padding(24, 20, 24, 24);

            scrollBar.ValueChanged += (s, e) => Rearrange();
            Controls.Add(scrollBar);
            MouseWheel += (s, e) => Wheel(e);
        }

        public int ItemCount
        {
            get
            {
                int count = 0;
                foreach (Control c in Controls)
                {
                    if (c != scrollBar) count++;
                }
                return count;
            }
        }

        // Every card that is added (in code or in the Designer) scrolls the grid with the mouse wheel
        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (scrollBar != null && e.Control != scrollBar) e.Control.MouseWheel += (s, args) => Wheel(args);
        }

        public void AddItem(Control item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (scrollBar == null)
                throw new InvalidOperationException("ResponsiveGrid has not finished initialization.");

            Controls.Add(item);
        }

        public void ClearItems()
        {
            List<Control> old = new List<Control>();
            foreach (Control c in Controls)
            {
                if (c != scrollBar) old.Add(c);
            }

            foreach (Control c in old)
            {
                Controls.Remove(c);
            }
            Ui.DisposeLater(this, old);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Rearrange();
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            Rearrange();
        }

        private void Wheel(MouseEventArgs e)
        {
            if (scrollBar == null || !scrollBar.Visible) return;

            int next = scrollBar.Value - (e.Delta / 120) * 60;
            next = Math.Max(0, Math.Min(next, maxScroll));
            if (next != scrollBar.Value) scrollBar.Value = next;
        }

        public void Rearrange()
        {
            // WinForms can call layout before every field exists
            if (scrollBar == null || IsDisposed || Disposing) return;
            if (arranging) return;

            arranging = true;
            try
            {
                int viewport = ClientSize.Height;
                int fullWidth = Math.Max(0, ClientSize.Width - Padding.Horizontal);

                int total = Place(fullWidth, false, 0);
                bool needScroll = total > viewport;

                int width = needScroll ? Math.Max(0, fullWidth - scrollBar.Width) : fullWidth;
                total = Place(width, false, 0);
                needScroll = total > viewport;

                maxScroll = needScroll ? Math.Max(0, total - viewport) : 0;
                scrollBar.Visible = needScroll;

                if (needScroll)
                {
                    scrollBar.Minimum = 0;
                    scrollBar.SmallChange = 30;
                    scrollBar.LargeChange = Math.Max(1, viewport);
                    scrollBar.Maximum = maxScroll + scrollBar.LargeChange - 1;
                    if (scrollBar.Value > maxScroll) scrollBar.Value = maxScroll;
                }
                else
                {
                    if (scrollBar.Value != 0) scrollBar.Value = 0;
                    scrollBar.Minimum = 0;
                    scrollBar.LargeChange = Math.Max(1, viewport);
                    scrollBar.Maximum = Math.Max(0, scrollBar.LargeChange - 1);
                }

                Place(width, true, needScroll ? scrollBar.Value : 0);
            }
            finally
            {
                arranging = false;
            }
        }

        // Positions the visible items (when apply is true) and returns the total content height
        private int Place(int contentWidth, bool apply, int offsetY)
        {
            int columns = Math.Max(1, (contentWidth + gap) / (minItemWidth + gap));
            int itemWidth = Math.Max(120, (contentWidth - gap * (columns - 1)) / columns);

            int x = Padding.Left;
            int y = Padding.Top;
            int col = 0;
            int rowHeight = 0;

            foreach (Control c in Controls)
            {
                if (c == scrollBar || !c.Visible) continue;

                bool wide = c.Tag is string tag && tag == "wide";
                int w = wide ? Math.Max(120, contentWidth) : itemWidth;

                // Start a new row when this item is wide or the current row is full
                if (wide || col == columns)
                {
                    if (col > 0) y += rowHeight + gap;
                    x = Padding.Left;
                    col = 0;
                    rowHeight = 0;
                }

                if (apply) c.SetBounds(x, y - offsetY, w, c.Height);
                rowHeight = Math.Max(rowHeight, c.Height);
                x += w + gap;
                col++;

                if (wide)
                {
                    y += rowHeight + gap;
                    x = Padding.Left;
                    col = 0;
                    rowHeight = 0;
                }
            }

            if (col > 0) y += rowHeight;
            else if (y > Padding.Top) y -= gap;

            return y + Padding.Bottom;
        }
    }
}
