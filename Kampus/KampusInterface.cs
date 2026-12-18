using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Kampus
{
    // Main window: a dark top navbar with menus, and the area where each page is shown
    public partial class KampusInterface : Form
    {
        private const int MenuWidth = 264;

        private Panel contentPanel;
        private Panel navbar;
        private Guna2Button menuButton;
        private Guna2Button profileButton;
        private readonly List<Label> navLinks = new List<Label>();
        private Panel navIndicator;
        private string activeKey = "dashboard";
        private ContextMenuStrip navPopup;
        private ContextMenuStrip profileMenu;

        public KampusInterface()
        {
            InitializeComponent();   // created by KampusInterface.Designer.cs

            // Window and taskbar icon (Assets\app.ico next to the .exe)
            string iconPath = Ui.Asset("app.ico");
            if (File.Exists(iconPath)) Icon = new Icon(iconPath);

            BuildLayout();
            ShowLogin();             // the app starts on the login screen
        }

        private void BuildLayout()
        {
            Text = "Kampüs";
            Size = new Size(1200, 760);
            MinimumSize = new Size(420, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;
            Font = Theme.BodyFont;

            contentPanel = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background };
            navPopup = BuildNavPopup();
            profileMenu = BuildProfileMenu();
            navbar = BuildNavbar();
            navbar.Visible = false;

            // Docking rule: the Fill panel is added first, then the Top panel
            Controls.Add(contentPanel);
            Controls.Add(navbar);
        }

        // ---------- Navbar ----------

        private Panel BuildNavbar()
        {
            Panel bar = new Panel { Dock = DockStyle.Top, Height = 68, BackColor = Theme.Navy };
            bar.Resize += (s, e) => LayoutNavbar(bar);

            navIndicator = new Panel { Size = new Size(72, 3), BackColor = Theme.Primary, Visible = false };
            bar.Controls.Add(navIndicator);

            // Brand: the logo if it exists, otherwise the name as text
            Image logo = Ui.LoadLogo();
            if (logo != null)
            {
                bar.Controls.Add(new PictureBox
                {
                    Image = logo,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Size = new Size(132, 40),
                    Location = new Point(20, 14),
                    BackColor = Color.Transparent
                });
            }
            else
            {
                bar.Controls.Add(Ui.Lbl("Kampüs", new Font("Segoe UI", 16F, FontStyle.Bold), Color.White, 20, 20));
            }

            AddNavLink(bar, "Dashboard", "dashboard");
            AddNavLink(bar, "Home", "home");
            AddNavLink(bar, "Posts", "posts");
            AddNavLink(bar, "Solutions", "solutions");

            // Menu button: shows every page (used on narrow windows, and always available)
            menuButton = new Guna2Button
            {
                Text = "☰",
                Font = new Font("Segoe UI Symbol", 14F),
                Size = new Size(44, 40),
                FillColor = Theme.NavHover,
                ForeColor = Color.White,
                BorderRadius = 10,
                Cursor = Cursors.Hand
            };
            menuButton.HoverState.FillColor = Theme.Primary;
            menuButton.Click += (s, e) => navPopup.Show(menuButton, new Point(0, menuButton.Height + 6));
            bar.Controls.Add(menuButton);

            // Profile circle (top right)
            profileButton = new Guna2Button
            {
                Text = Ui.Initial(),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Size = new Size(42, 42),
                FillColor = Theme.Primary,
                ForeColor = Color.White,
                BorderRadius = 21,
                Cursor = Cursors.Hand
            };
            profileButton.HoverState.FillColor = Theme.PrimaryDark;
            profileButton.Click += (s, e) => profileMenu.Show(profileButton, new Point(profileButton.Width - MenuWidth, profileButton.Height + 8));
            bar.Controls.Add(profileButton);

            return bar;
        }

        private void AddNavLink(Panel bar, string text, string key)
        {
            Label link = new Label
            {
                Text = text,
                Size = new Size(112, 38),
                Tag = key,
                BackColor = Color.Transparent,
                ForeColor = Theme.NavText,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                UseMnemonic = false,
                Cursor = Cursors.Hand
            };
            link.Click += (s, e) => NavigateTo(key);
            link.MouseEnter += (s, e) => link.ForeColor = Color.White;
            link.MouseLeave += (s, e) => link.ForeColor = (string)link.Tag == activeKey ? Color.White : Theme.NavText;
            bar.Controls.Add(link);
            navLinks.Add(link);
        }

        // Wide screens: links in a row. Narrow screens: links move into the ☰ menu.
        private void LayoutNavbar(Panel bar)
        {
            bool wide = bar.Width >= 860;

            profileButton.Location = new Point(bar.Width - profileButton.Width - 24, 13);
            menuButton.Location = new Point(profileButton.Left - menuButton.Width - 12, 14);
            menuButton.Visible = !wide;

            int x = 170;
            foreach (Label link in navLinks)
            {
                link.Visible = wide;
                link.Location = new Point(x, 15);
                x += link.Width + 8;
            }

            PositionIndicator();
        }

        // A thin blue line under the current page's link
        private void PositionIndicator()
        {
            Label active = null;
            foreach (Label link in navLinks)
            {
                if ((string)link.Tag == activeKey) active = link;
            }

            bool show = active != null && active.Visible;
            navIndicator.Visible = show;
            if (show)
            {
                navIndicator.Location = new Point(active.Left + 20, active.Bottom + 2);
                navIndicator.Width = active.Width - 40;
            }
        }

        // ---------- Menus ----------

        private static ContextMenuStrip CreateStyledMenu()
        {
            return new ContextMenuStrip
            {
                ShowImageMargin = false,
                ShowCheckMargin = false,
                Renderer = new MenuRenderer(),
                Font = new Font("Segoe UI", 10F),
                BackColor = Theme.Surface
            };
        }

        private static ToolStripMenuItem MenuItem(string text, Action onClick, Color? color = null)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(text)
            {
                Font = new Font("Segoe UI", 10F),
                ForeColor = color ?? Theme.TextDark,
                Padding = new Padding(12, 6, 12, 6)
            };
            item.Click += (s, e) => onClick();
            return item;
        }

        private void AddPageItem(ContextMenuStrip menu, string text, string key)
        {
            menu.Items.Add(MenuItem(text, () => NavigateTo(key)));
        }

        private ContextMenuStrip BuildNavPopup()
        {
            ContextMenuStrip menu = CreateStyledMenu();
            AddPageItem(menu, "Dashboard", "dashboard");
            AddPageItem(menu, "Home", "home");
            AddPageItem(menu, "Community posts", "posts");
            AddPageItem(menu, "Notifications", "notifications");
            AddPageItem(menu, "Problems & solutions", "solutions");
            menu.Items.Add(new ToolStripSeparator());
            AddPageItem(menu, "Events", "events");
            AddPageItem(menu, "Announcements", "announcements");
            AddPageItem(menu, "Lost & found", "lostfound");
            menu.Items.Add(new ToolStripSeparator());
            AddPageItem(menu, "Class schedule", "classes");
            AddPageItem(menu, "Cafeteria menu", "cafeteria");
            AddPageItem(menu, "Library & study rooms", "library");
            AddPageItem(menu, "Transport", "transport");
            AddPageItem(menu, "Campus map", "map");
            menu.Items.Add(new ToolStripSeparator());
            AddPageItem(menu, "Help & contacts", "help");
            return menu;
        }

        private ContextMenuStrip BuildProfileMenu()
        {
            ContextMenuStrip menu = CreateStyledMenu();

            ToolStripControlHost header = new ToolStripControlHost(new ProfileHeader())
            {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoSize = false,
                Size = new Size(MenuWidth, 92)
            };
            menu.Items.Add(header);
            menu.Items.Add(new ToolStripSeparator());
            AddPageItem(menu, "My profile", "profile");
            AddPageItem(menu, "Notifications", "notifications");
            AddPageItem(menu, "Settings", "settings");
            AddPageItem(menu, "Help & contacts", "help");
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(MenuItem("Logout", ShowLogin, Theme.Danger));
            return menu;
        }

        // Rebuilds the profile dropdown and the avatar after the name changes
        private void RefreshProfileMenu()
        {
            profileButton.Text = Ui.Initial();
            ContextMenuStrip previous = profileMenu;
            profileMenu = BuildProfileMenu();
            previous.Dispose();
        }

        // ---------- Navigation ----------

        private void NavigateTo(string key)
        {
            activeKey = key;
            foreach (Label link in navLinks)
            {
                link.ForeColor = (string)link.Tag == key ? Color.White : Theme.NavText;
            }
            PositionIndicator();
            ShowPage(CreatePage(key));
        }

        private UserControl CreatePage(string key)
        {
            switch (key)
            {
                case "home": return new HomePage(NavigateTo);
                case "posts": return new PostsPage();
                case "notifications": return new NotificationsPage();
                case "solutions": return new ProblemsPage();
                case "events": return new EventsPage();
                case "announcements": return new AnnouncementsPage();
                case "lostfound": return new LostFoundPage();
                case "classes": return new SchedulePage();
                case "cafeteria": return new CafeteriaPage();
                case "library": return new LibraryPage();
                case "transport": return new TransportPage();
                case "map": return new CampusMapPage();
                case "help": return new HelpPage();
                case "profile": return new ProfilePage(() => NavigateTo("settings"));
                case "settings": return new SettingsPage(ShowLogin, RefreshProfileMenu);
                default: return new DashboardPage();
            }
        }

        private void ShowPage(UserControl page)
        {
            contentPanel.SuspendLayout();

            List<Control> previous = new List<Control>();
            foreach (Control c in contentPanel.Controls) previous.Add(c);
            contentPanel.Controls.Clear();

            page.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(page);
            contentPanel.ResumeLayout(true);

            // Dispose the previous page after the current click has finished
            Ui.DisposeLater(this, previous);
        }

        // ---------- Login flow ----------

        private void ShowLogin()
        {
            // Nobody is signed in on the login screen: forget the previous student
            Session.End();
            AppSettings.Reset();
            navbar.Visible = false;
            ShowPage(new LoginPage(OnLoggedIn, ShowRegister));
        }

        private void ShowRegister()
        {
            ShowPage(new RegisterPage(ShowLogin));
        }

        private void OnLoggedIn()
        {
            AppSettings.Load();      // the signed-in student's profile and settings
            RefreshProfileMenu();    // the avatar and the dropdown show the new student
            navbar.Visible = true;
            LayoutNavbar(navbar);
            NavigateTo("dashboard");
        }
    }
}
