namespace Kampus
{
    partial class ProfilePage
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
            this.cardHero = new Kampus.CardPanel();
            this.btnAvatar = new Guna.UI2.WinForms.Guna2Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblLine = new System.Windows.Forms.Label();
            this.btnEdit = new Guna.UI2.WinForms.Guna2Button();
            this.cardStudent = new Kampus.CardPanel();
            this.lblStudentTitle = new System.Windows.Forms.Label();
            this.lblNumberCaption = new System.Windows.Forms.Label();
            this.lblNumber = new System.Windows.Forms.Label();
            this.lblEmailCaption = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblDepartmentCaption = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.lblYearCaption = new System.Windows.Forms.Label();
            this.lblYear = new System.Windows.Forms.Label();
            this.cardInterests = new Kampus.CardPanel();
            this.lblInterestsTitle = new System.Windows.Forms.Label();
            this.lblAreasCaption = new System.Windows.Forms.Label();
            this.lblAreas = new System.Windows.Forms.Label();
            this.lblNewPostsCaption = new System.Windows.Forms.Label();
            this.lblNewPosts = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grid.SuspendLayout();
            this.cardHero.SuspendLayout();
            this.cardStudent.SuspendLayout();
            this.cardInterests.SuspendLayout();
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
            this.grid.TabIndex = 21;
            this.grid.Controls.Add(this.cardHero);
            this.grid.Controls.Add(this.cardStudent);
            this.grid.Controls.Add(this.cardInterests);
            // 
            // cardHero
            // 
            this.cardHero.BackColor = System.Drawing.Color.White;
            this.cardHero.Location = new System.Drawing.Point(0, 0);
            this.cardHero.Name = "cardHero";
            this.cardHero.Size = new System.Drawing.Size(952, 132);
            this.cardHero.TabIndex = 4;
            this.cardHero.Tag = "wide";
            this.cardHero.Controls.Add(this.btnAvatar);
            this.cardHero.Controls.Add(this.lblName);
            this.cardHero.Controls.Add(this.lblLine);
            this.cardHero.Controls.Add(this.btnEdit);
            // 
            // btnAvatar
            // 
            this.btnAvatar.BorderRadius = 42;
            this.btnAvatar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAvatar.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAvatar.ForeColor = System.Drawing.Color.White;
            this.btnAvatar.Location = new System.Drawing.Point(24, 24);
            this.btnAvatar.Name = "btnAvatar";
            this.btnAvatar.Size = new System.Drawing.Size(84, 84);
            this.btnAvatar.TabIndex = 0;
            this.btnAvatar.Text = "S";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblName.Location = new System.Drawing.Point(130, 30);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(100, 19);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Student Name";
            this.lblName.UseMnemonic = false;
            // 
            // lblLine
            // 
            this.lblLine.AutoSize = true;
            this.lblLine.BackColor = System.Drawing.Color.Transparent;
            this.lblLine.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblLine.Location = new System.Drawing.Point(130, 68);
            this.lblLine.Name = "lblLine";
            this.lblLine.Size = new System.Drawing.Size(100, 19);
            this.lblLine.TabIndex = 2;
            this.lblLine.Text = "Student account";
            this.lblLine.UseMnemonic = false;
            // 
            // btnEdit
            // 
            this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEdit.BorderRadius = 10;
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnEdit.Location = new System.Drawing.Point(778, 44);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(150, 44);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "Edit profile";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // cardStudent
            // 
            this.cardStudent.BackColor = System.Drawing.Color.White;
            this.cardStudent.Location = new System.Drawing.Point(0, 0);
            this.cardStudent.Name = "cardStudent";
            this.cardStudent.Size = new System.Drawing.Size(360, 290);
            this.cardStudent.TabIndex = 14;
            this.cardStudent.Controls.Add(this.lblStudentTitle);
            this.cardStudent.Controls.Add(this.lblNumberCaption);
            this.cardStudent.Controls.Add(this.lblNumber);
            this.cardStudent.Controls.Add(this.lblEmailCaption);
            this.cardStudent.Controls.Add(this.lblEmail);
            this.cardStudent.Controls.Add(this.lblDepartmentCaption);
            this.cardStudent.Controls.Add(this.lblDepartment);
            this.cardStudent.Controls.Add(this.lblYearCaption);
            this.cardStudent.Controls.Add(this.lblYear);
            // 
            // lblStudentTitle
            // 
            this.lblStudentTitle.AutoSize = true;
            this.lblStudentTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblStudentTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblStudentTitle.Location = new System.Drawing.Point(24, 22);
            this.lblStudentTitle.Name = "lblStudentTitle";
            this.lblStudentTitle.Size = new System.Drawing.Size(100, 19);
            this.lblStudentTitle.TabIndex = 5;
            this.lblStudentTitle.Text = "Student information";
            this.lblStudentTitle.UseMnemonic = false;
            // 
            // lblNumberCaption
            // 
            this.lblNumberCaption.AutoSize = true;
            this.lblNumberCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblNumberCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumberCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNumberCaption.Location = new System.Drawing.Point(24, 62);
            this.lblNumberCaption.Name = "lblNumberCaption";
            this.lblNumberCaption.Size = new System.Drawing.Size(100, 19);
            this.lblNumberCaption.TabIndex = 6;
            this.lblNumberCaption.Text = "Student number";
            this.lblNumberCaption.UseMnemonic = false;
            // 
            // lblNumber
            // 
            this.lblNumber.AutoSize = false;
            this.lblNumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNumber.BackColor = System.Drawing.Color.Transparent;
            this.lblNumber.AutoEllipsis = true;
            this.lblNumber.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblNumber.Location = new System.Drawing.Point(24, 84);
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.Size = new System.Drawing.Size(300, 26);
            this.lblNumber.TabIndex = 7;
            this.lblNumber.Text = "-";
            this.lblNumber.UseMnemonic = false;
            // 
            // lblEmailCaption
            // 
            this.lblEmailCaption.AutoSize = true;
            this.lblEmailCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblEmailCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblEmailCaption.Location = new System.Drawing.Point(24, 118);
            this.lblEmailCaption.Name = "lblEmailCaption";
            this.lblEmailCaption.Size = new System.Drawing.Size(100, 19);
            this.lblEmailCaption.TabIndex = 8;
            this.lblEmailCaption.Text = "Email";
            this.lblEmailCaption.UseMnemonic = false;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = false;
            this.lblEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.AutoEllipsis = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblEmail.Location = new System.Drawing.Point(24, 140);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(300, 26);
            this.lblEmail.TabIndex = 9;
            this.lblEmail.Text = "-";
            this.lblEmail.UseMnemonic = false;
            // 
            // lblDepartmentCaption
            // 
            this.lblDepartmentCaption.AutoSize = true;
            this.lblDepartmentCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblDepartmentCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartmentCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDepartmentCaption.Location = new System.Drawing.Point(24, 174);
            this.lblDepartmentCaption.Name = "lblDepartmentCaption";
            this.lblDepartmentCaption.Size = new System.Drawing.Size(100, 19);
            this.lblDepartmentCaption.TabIndex = 10;
            this.lblDepartmentCaption.Text = "Department";
            this.lblDepartmentCaption.UseMnemonic = false;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = false;
            this.lblDepartment.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDepartment.BackColor = System.Drawing.Color.Transparent;
            this.lblDepartment.AutoEllipsis = true;
            this.lblDepartment.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDepartment.Location = new System.Drawing.Point(24, 196);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(300, 26);
            this.lblDepartment.TabIndex = 11;
            this.lblDepartment.Text = "-";
            this.lblDepartment.UseMnemonic = false;
            // 
            // lblYearCaption
            // 
            this.lblYearCaption.AutoSize = true;
            this.lblYearCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblYearCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYearCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblYearCaption.Location = new System.Drawing.Point(24, 230);
            this.lblYearCaption.Name = "lblYearCaption";
            this.lblYearCaption.Size = new System.Drawing.Size(100, 19);
            this.lblYearCaption.TabIndex = 12;
            this.lblYearCaption.Text = "Year";
            this.lblYearCaption.UseMnemonic = false;
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = false;
            this.lblYear.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblYear.BackColor = System.Drawing.Color.Transparent;
            this.lblYear.AutoEllipsis = true;
            this.lblYear.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblYear.Location = new System.Drawing.Point(24, 252);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(300, 26);
            this.lblYear.TabIndex = 13;
            this.lblYear.Text = "-";
            this.lblYear.UseMnemonic = false;
            // 
            // cardInterests
            // 
            this.cardInterests.BackColor = System.Drawing.Color.White;
            this.cardInterests.Location = new System.Drawing.Point(0, 0);
            this.cardInterests.Name = "cardInterests";
            this.cardInterests.Size = new System.Drawing.Size(360, 210);
            this.cardInterests.TabIndex = 20;
            this.cardInterests.Controls.Add(this.lblInterestsTitle);
            this.cardInterests.Controls.Add(this.lblAreasCaption);
            this.cardInterests.Controls.Add(this.lblAreas);
            this.cardInterests.Controls.Add(this.lblNewPostsCaption);
            this.cardInterests.Controls.Add(this.lblNewPosts);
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
            this.lblInterestsTitle.TabIndex = 15;
            this.lblInterestsTitle.Text = "Interests and notifications";
            this.lblInterestsTitle.UseMnemonic = false;
            // 
            // lblAreasCaption
            // 
            this.lblAreasCaption.AutoSize = true;
            this.lblAreasCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblAreasCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAreasCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAreasCaption.Location = new System.Drawing.Point(24, 62);
            this.lblAreasCaption.Name = "lblAreasCaption";
            this.lblAreasCaption.Size = new System.Drawing.Size(100, 19);
            this.lblAreasCaption.TabIndex = 16;
            this.lblAreasCaption.Text = "Areas of interest";
            this.lblAreasCaption.UseMnemonic = false;
            // 
            // lblAreas
            // 
            this.lblAreas.AutoSize = false;
            this.lblAreas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAreas.BackColor = System.Drawing.Color.Transparent;
            this.lblAreas.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAreas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblAreas.Location = new System.Drawing.Point(24, 84);
            this.lblAreas.Name = "lblAreas";
            this.lblAreas.Size = new System.Drawing.Size(300, 56);
            this.lblAreas.TabIndex = 17;
            this.lblAreas.Text = "-";
            this.lblAreas.UseMnemonic = false;
            // 
            // lblNewPostsCaption
            // 
            this.lblNewPostsCaption.AutoSize = true;
            this.lblNewPostsCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblNewPostsCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewPostsCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNewPostsCaption.Location = new System.Drawing.Point(24, 150);
            this.lblNewPostsCaption.Name = "lblNewPostsCaption";
            this.lblNewPostsCaption.Size = new System.Drawing.Size(100, 19);
            this.lblNewPostsCaption.TabIndex = 18;
            this.lblNewPostsCaption.Text = "New posts";
            this.lblNewPostsCaption.UseMnemonic = false;
            // 
            // lblNewPosts
            // 
            this.lblNewPosts.AutoSize = false;
            this.lblNewPosts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNewPosts.BackColor = System.Drawing.Color.Transparent;
            this.lblNewPosts.AutoEllipsis = true;
            this.lblNewPosts.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewPosts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblNewPosts.Location = new System.Drawing.Point(24, 172);
            this.lblNewPosts.Name = "lblNewPosts";
            this.lblNewPosts.Size = new System.Drawing.Size(300, 26);
            this.lblNewPosts.TabIndex = 19;
            this.lblNewPosts.Text = "-";
            this.lblNewPosts.UseMnemonic = false;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Size = new System.Drawing.Size(1000, 100);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.TabIndex = 24;
            this.panelHeader.Controls.Add(this.lblSubtitle);
            this.panelHeader.Controls.Add(this.lblTitle);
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
            this.lblSubtitle.TabIndex = 22;
            this.lblSubtitle.Text = "Your student information and preferences.";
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
            this.lblTitle.TabIndex = 23;
            this.lblTitle.Text = "My profile";
            this.lblTitle.UseMnemonic = false;
            // 
            // ProfilePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Name = "ProfilePage";
            this.Size = new System.Drawing.Size(1000, 600);
            this.Load += new System.EventHandler(this.ProfilePage_Load);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.panelHeader);
            this.panelHeader.ResumeLayout(false);
            this.cardInterests.ResumeLayout(false);
            this.cardStudent.ResumeLayout(false);
            this.cardHero.ResumeLayout(false);
            this.grid.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Kampus.ResponsiveGrid grid;
        private Kampus.CardPanel cardHero;
        private Guna.UI2.WinForms.Guna2Button btnAvatar;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblLine;
        private Guna.UI2.WinForms.Guna2Button btnEdit;
        private Kampus.CardPanel cardStudent;
        private System.Windows.Forms.Label lblStudentTitle;
        private System.Windows.Forms.Label lblNumberCaption;
        private System.Windows.Forms.Label lblNumber;
        private System.Windows.Forms.Label lblEmailCaption;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblDepartmentCaption;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblYearCaption;
        private System.Windows.Forms.Label lblYear;
        private Kampus.CardPanel cardInterests;
        private System.Windows.Forms.Label lblInterestsTitle;
        private System.Windows.Forms.Label lblAreasCaption;
        private System.Windows.Forms.Label lblAreas;
        private System.Windows.Forms.Label lblNewPostsCaption;
        private System.Windows.Forms.Label lblNewPosts;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
    }
}
