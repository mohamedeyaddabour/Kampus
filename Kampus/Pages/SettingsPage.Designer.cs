namespace Kampus
{
    partial class SettingsPage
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grid = new Kampus.ResponsiveGrid();
            this.cardProfile = new Kampus.CardPanel();
            this.lblProfileTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblStudentNo = new System.Windows.Forms.Label();
            this.txtStudentNo = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.cardAcademic = new Kampus.CardPanel();
            this.lblAcademicTitle = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.cmbDepartment = new System.Windows.Forms.ComboBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.cmbYear = new System.Windows.Forms.ComboBox();
            this.cardInterests = new Kampus.CardPanel();
            this.lblInterestsTitle = new System.Windows.Forms.Label();
            this.chkInterest1 = new System.Windows.Forms.CheckBox();
            this.chkInterest2 = new System.Windows.Forms.CheckBox();
            this.chkInterest3 = new System.Windows.Forms.CheckBox();
            this.chkInterest4 = new System.Windows.Forms.CheckBox();
            this.chkInterest5 = new System.Windows.Forms.CheckBox();
            this.chkInterest6 = new System.Windows.Forms.CheckBox();
            this.chkInterest7 = new System.Windows.Forms.CheckBox();
            this.cardNewPosts = new Kampus.CardPanel();
            this.lblNewPostsTitle = new System.Windows.Forms.Label();
            this.rdoNewPostsOff = new System.Windows.Forms.RadioButton();
            this.rdoNewPostsAll = new System.Windows.Forms.RadioButton();
            this.rdoNewPostsDepartment = new System.Windows.Forms.RadioButton();
            this.cardOther = new Kampus.CardPanel();
            this.lblOtherTitle = new System.Windows.Forms.Label();
            this.chkNotifyReplies = new System.Windows.Forms.CheckBox();
            this.chkNotifyClasses = new System.Windows.Forms.CheckBox();
            this.chkNotifyEvents = new System.Windows.Forms.CheckBox();
            this.chkNotifyCafeteria = new System.Windows.Forms.CheckBox();
            this.cardPrivacy = new Kampus.CardPanel();
            this.lblPrivacyTitle = new System.Windows.Forms.Label();
            this.chkShowProfile = new System.Windows.Forms.CheckBox();
            this.lblPrivacyNote = new System.Windows.Forms.Label();
            this.cardAccount = new Kampus.CardPanel();
            this.lblAccountTitle = new System.Windows.Forms.Label();
            this.lblSignedIn = new System.Windows.Forms.Label();
            this.btnChangePassword = new Guna.UI2.WinForms.Guna2Button();
            this.btnSignOut = new Guna.UI2.WinForms.Guna2Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grid.SuspendLayout();
            this.cardProfile.SuspendLayout();
            this.cardAcademic.SuspendLayout();
            this.cardInterests.SuspendLayout();
            this.cardNewPosts.SuspendLayout();
            this.cardOther.SuspendLayout();
            this.cardPrivacy.SuspendLayout();
            this.cardAccount.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // grid
            // 
            this.grid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 100);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1000, 500);
            this.grid.TabIndex = 43;
            this.grid.Controls.Add(this.cardProfile);
            this.grid.Controls.Add(this.cardAcademic);
            this.grid.Controls.Add(this.cardInterests);
            this.grid.Controls.Add(this.cardNewPosts);
            this.grid.Controls.Add(this.cardOther);
            this.grid.Controls.Add(this.cardPrivacy);
            this.grid.Controls.Add(this.cardAccount);
            // 
            // cardProfile
            // 
            this.cardProfile.BackColor = System.Drawing.Color.White;
            this.cardProfile.Location = new System.Drawing.Point(0, 0);
            this.cardProfile.Name = "cardProfile";
            this.cardProfile.Size = new System.Drawing.Size(360, 300);
            this.cardProfile.TabIndex = 7;
            this.cardProfile.Controls.Add(this.lblProfileTitle);
            this.cardProfile.Controls.Add(this.lblName);
            this.cardProfile.Controls.Add(this.txtName);
            this.cardProfile.Controls.Add(this.lblStudentNo);
            this.cardProfile.Controls.Add(this.txtStudentNo);
            this.cardProfile.Controls.Add(this.lblEmail);
            this.cardProfile.Controls.Add(this.txtEmail);
            // 
            // lblProfileTitle
            // 
            this.lblProfileTitle.AutoSize = true;
            this.lblProfileTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblProfileTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfileTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblProfileTitle.Location = new System.Drawing.Point(24, 22);
            this.lblProfileTitle.Name = "lblProfileTitle";
            this.lblProfileTitle.Size = new System.Drawing.Size(100, 19);
            this.lblProfileTitle.TabIndex = 0;
            this.lblProfileTitle.Text = "Student profile";
            this.lblProfileTitle.UseMnemonic = false;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblName.Location = new System.Drawing.Point(24, 60);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(100, 19);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Full name";
            this.lblName.UseMnemonic = false;
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.txtName.BorderRadius = 10;
            this.txtName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtName.DefaultText = "";
            this.txtName.FillColor = System.Drawing.Color.White;
            this.txtName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtName.Location = new System.Drawing.Point(24, 84);
            this.txtName.Name = "txtName";
            this.txtName.SelectedText = "";
            this.txtName.Size = new System.Drawing.Size(300, 42);
            this.txtName.TabIndex = 2;
            // 
            // lblStudentNo
            // 
            this.lblStudentNo.AutoSize = true;
            this.lblStudentNo.BackColor = System.Drawing.Color.Transparent;
            this.lblStudentNo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblStudentNo.Location = new System.Drawing.Point(24, 136);
            this.lblStudentNo.Name = "lblStudentNo";
            this.lblStudentNo.Size = new System.Drawing.Size(100, 19);
            this.lblStudentNo.TabIndex = 3;
            this.lblStudentNo.Text = "Student number";
            this.lblStudentNo.UseMnemonic = false;
            // 
            // txtStudentNo
            // 
            this.txtStudentNo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtStudentNo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.txtStudentNo.BorderRadius = 10;
            this.txtStudentNo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtStudentNo.DefaultText = "";
            this.txtStudentNo.FillColor = System.Drawing.Color.White;
            this.txtStudentNo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.txtStudentNo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStudentNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtStudentNo.Location = new System.Drawing.Point(24, 160);
            this.txtStudentNo.Name = "txtStudentNo";
            this.txtStudentNo.SelectedText = "";
            this.txtStudentNo.Size = new System.Drawing.Size(300, 42);
            this.txtStudentNo.TabIndex = 4;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblEmail.Location = new System.Drawing.Point(24, 212);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(100, 19);
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "Student email";
            this.lblEmail.UseMnemonic = false;
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.txtEmail.BorderRadius = 10;
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.DefaultText = "";
            this.txtEmail.FillColor = System.Drawing.Color.White;
            this.txtEmail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtEmail.Location = new System.Drawing.Point(24, 236);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.SelectedText = "";
            this.txtEmail.Size = new System.Drawing.Size(300, 42);
            this.txtEmail.TabIndex = 6;
            // 
            // cardAcademic
            // 
            this.cardAcademic.BackColor = System.Drawing.Color.White;
            this.cardAcademic.Location = new System.Drawing.Point(0, 0);
            this.cardAcademic.Name = "cardAcademic";
            this.cardAcademic.Size = new System.Drawing.Size(360, 220);
            this.cardAcademic.TabIndex = 13;
            this.cardAcademic.Controls.Add(this.lblAcademicTitle);
            this.cardAcademic.Controls.Add(this.lblDepartment);
            this.cardAcademic.Controls.Add(this.cmbDepartment);
            this.cardAcademic.Controls.Add(this.lblYear);
            this.cardAcademic.Controls.Add(this.cmbYear);
            // 
            // lblAcademicTitle
            // 
            this.lblAcademicTitle.AutoSize = true;
            this.lblAcademicTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAcademicTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAcademicTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblAcademicTitle.Location = new System.Drawing.Point(24, 22);
            this.lblAcademicTitle.Name = "lblAcademicTitle";
            this.lblAcademicTitle.Size = new System.Drawing.Size(100, 19);
            this.lblAcademicTitle.TabIndex = 8;
            this.lblAcademicTitle.Text = "Academic information";
            this.lblAcademicTitle.UseMnemonic = false;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.BackColor = System.Drawing.Color.Transparent;
            this.lblDepartment.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDepartment.Location = new System.Drawing.Point(24, 60);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(100, 19);
            this.lblDepartment.TabIndex = 9;
            this.lblDepartment.Text = "Faculty / department";
            this.lblDepartment.UseMnemonic = false;
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbDepartment.BackColor = System.Drawing.Color.White;
            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDepartment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDepartment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cmbDepartment.FormattingEnabled = true;
            this.cmbDepartment.Location = new System.Drawing.Point(24, 84);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(300, 25);
            this.cmbDepartment.TabIndex = 10;
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.BackColor = System.Drawing.Color.Transparent;
            this.lblYear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblYear.Location = new System.Drawing.Point(24, 136);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(100, 19);
            this.lblYear.TabIndex = 11;
            this.lblYear.Text = "Year";
            this.lblYear.UseMnemonic = false;
            // 
            // cmbYear
            // 
            this.cmbYear.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbYear.BackColor = System.Drawing.Color.White;
            this.cmbYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbYear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cmbYear.FormattingEnabled = true;
            this.cmbYear.Location = new System.Drawing.Point(24, 160);
            this.cmbYear.Name = "cmbYear";
            this.cmbYear.Size = new System.Drawing.Size(300, 25);
            this.cmbYear.TabIndex = 12;
            // 
            // cardInterests
            // 
            this.cardInterests.BackColor = System.Drawing.Color.White;
            this.cardInterests.Location = new System.Drawing.Point(0, 0);
            this.cardInterests.Name = "cardInterests";
            this.cardInterests.Size = new System.Drawing.Size(360, 276);
            this.cardInterests.TabIndex = 22;
            this.cardInterests.Controls.Add(this.lblInterestsTitle);
            this.cardInterests.Controls.Add(this.chkInterest1);
            this.cardInterests.Controls.Add(this.chkInterest2);
            this.cardInterests.Controls.Add(this.chkInterest3);
            this.cardInterests.Controls.Add(this.chkInterest4);
            this.cardInterests.Controls.Add(this.chkInterest5);
            this.cardInterests.Controls.Add(this.chkInterest6);
            this.cardInterests.Controls.Add(this.chkInterest7);
            // 
            // lblInterestsTitle
            // 
            this.lblInterestsTitle.AutoSize = true;
            this.lblInterestsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblInterestsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInterestsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblInterestsTitle.Location = new System.Drawing.Point(24, 22);
            this.lblInterestsTitle.Name = "lblInterestsTitle";
            this.lblInterestsTitle.Size = new System.Drawing.Size(100, 19);
            this.lblInterestsTitle.TabIndex = 14;
            this.lblInterestsTitle.Text = "Areas of interest";
            this.lblInterestsTitle.UseMnemonic = false;
            // 
            // chkInterest1
            // 
            this.chkInterest1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.chkInterest1.AutoSize = false;
            this.chkInterest1.BackColor = System.Drawing.Color.White;
            this.chkInterest1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkInterest1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInterest1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkInterest1.Location = new System.Drawing.Point(24, 60);
            this.chkInterest1.Name = "chkInterest1";
            this.chkInterest1.Size = new System.Drawing.Size(300, 28);
            this.chkInterest1.TabIndex = 15;
            this.chkInterest1.Text = "Programming";
            this.chkInterest1.UseVisualStyleBackColor = false;
            // 
            // chkInterest2
            // 
            this.chkInterest2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.chkInterest2.AutoSize = false;
            this.chkInterest2.BackColor = System.Drawing.Color.White;
            this.chkInterest2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkInterest2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInterest2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkInterest2.Location = new System.Drawing.Point(24, 90);
            this.chkInterest2.Name = "chkInterest2";
            this.chkInterest2.Size = new System.Drawing.Size(300, 28);
            this.chkInterest2.TabIndex = 16;
            this.chkInterest2.Text = "Mathematics";
            this.chkInterest2.UseVisualStyleBackColor = false;
            // 
            // chkInterest3
            // 
            this.chkInterest3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.chkInterest3.AutoSize = false;
            this.chkInterest3.BackColor = System.Drawing.Color.White;
            this.chkInterest3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkInterest3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInterest3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkInterest3.Location = new System.Drawing.Point(24, 120);
            this.chkInterest3.Name = "chkInterest3";
            this.chkInterest3.Size = new System.Drawing.Size(300, 28);
            this.chkInterest3.TabIndex = 17;
            this.chkInterest3.Text = "Electronics";
            this.chkInterest3.UseVisualStyleBackColor = false;
            // 
            // chkInterest4
            // 
            this.chkInterest4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.chkInterest4.AutoSize = false;
            this.chkInterest4.BackColor = System.Drawing.Color.White;
            this.chkInterest4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkInterest4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInterest4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkInterest4.Location = new System.Drawing.Point(24, 150);
            this.chkInterest4.Name = "chkInterest4";
            this.chkInterest4.Size = new System.Drawing.Size(300, 28);
            this.chkInterest4.TabIndex = 18;
            this.chkInterest4.Text = "Sports";
            this.chkInterest4.UseVisualStyleBackColor = false;
            // 
            // chkInterest5
            // 
            this.chkInterest5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.chkInterest5.AutoSize = false;
            this.chkInterest5.BackColor = System.Drawing.Color.White;
            this.chkInterest5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkInterest5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInterest5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkInterest5.Location = new System.Drawing.Point(24, 180);
            this.chkInterest5.Name = "chkInterest5";
            this.chkInterest5.Size = new System.Drawing.Size(300, 28);
            this.chkInterest5.TabIndex = 19;
            this.chkInterest5.Text = "Arts and culture";
            this.chkInterest5.UseVisualStyleBackColor = false;
            // 
            // chkInterest6
            // 
            this.chkInterest6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.chkInterest6.AutoSize = false;
            this.chkInterest6.BackColor = System.Drawing.Color.White;
            this.chkInterest6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkInterest6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInterest6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkInterest6.Location = new System.Drawing.Point(24, 210);
            this.chkInterest6.Name = "chkInterest6";
            this.chkInterest6.Size = new System.Drawing.Size(300, 28);
            this.chkInterest6.TabIndex = 20;
            this.chkInterest6.Text = "Internships and careers";
            this.chkInterest6.UseVisualStyleBackColor = false;
            // 
            // chkInterest7
            // 
            this.chkInterest7.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.chkInterest7.AutoSize = false;
            this.chkInterest7.BackColor = System.Drawing.Color.White;
            this.chkInterest7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkInterest7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInterest7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkInterest7.Location = new System.Drawing.Point(24, 240);
            this.chkInterest7.Name = "chkInterest7";
            this.chkInterest7.Size = new System.Drawing.Size(300, 28);
            this.chkInterest7.TabIndex = 21;
            this.chkInterest7.Text = "Student events";
            this.chkInterest7.UseVisualStyleBackColor = false;
            // 
            // cardNewPosts
            // 
            this.cardNewPosts.BackColor = System.Drawing.Color.White;
            this.cardNewPosts.Location = new System.Drawing.Point(0, 0);
            this.cardNewPosts.Name = "cardNewPosts";
            this.cardNewPosts.Size = new System.Drawing.Size(360, 190);
            this.cardNewPosts.TabIndex = 27;
            this.cardNewPosts.Controls.Add(this.lblNewPostsTitle);
            this.cardNewPosts.Controls.Add(this.rdoNewPostsOff);
            this.cardNewPosts.Controls.Add(this.rdoNewPostsAll);
            this.cardNewPosts.Controls.Add(this.rdoNewPostsDepartment);
            // 
            // lblNewPostsTitle
            // 
            this.lblNewPostsTitle.AutoSize = true;
            this.lblNewPostsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblNewPostsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewPostsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblNewPostsTitle.Location = new System.Drawing.Point(24, 22);
            this.lblNewPostsTitle.Name = "lblNewPostsTitle";
            this.lblNewPostsTitle.Size = new System.Drawing.Size(100, 19);
            this.lblNewPostsTitle.TabIndex = 23;
            this.lblNewPostsTitle.Text = "New posts";
            this.lblNewPostsTitle.UseMnemonic = false;
            // 
            // rdoNewPostsOff
            // 
            this.rdoNewPostsOff.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.rdoNewPostsOff.AutoSize = false;
            this.rdoNewPostsOff.BackColor = System.Drawing.Color.White;
            this.rdoNewPostsOff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoNewPostsOff.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoNewPostsOff.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.rdoNewPostsOff.Location = new System.Drawing.Point(24, 60);
            this.rdoNewPostsOff.Name = "rdoNewPostsOff";
            this.rdoNewPostsOff.Size = new System.Drawing.Size(300, 28);
            this.rdoNewPostsOff.TabIndex = 24;
            this.rdoNewPostsOff.Text = "Don't notify me";
            this.rdoNewPostsOff.UseVisualStyleBackColor = false;
            // 
            // rdoNewPostsAll
            // 
            this.rdoNewPostsAll.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.rdoNewPostsAll.AutoSize = false;
            this.rdoNewPostsAll.BackColor = System.Drawing.Color.White;
            this.rdoNewPostsAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoNewPostsAll.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoNewPostsAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.rdoNewPostsAll.Location = new System.Drawing.Point(24, 94);
            this.rdoNewPostsAll.Name = "rdoNewPostsAll";
            this.rdoNewPostsAll.Size = new System.Drawing.Size(300, 28);
            this.rdoNewPostsAll.TabIndex = 25;
            this.rdoNewPostsAll.Text = "Notify me about all new posts";
            this.rdoNewPostsAll.UseVisualStyleBackColor = false;
            // 
            // rdoNewPostsDepartment
            // 
            this.rdoNewPostsDepartment.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.rdoNewPostsDepartment.AutoSize = false;
            this.rdoNewPostsDepartment.BackColor = System.Drawing.Color.White;
            this.rdoNewPostsDepartment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoNewPostsDepartment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoNewPostsDepartment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.rdoNewPostsDepartment.Location = new System.Drawing.Point(24, 128);
            this.rdoNewPostsDepartment.Name = "rdoNewPostsDepartment";
            this.rdoNewPostsDepartment.Size = new System.Drawing.Size(300, 28);
            this.rdoNewPostsDepartment.TabIndex = 26;
            this.rdoNewPostsDepartment.Text = "Only posts from my department";
            this.rdoNewPostsDepartment.UseVisualStyleBackColor = false;
            // 
            // cardOther
            // 
            this.cardOther.BackColor = System.Drawing.Color.White;
            this.cardOther.Location = new System.Drawing.Point(0, 0);
            this.cardOther.Name = "cardOther";
            this.cardOther.Size = new System.Drawing.Size(360, 200);
            this.cardOther.TabIndex = 33;
            this.cardOther.Controls.Add(this.lblOtherTitle);
            this.cardOther.Controls.Add(this.chkNotifyReplies);
            this.cardOther.Controls.Add(this.chkNotifyClasses);
            this.cardOther.Controls.Add(this.chkNotifyEvents);
            this.cardOther.Controls.Add(this.chkNotifyCafeteria);
            // 
            // lblOtherTitle
            // 
            this.lblOtherTitle.AutoSize = true;
            this.lblOtherTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblOtherTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOtherTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblOtherTitle.Location = new System.Drawing.Point(24, 22);
            this.lblOtherTitle.Name = "lblOtherTitle";
            this.lblOtherTitle.Size = new System.Drawing.Size(100, 19);
            this.lblOtherTitle.TabIndex = 28;
            this.lblOtherTitle.Text = "Other notifications";
            this.lblOtherTitle.UseMnemonic = false;
            // 
            // chkNotifyReplies
            // 
            this.chkNotifyReplies.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.chkNotifyReplies.AutoSize = false;
            this.chkNotifyReplies.BackColor = System.Drawing.Color.White;
            this.chkNotifyReplies.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkNotifyReplies.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkNotifyReplies.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkNotifyReplies.Location = new System.Drawing.Point(24, 60);
            this.chkNotifyReplies.Name = "chkNotifyReplies";
            this.chkNotifyReplies.Size = new System.Drawing.Size(300, 28);
            this.chkNotifyReplies.TabIndex = 29;
            this.chkNotifyReplies.Text = "New replies to my questions";
            this.chkNotifyReplies.UseVisualStyleBackColor = false;
            // 
            // chkNotifyClasses
            // 
            this.chkNotifyClasses.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.chkNotifyClasses.AutoSize = false;
            this.chkNotifyClasses.BackColor = System.Drawing.Color.White;
            this.chkNotifyClasses.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkNotifyClasses.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkNotifyClasses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkNotifyClasses.Location = new System.Drawing.Point(24, 94);
            this.chkNotifyClasses.Name = "chkNotifyClasses";
            this.chkNotifyClasses.Size = new System.Drawing.Size(300, 28);
            this.chkNotifyClasses.TabIndex = 30;
            this.chkNotifyClasses.Text = "Class reminders";
            this.chkNotifyClasses.UseVisualStyleBackColor = false;
            // 
            // chkNotifyEvents
            // 
            this.chkNotifyEvents.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.chkNotifyEvents.AutoSize = false;
            this.chkNotifyEvents.BackColor = System.Drawing.Color.White;
            this.chkNotifyEvents.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkNotifyEvents.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkNotifyEvents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkNotifyEvents.Location = new System.Drawing.Point(24, 128);
            this.chkNotifyEvents.Name = "chkNotifyEvents";
            this.chkNotifyEvents.Size = new System.Drawing.Size(300, 28);
            this.chkNotifyEvents.TabIndex = 31;
            this.chkNotifyEvents.Text = "Event announcements";
            this.chkNotifyEvents.UseVisualStyleBackColor = false;
            // 
            // chkNotifyCafeteria
            // 
            this.chkNotifyCafeteria.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.chkNotifyCafeteria.AutoSize = false;
            this.chkNotifyCafeteria.BackColor = System.Drawing.Color.White;
            this.chkNotifyCafeteria.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkNotifyCafeteria.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkNotifyCafeteria.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkNotifyCafeteria.Location = new System.Drawing.Point(24, 162);
            this.chkNotifyCafeteria.Name = "chkNotifyCafeteria";
            this.chkNotifyCafeteria.Size = new System.Drawing.Size(300, 28);
            this.chkNotifyCafeteria.TabIndex = 32;
            this.chkNotifyCafeteria.Text = "Cafeteria menu updates";
            this.chkNotifyCafeteria.UseVisualStyleBackColor = false;
            // 
            // cardPrivacy
            // 
            this.cardPrivacy.BackColor = System.Drawing.Color.White;
            this.cardPrivacy.Location = new System.Drawing.Point(0, 0);
            this.cardPrivacy.Name = "cardPrivacy";
            this.cardPrivacy.Size = new System.Drawing.Size(360, 150);
            this.cardPrivacy.TabIndex = 37;
            this.cardPrivacy.Controls.Add(this.lblPrivacyTitle);
            this.cardPrivacy.Controls.Add(this.chkShowProfile);
            this.cardPrivacy.Controls.Add(this.lblPrivacyNote);
            // 
            // lblPrivacyTitle
            // 
            this.lblPrivacyTitle.AutoSize = true;
            this.lblPrivacyTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPrivacyTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrivacyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblPrivacyTitle.Location = new System.Drawing.Point(24, 22);
            this.lblPrivacyTitle.Name = "lblPrivacyTitle";
            this.lblPrivacyTitle.Size = new System.Drawing.Size(100, 19);
            this.lblPrivacyTitle.TabIndex = 34;
            this.lblPrivacyTitle.Text = "Privacy";
            this.lblPrivacyTitle.UseMnemonic = false;
            // 
            // chkShowProfile
            // 
            this.chkShowProfile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.chkShowProfile.AutoSize = false;
            this.chkShowProfile.BackColor = System.Drawing.Color.White;
            this.chkShowProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkShowProfile.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkShowProfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkShowProfile.Location = new System.Drawing.Point(24, 60);
            this.chkShowProfile.Name = "chkShowProfile";
            this.chkShowProfile.Size = new System.Drawing.Size(300, 28);
            this.chkShowProfile.TabIndex = 35;
            this.chkShowProfile.Text = "Show my profile to other students";
            this.chkShowProfile.UseVisualStyleBackColor = false;
            // 
            // lblPrivacyNote
            // 
            this.lblPrivacyNote.AutoSize = true;
            this.lblPrivacyNote.BackColor = System.Drawing.Color.Transparent;
            this.lblPrivacyNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrivacyNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblPrivacyNote.Location = new System.Drawing.Point(24, 98);
            this.lblPrivacyNote.Name = "lblPrivacyNote";
            this.lblPrivacyNote.Size = new System.Drawing.Size(100, 19);
            this.lblPrivacyNote.TabIndex = 36;
            this.lblPrivacyNote.Text = "Your name appears on your posts and replies.";
            this.lblPrivacyNote.UseMnemonic = false;
            // 
            // cardAccount
            // 
            this.cardAccount.BackColor = System.Drawing.Color.White;
            this.cardAccount.Location = new System.Drawing.Point(0, 0);
            this.cardAccount.Name = "cardAccount";
            this.cardAccount.Size = new System.Drawing.Size(360, 210);
            this.cardAccount.TabIndex = 42;
            this.cardAccount.Controls.Add(this.lblAccountTitle);
            this.cardAccount.Controls.Add(this.lblSignedIn);
            this.cardAccount.Controls.Add(this.btnChangePassword);
            this.cardAccount.Controls.Add(this.btnSignOut);
            // 
            // lblAccountTitle
            // 
            this.lblAccountTitle.AutoSize = true;
            this.lblAccountTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAccountTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblAccountTitle.Location = new System.Drawing.Point(24, 22);
            this.lblAccountTitle.Name = "lblAccountTitle";
            this.lblAccountTitle.Size = new System.Drawing.Size(100, 19);
            this.lblAccountTitle.TabIndex = 38;
            this.lblAccountTitle.Text = "Account";
            this.lblAccountTitle.UseMnemonic = false;
            // 
            // lblSignedIn
            // 
            this.lblSignedIn.AutoSize = false;
            this.lblSignedIn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSignedIn.BackColor = System.Drawing.Color.Transparent;
            this.lblSignedIn.AutoEllipsis = true;
            this.lblSignedIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSignedIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSignedIn.Location = new System.Drawing.Point(24, 62);
            this.lblSignedIn.Name = "lblSignedIn";
            this.lblSignedIn.Size = new System.Drawing.Size(300, 18);
            this.lblSignedIn.TabIndex = 39;
            this.lblSignedIn.Text = "Signed in as";
            this.lblSignedIn.UseMnemonic = false;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChangePassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnChangePassword.BorderRadius = 10;
            this.btnChangePassword.BorderThickness = 1;
            this.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePassword.FillColor = System.Drawing.Color.White;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangePassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnChangePassword.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.btnChangePassword.Location = new System.Drawing.Point(24, 92);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(300, 40);
            this.btnChangePassword.TabIndex = 40;
            this.btnChangePassword.Text = "Change password";
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // btnSignOut
            // 
            this.btnSignOut.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSignOut.BorderRadius = 10;
            this.btnSignOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignOut.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnSignOut.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignOut.ForeColor = System.Drawing.Color.White;
            this.btnSignOut.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnSignOut.Location = new System.Drawing.Point(24, 146);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(300, 40);
            this.btnSignOut.TabIndex = 41;
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Size = new System.Drawing.Size(1000, 100);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.TabIndex = 47;
            this.panelHeader.Controls.Add(this.btnSave);
            this.panelHeader.Controls.Add(this.lblSubtitle);
            this.panelHeader.Controls.Add(this.lblTitle);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BorderRadius = 10;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnSave.Location = new System.Drawing.Point(806, 28);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(170, 44);
            this.btnSave.TabIndex = 44;
            this.btnSave.Text = "Save changes";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(26, 62);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(100, 19);
            this.lblSubtitle.TabIndex = 45;
            this.lblSubtitle.Text = "Your student profile, interests and notifications.";
            this.lblSubtitle.UseMnemonic = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(100, 19);
            this.lblTitle.TabIndex = 46;
            this.lblTitle.Text = "Settings";
            this.lblTitle.UseMnemonic = false;
            // 
            // SettingsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Name = "SettingsPage";
            this.Size = new System.Drawing.Size(1000, 600);
            this.Load += new System.EventHandler(this.SettingsPage_Load);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.panelHeader);
            this.panelHeader.ResumeLayout(false);
            this.cardAccount.ResumeLayout(false);
            this.cardPrivacy.ResumeLayout(false);
            this.cardOther.ResumeLayout(false);
            this.cardNewPosts.ResumeLayout(false);
            this.cardInterests.ResumeLayout(false);
            this.cardAcademic.ResumeLayout(false);
            this.cardProfile.ResumeLayout(false);
            this.grid.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Kampus.ResponsiveGrid grid;
        private Kampus.CardPanel cardProfile;
        private System.Windows.Forms.Label lblProfileTitle;
        private System.Windows.Forms.Label lblName;
        private Guna.UI2.WinForms.Guna2TextBox txtName;
        private System.Windows.Forms.Label lblStudentNo;
        private Guna.UI2.WinForms.Guna2TextBox txtStudentNo;
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private Kampus.CardPanel cardAcademic;
        private System.Windows.Forms.Label lblAcademicTitle;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.ComboBox cmbYear;
        private Kampus.CardPanel cardInterests;
        private System.Windows.Forms.Label lblInterestsTitle;
        private System.Windows.Forms.CheckBox chkInterest1;
        private System.Windows.Forms.CheckBox chkInterest2;
        private System.Windows.Forms.CheckBox chkInterest3;
        private System.Windows.Forms.CheckBox chkInterest4;
        private System.Windows.Forms.CheckBox chkInterest5;
        private System.Windows.Forms.CheckBox chkInterest6;
        private System.Windows.Forms.CheckBox chkInterest7;
        private Kampus.CardPanel cardNewPosts;
        private System.Windows.Forms.Label lblNewPostsTitle;
        private System.Windows.Forms.RadioButton rdoNewPostsOff;
        private System.Windows.Forms.RadioButton rdoNewPostsAll;
        private System.Windows.Forms.RadioButton rdoNewPostsDepartment;
        private Kampus.CardPanel cardOther;
        private System.Windows.Forms.Label lblOtherTitle;
        private System.Windows.Forms.CheckBox chkNotifyReplies;
        private System.Windows.Forms.CheckBox chkNotifyClasses;
        private System.Windows.Forms.CheckBox chkNotifyEvents;
        private System.Windows.Forms.CheckBox chkNotifyCafeteria;
        private Kampus.CardPanel cardPrivacy;
        private System.Windows.Forms.Label lblPrivacyTitle;
        private System.Windows.Forms.CheckBox chkShowProfile;
        private System.Windows.Forms.Label lblPrivacyNote;
        private Kampus.CardPanel cardAccount;
        private System.Windows.Forms.Label lblAccountTitle;
        private System.Windows.Forms.Label lblSignedIn;
        private Guna.UI2.WinForms.Guna2Button btnChangePassword;
        private Guna.UI2.WinForms.Guna2Button btnSignOut;
        private System.Windows.Forms.Panel panelHeader;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
    }
}
