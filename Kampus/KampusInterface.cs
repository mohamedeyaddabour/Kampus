using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Kampus
{
    // Main window: a dark top navbar with menus, and the area where each page is shown
    public partial class KampusInterface : Form
    {
        private const int MenuWidth = 264;

        private readonly LoginForm loginForm;   // hidden while this window is open
        private bool loggingOut = false;

        private Label[] navLinks;               // the links in the navbar
        private string activeKey = "dashboard"; // the page that is shown now

        public KampusInterface(LoginForm loginForm)
        {
            InitializeComponent();   // created by KampusInterface.Designer.cs
            this.loginForm = loginForm;
        }

        // The window is ready: icon, logo, menus, then show the dashboard
        // (the student is already logged in: LoginForm did that)
        private void KampusInterface_Load(object sender, EventArgs e)
        {
            // Window and taskbar icon (Assets\app.ico next to the .exe)
            string iconPath = Ui.Asset("app.ico");
            if (File.Exists(iconPath)) Icon = new Icon(iconPath);

            // The logo if it exists, otherwise the name as text
            Image logo = Ui.LoadLogo();
            if (logo != null)
            {
                picLogo.Image = logo;
            }
            else
            {
                picLogo.Visible = false;
                lblBrand.Visible = true;
            }

            navLinks = new Label[] { lblDashboard, lblHome, lblPosts, lblSolutions };
            navPopup.Renderer = new MenuRenderer();
            profileMenu.Renderer = new MenuRenderer();

            RefreshProfileMenu();
            LayoutNavbar();
            NavigateTo("dashboard");
        }

        // ---------- Navbar ----------

        private void panelNavbar_Resize(object sender, EventArgs e)
        {
            if (navLinks == null) return;   // the window is still being created
            LayoutNavbar();
        }

        // Wide screens: links in a row. Narrow screens: links move into the menu button.
        private void LayoutNavbar()
        {
            bool wide = panelNavbar.Width >= 860;

            btnProfile.Location = new Point(panelNavbar.Width - btnProfile.Width - 24, 13);
            btnMenu.Location = new Point(btnProfile.Left - btnMenu.Width - 12, 14);
            btnMenu.Visible = !wide;

            int x = 170;
            foreach (Label link in navLinks)
            {
                link.Visible = wide;
                link.Location = new Point(x, 15);
                x = x + link.Width + 8;
            }

            PositionIndicator();
        }

        // A thin blue line under the link of the page that is shown
        private void PositionIndicator()
        {
            Label active = null;
            foreach (Label link in navLinks)
            {
                if ((string)link.Tag == activeKey) active = link;
            }

            if (active == null || !active.Visible)
            {
                panelIndicator.Visible = false;
                return;
            }

            panelIndicator.Location = new Point(active.Left + 20, active.Bottom + 2);
            panelIndicator.Width = active.Width - 40;
            panelIndicator.Visible = true;
        }

        // The four links share these three handlers. The page name is in the Tag of each label (see the Designer).
        private void navLink_Click(object sender, EventArgs e)
        {
            Label link = (Label)sender;
            NavigateTo((string)link.Tag);
        }

        private void navLink_MouseEnter(object sender, EventArgs e)
        {
            Label link = (Label)sender;
            link.ForeColor = Color.White;
        }

        private void navLink_MouseLeave(object sender, EventArgs e)
        {
            Label link = (Label)sender;
            if ((string)link.Tag == activeKey) link.ForeColor = Color.White;
            else link.ForeColor = Theme.NavText;
        }

        // The menu button (narrow windows) shows every page
        private void btnMenu_Click(object sender, EventArgs e)
        {
            navPopup.Show(btnMenu, new Point(0, btnMenu.Height + 6));
        }

        // The round profile button shows the profile menu
        private void btnProfile_Click(object sender, EventArgs e)
        {
            profileMenu.Show(btnProfile, new Point(btnProfile.Width - MenuWidth, btnProfile.Height + 8));
        }

        // ---------- Menus ----------

        // Every page item of both menus uses this handler. The page name is in the Tag of the item.
        private void menuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = (ToolStripMenuItem)sender;
            NavigateTo((string)item.Tag);
        }

        private void miLogout_Click(object sender, EventArgs e)
        {
            Logout();
        }

        // Shows the current name and email in the profile menu and on the round button
        private void RefreshProfileMenu()
        {
            btnProfile.Text = Ui.Initial();
            miName.Text = AppSettings.DisplayName;
            miEmail.Text = AppSettings.Email;
        }

        // ---------- Navigation ----------

        private void NavigateTo(string key)
        {
            activeKey = key;
            foreach (Label link in navLinks)
            {
                if ((string)link.Tag == key) link.ForeColor = Color.White;
                else link.ForeColor = Theme.NavText;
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
                case "profile": return new ProfilePage(OpenSettings);
                case "settings": return new SettingsPage(Logout, RefreshProfileMenu);
                default: return new DashboardPage();
            }
        }

        // The "Edit profile" button of the profile page opens the settings page
        private void OpenSettings()
        {
            NavigateTo("settings");
        }

        private void ShowPage(UserControl page)
        {
            List<Control> previous = new List<Control>();
            foreach (Control c in panelContent.Controls) previous.Add(c);
            panelContent.Controls.Clear();

            page.Dock = DockStyle.Fill;
            panelContent.Controls.Add(page);

            // Dispose the previous page after the current click has finished
            Ui.DisposeLater(this, previous);
        }

        // ---------- Logout and closing ----------

        // Logout: show the login form again and close this window
        private void Logout()
        {
            loggingOut = true;
            Session.End();
            AppSettings.Reset();
            loginForm.ShowAgain();
            Close();
        }

        // Closing this window with the X button ends the whole application
        // (the login form is only hidden, so it would keep the program running)
        private void KampusInterface_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!loggingOut) Application.Exit();
        }
    }
}
