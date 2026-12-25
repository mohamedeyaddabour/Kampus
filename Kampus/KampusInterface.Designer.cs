namespace Kampus
{
    partial class KampusInterface
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.navPopup = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miDashboard = new System.Windows.Forms.ToolStripMenuItem();
            this.miHome = new System.Windows.Forms.ToolStripMenuItem();
            this.miPosts = new System.Windows.Forms.ToolStripMenuItem();
            this.miNotifications = new System.Windows.Forms.ToolStripMenuItem();
            this.miSolutions = new System.Windows.Forms.ToolStripMenuItem();
            this.sep1 = new System.Windows.Forms.ToolStripSeparator();
            this.miEvents = new System.Windows.Forms.ToolStripMenuItem();
            this.miAnnouncements = new System.Windows.Forms.ToolStripMenuItem();
            this.miLostFound = new System.Windows.Forms.ToolStripMenuItem();
            this.sep2 = new System.Windows.Forms.ToolStripSeparator();
            this.miClasses = new System.Windows.Forms.ToolStripMenuItem();
            this.miCafeteria = new System.Windows.Forms.ToolStripMenuItem();
            this.miLibrary = new System.Windows.Forms.ToolStripMenuItem();
            this.miTransport = new System.Windows.Forms.ToolStripMenuItem();
            this.miMap = new System.Windows.Forms.ToolStripMenuItem();
            this.sep3 = new System.Windows.Forms.ToolStripSeparator();
            this.miHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.navPopup.SuspendLayout();
            this.profileMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miName = new System.Windows.Forms.ToolStripLabel();
            this.miEmail = new System.Windows.Forms.ToolStripLabel();
            this.sep4 = new System.Windows.Forms.ToolStripSeparator();
            this.miProfile = new System.Windows.Forms.ToolStripMenuItem();
            this.miProfileNotifications = new System.Windows.Forms.ToolStripMenuItem();
            this.miSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.miProfileHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.sep5 = new System.Windows.Forms.ToolStripSeparator();
            this.miLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.profileMenu.SuspendLayout();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelNavbar = new System.Windows.Forms.Panel();
            this.panelIndicator = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblDashboard = new System.Windows.Forms.Label();
            this.lblHome = new System.Windows.Forms.Label();
            this.lblPosts = new System.Windows.Forms.Label();
            this.lblSolutions = new System.Windows.Forms.Label();
            this.btnMenu = new Guna.UI2.WinForms.Guna2Button();
            this.btnProfile = new Guna.UI2.WinForms.Guna2Button();
            this.panelNavbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 68);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1184, 653);
            this.panelContent.TabIndex = 10;
            // 
            // panelNavbar
            // 
            this.panelNavbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelNavbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelNavbar.Location = new System.Drawing.Point(0, 0);
            this.panelNavbar.Name = "panelNavbar";
            this.panelNavbar.Size = new System.Drawing.Size(1184, 68);
            this.panelNavbar.TabIndex = 9;
            this.panelNavbar.Resize += new System.EventHandler(this.panelNavbar_Resize);
            this.panelNavbar.Controls.Add(this.panelIndicator);
            this.panelNavbar.Controls.Add(this.picLogo);
            this.panelNavbar.Controls.Add(this.lblBrand);
            this.panelNavbar.Controls.Add(this.lblDashboard);
            this.panelNavbar.Controls.Add(this.lblHome);
            this.panelNavbar.Controls.Add(this.lblPosts);
            this.panelNavbar.Controls.Add(this.lblSolutions);
            this.panelNavbar.Controls.Add(this.btnMenu);
            this.panelNavbar.Controls.Add(this.btnProfile);
            // 
            // panelIndicator
            // 
            this.panelIndicator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.panelIndicator.Location = new System.Drawing.Point(190, 56);
            this.panelIndicator.Name = "panelIndicator";
            this.panelIndicator.Size = new System.Drawing.Size(72, 3);
            this.panelIndicator.TabIndex = 0;
            this.panelIndicator.Visible = false;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(20, 14);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(132, 40);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 1;
            this.picLogo.TabStop = false;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(20, 20);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(75, 30);
            this.lblBrand.TabIndex = 2;
            this.lblBrand.Text = "Kampüs";
            this.lblBrand.Visible = false;
            // 
            // lblDashboard
            // 
            this.lblDashboard.AutoSize = false;
            this.lblDashboard.BackColor = System.Drawing.Color.Transparent;
            this.lblDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblDashboard.Location = new System.Drawing.Point(170, 15);
            this.lblDashboard.Name = "lblDashboard";
            this.lblDashboard.Size = new System.Drawing.Size(112, 38);
            this.lblDashboard.TabIndex = 3;
            this.lblDashboard.Tag = "dashboard";
            this.lblDashboard.Text = "Dashboard";
            this.lblDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDashboard.UseMnemonic = false;
            this.lblDashboard.Click += new System.EventHandler(this.navLink_Click);
            this.lblDashboard.MouseEnter += new System.EventHandler(this.navLink_MouseEnter);
            this.lblDashboard.MouseLeave += new System.EventHandler(this.navLink_MouseLeave);
            // 
            // lblHome
            // 
            this.lblHome.AutoSize = false;
            this.lblHome.BackColor = System.Drawing.Color.Transparent;
            this.lblHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblHome.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblHome.Location = new System.Drawing.Point(290, 15);
            this.lblHome.Name = "lblHome";
            this.lblHome.Size = new System.Drawing.Size(112, 38);
            this.lblHome.TabIndex = 4;
            this.lblHome.Tag = "home";
            this.lblHome.Text = "Home";
            this.lblHome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHome.UseMnemonic = false;
            this.lblHome.Click += new System.EventHandler(this.navLink_Click);
            this.lblHome.MouseEnter += new System.EventHandler(this.navLink_MouseEnter);
            this.lblHome.MouseLeave += new System.EventHandler(this.navLink_MouseLeave);
            // 
            // lblPosts
            // 
            this.lblPosts.AutoSize = false;
            this.lblPosts.BackColor = System.Drawing.Color.Transparent;
            this.lblPosts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblPosts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPosts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblPosts.Location = new System.Drawing.Point(410, 15);
            this.lblPosts.Name = "lblPosts";
            this.lblPosts.Size = new System.Drawing.Size(112, 38);
            this.lblPosts.TabIndex = 5;
            this.lblPosts.Tag = "posts";
            this.lblPosts.Text = "Posts";
            this.lblPosts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPosts.UseMnemonic = false;
            this.lblPosts.Click += new System.EventHandler(this.navLink_Click);
            this.lblPosts.MouseEnter += new System.EventHandler(this.navLink_MouseEnter);
            this.lblPosts.MouseLeave += new System.EventHandler(this.navLink_MouseLeave);
            // 
            // lblSolutions
            // 
            this.lblSolutions.AutoSize = false;
            this.lblSolutions.BackColor = System.Drawing.Color.Transparent;
            this.lblSolutions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblSolutions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSolutions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSolutions.Location = new System.Drawing.Point(530, 15);
            this.lblSolutions.Name = "lblSolutions";
            this.lblSolutions.Size = new System.Drawing.Size(112, 38);
            this.lblSolutions.TabIndex = 6;
            this.lblSolutions.Tag = "solutions";
            this.lblSolutions.Text = "Solutions";
            this.lblSolutions.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSolutions.UseMnemonic = false;
            this.lblSolutions.Click += new System.EventHandler(this.navLink_Click);
            this.lblSolutions.MouseEnter += new System.EventHandler(this.navLink_MouseEnter);
            this.lblSolutions.MouseLeave += new System.EventHandler(this.navLink_MouseLeave);
            // 
            // btnMenu
            // 
            this.btnMenu.BorderRadius = 10;
            this.btnMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenu.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnMenu.Font = new System.Drawing.Font("Segoe UI Symbol", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenu.ForeColor = System.Drawing.Color.White;
            this.btnMenu.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnMenu.Location = new System.Drawing.Point(1050, 14);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(44, 40);
            this.btnMenu.TabIndex = 7;
            this.btnMenu.Text = "☰";
            this.btnMenu.Visible = false;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnProfile
            // 
            this.btnProfile.BorderRadius = 21;
            this.btnProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProfile.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnProfile.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProfile.ForeColor = System.Drawing.Color.White;
            this.btnProfile.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnProfile.Location = new System.Drawing.Point(1118, 13);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(42, 42);
            this.btnProfile.TabIndex = 8;
            this.btnProfile.Text = "S";
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            // 
            // navPopup
            // 
            this.navPopup.BackColor = System.Drawing.Color.White;
            this.navPopup.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.navPopup.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miDashboard,
            this.miHome,
            this.miPosts,
            this.miNotifications,
            this.miSolutions,
            this.sep1,
            this.miEvents,
            this.miAnnouncements,
            this.miLostFound,
            this.sep2,
            this.miClasses,
            this.miCafeteria,
            this.miLibrary,
            this.miTransport,
            this.miMap,
            this.sep3,
            this.miHelp});
            this.navPopup.Name = "navPopup";
            this.navPopup.ShowCheckMargin = false;
            this.navPopup.ShowImageMargin = false;
            this.navPopup.Size = new System.Drawing.Size(264, 300);
            // 
            // miDashboard
            // 
            this.miDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miDashboard.Name = "miDashboard";
            this.miDashboard.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miDashboard.Size = new System.Drawing.Size(263, 34);
            this.miDashboard.Tag = "dashboard";
            this.miDashboard.Text = "Dashboard";
            this.miDashboard.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // miHome
            // 
            this.miHome.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miHome.Name = "miHome";
            this.miHome.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miHome.Size = new System.Drawing.Size(263, 34);
            this.miHome.Tag = "home";
            this.miHome.Text = "Home";
            this.miHome.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // miPosts
            // 
            this.miPosts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miPosts.Name = "miPosts";
            this.miPosts.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miPosts.Size = new System.Drawing.Size(263, 34);
            this.miPosts.Tag = "posts";
            this.miPosts.Text = "Community posts";
            this.miPosts.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // miNotifications
            // 
            this.miNotifications.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miNotifications.Name = "miNotifications";
            this.miNotifications.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miNotifications.Size = new System.Drawing.Size(263, 34);
            this.miNotifications.Tag = "notifications";
            this.miNotifications.Text = "Notifications";
            this.miNotifications.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // miSolutions
            // 
            this.miSolutions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miSolutions.Name = "miSolutions";
            this.miSolutions.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miSolutions.Size = new System.Drawing.Size(263, 34);
            this.miSolutions.Tag = "solutions";
            this.miSolutions.Text = "Problems & solutions";
            this.miSolutions.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // sep1
            // 
            this.sep1.Name = "sep1";
            this.sep1.Size = new System.Drawing.Size(260, 6);
            // 
            // miEvents
            // 
            this.miEvents.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miEvents.Name = "miEvents";
            this.miEvents.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miEvents.Size = new System.Drawing.Size(263, 34);
            this.miEvents.Tag = "events";
            this.miEvents.Text = "Events";
            this.miEvents.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // miAnnouncements
            // 
            this.miAnnouncements.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miAnnouncements.Name = "miAnnouncements";
            this.miAnnouncements.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miAnnouncements.Size = new System.Drawing.Size(263, 34);
            this.miAnnouncements.Tag = "announcements";
            this.miAnnouncements.Text = "Announcements";
            this.miAnnouncements.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // miLostFound
            // 
            this.miLostFound.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miLostFound.Name = "miLostFound";
            this.miLostFound.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miLostFound.Size = new System.Drawing.Size(263, 34);
            this.miLostFound.Tag = "lostfound";
            this.miLostFound.Text = "Lost & found";
            this.miLostFound.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // sep2
            // 
            this.sep2.Name = "sep2";
            this.sep2.Size = new System.Drawing.Size(260, 6);
            // 
            // miClasses
            // 
            this.miClasses.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miClasses.Name = "miClasses";
            this.miClasses.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miClasses.Size = new System.Drawing.Size(263, 34);
            this.miClasses.Tag = "classes";
            this.miClasses.Text = "Class schedule";
            this.miClasses.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // miCafeteria
            // 
            this.miCafeteria.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miCafeteria.Name = "miCafeteria";
            this.miCafeteria.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miCafeteria.Size = new System.Drawing.Size(263, 34);
            this.miCafeteria.Tag = "cafeteria";
            this.miCafeteria.Text = "Cafeteria menu";
            this.miCafeteria.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // miLibrary
            // 
            this.miLibrary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miLibrary.Name = "miLibrary";
            this.miLibrary.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miLibrary.Size = new System.Drawing.Size(263, 34);
            this.miLibrary.Tag = "library";
            this.miLibrary.Text = "Library & study rooms";
            this.miLibrary.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // miTransport
            // 
            this.miTransport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miTransport.Name = "miTransport";
            this.miTransport.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miTransport.Size = new System.Drawing.Size(263, 34);
            this.miTransport.Tag = "transport";
            this.miTransport.Text = "Transport";
            this.miTransport.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // miMap
            // 
            this.miMap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miMap.Name = "miMap";
            this.miMap.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miMap.Size = new System.Drawing.Size(263, 34);
            this.miMap.Tag = "map";
            this.miMap.Text = "Campus map";
            this.miMap.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // sep3
            // 
            this.sep3.Name = "sep3";
            this.sep3.Size = new System.Drawing.Size(260, 6);
            // 
            // miHelp
            // 
            this.miHelp.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miHelp.Name = "miHelp";
            this.miHelp.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miHelp.Size = new System.Drawing.Size(263, 34);
            this.miHelp.Tag = "help";
            this.miHelp.Text = "Help & contacts";
            this.miHelp.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // profileMenu
            // 
            this.profileMenu.BackColor = System.Drawing.Color.White;
            this.profileMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profileMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miName,
            this.miEmail,
            this.sep4,
            this.miProfile,
            this.miProfileNotifications,
            this.miSettings,
            this.miProfileHelp,
            this.sep5,
            this.miLogout});
            this.profileMenu.Name = "profileMenu";
            this.profileMenu.ShowCheckMargin = false;
            this.profileMenu.ShowImageMargin = false;
            this.profileMenu.MinimumSize = new System.Drawing.Size(264, 0);
            this.profileMenu.Size = new System.Drawing.Size(264, 300);
            // 
            // miName
            // 
            this.miName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.miName.Name = "miName";
            this.miName.Padding = new System.Windows.Forms.Padding(8, 8, 8, 0);
            this.miName.Size = new System.Drawing.Size(263, 28);
            this.miName.Text = "Student Name";
            // 
            // miEmail
            // 
            this.miEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.miEmail.Name = "miEmail";
            this.miEmail.Padding = new System.Windows.Forms.Padding(8, 0, 8, 8);
            this.miEmail.Size = new System.Drawing.Size(263, 25);
            this.miEmail.Text = "student@campus.edu";
            // 
            // sep4
            // 
            this.sep4.Name = "sep4";
            this.sep4.Size = new System.Drawing.Size(260, 6);
            // 
            // miProfile
            // 
            this.miProfile.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miProfile.Name = "miProfile";
            this.miProfile.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miProfile.Size = new System.Drawing.Size(263, 34);
            this.miProfile.Tag = "profile";
            this.miProfile.Text = "My profile";
            this.miProfile.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // miProfileNotifications
            // 
            this.miProfileNotifications.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miProfileNotifications.Name = "miProfileNotifications";
            this.miProfileNotifications.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miProfileNotifications.Size = new System.Drawing.Size(263, 34);
            this.miProfileNotifications.Tag = "notifications";
            this.miProfileNotifications.Text = "Notifications";
            this.miProfileNotifications.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // miSettings
            // 
            this.miSettings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miSettings.Name = "miSettings";
            this.miSettings.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miSettings.Size = new System.Drawing.Size(263, 34);
            this.miSettings.Tag = "settings";
            this.miSettings.Text = "Settings";
            this.miSettings.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // miProfileHelp
            // 
            this.miProfileHelp.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miProfileHelp.Name = "miProfileHelp";
            this.miProfileHelp.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miProfileHelp.Size = new System.Drawing.Size(263, 34);
            this.miProfileHelp.Tag = "help";
            this.miProfileHelp.Text = "Help & contacts";
            this.miProfileHelp.Click += new System.EventHandler(this.menuItem_Click);
            // 
            // sep5
            // 
            this.sep5.Name = "sep5";
            this.sep5.Size = new System.Drawing.Size(260, 6);
            // 
            // miLogout
            // 
            this.miLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.miLogout.Name = "miLogout";
            this.miLogout.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.miLogout.Size = new System.Drawing.Size(263, 34);
            this.miLogout.Text = "Logout";
            this.miLogout.Click += new System.EventHandler(this.miLogout_Click);
            // 
            // KampusInterface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1184, 721);
            this.MinimumSize = new System.Drawing.Size(420, 640);
            this.Name = "KampusInterface";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kampüs";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.KampusInterface_FormClosed);
            this.Load += new System.EventHandler(this.KampusInterface_Load);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelNavbar);
            this.navPopup.ResumeLayout(false);
            this.profileMenu.ResumeLayout(false);
            this.profileMenu.PerformLayout();
            this.panelNavbar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelNavbar;
        private System.Windows.Forms.Panel panelIndicator;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblDashboard;
        private System.Windows.Forms.Label lblHome;
        private System.Windows.Forms.Label lblPosts;
        private System.Windows.Forms.Label lblSolutions;
        private Guna.UI2.WinForms.Guna2Button btnMenu;
        private Guna.UI2.WinForms.Guna2Button btnProfile;
        private System.Windows.Forms.ContextMenuStrip navPopup;
        private System.Windows.Forms.ContextMenuStrip profileMenu;
        private System.Windows.Forms.ToolStripMenuItem miDashboard;
        private System.Windows.Forms.ToolStripMenuItem miHome;
        private System.Windows.Forms.ToolStripMenuItem miPosts;
        private System.Windows.Forms.ToolStripMenuItem miNotifications;
        private System.Windows.Forms.ToolStripMenuItem miSolutions;
        private System.Windows.Forms.ToolStripSeparator sep1;
        private System.Windows.Forms.ToolStripMenuItem miEvents;
        private System.Windows.Forms.ToolStripMenuItem miAnnouncements;
        private System.Windows.Forms.ToolStripMenuItem miLostFound;
        private System.Windows.Forms.ToolStripSeparator sep2;
        private System.Windows.Forms.ToolStripMenuItem miClasses;
        private System.Windows.Forms.ToolStripMenuItem miCafeteria;
        private System.Windows.Forms.ToolStripMenuItem miLibrary;
        private System.Windows.Forms.ToolStripMenuItem miTransport;
        private System.Windows.Forms.ToolStripMenuItem miMap;
        private System.Windows.Forms.ToolStripSeparator sep3;
        private System.Windows.Forms.ToolStripMenuItem miHelp;
        private System.Windows.Forms.ToolStripLabel miName;
        private System.Windows.Forms.ToolStripLabel miEmail;
        private System.Windows.Forms.ToolStripSeparator sep4;
        private System.Windows.Forms.ToolStripMenuItem miProfile;
        private System.Windows.Forms.ToolStripMenuItem miProfileNotifications;
        private System.Windows.Forms.ToolStripMenuItem miSettings;
        private System.Windows.Forms.ToolStripMenuItem miProfileHelp;
        private System.Windows.Forms.ToolStripSeparator sep5;
        private System.Windows.Forms.ToolStripMenuItem miLogout;
    }
}
