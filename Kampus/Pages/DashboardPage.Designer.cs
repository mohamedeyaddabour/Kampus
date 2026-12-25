namespace Kampus
{
    partial class DashboardPage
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
            this.cardClasses = new Kampus.CardPanel();
            this.panelAccentClasses = new System.Windows.Forms.Panel();
            this.lblClassesTitle = new System.Windows.Forms.Label();
            this.lblClassesValue = new System.Windows.Forms.Label();
            this.lblClassesNote = new System.Windows.Forms.Label();
            this.cardQuestions = new Kampus.CardPanel();
            this.panelAccentQuestions = new System.Windows.Forms.Panel();
            this.lblQuestionsTitle = new System.Windows.Forms.Label();
            this.lblQuestionsValue = new System.Windows.Forms.Label();
            this.lblQuestionsNote = new System.Windows.Forms.Label();
            this.cardEvents = new Kampus.CardPanel();
            this.panelAccentEvents = new System.Windows.Forms.Panel();
            this.lblEventsTitle = new System.Windows.Forms.Label();
            this.lblEventsValue = new System.Windows.Forms.Label();
            this.lblEventsNote = new System.Windows.Forms.Label();
            this.cardCafeteria = new Kampus.CardPanel();
            this.panelAccentCafeteria = new System.Windows.Forms.Panel();
            this.lblCafeteriaTitle = new System.Windows.Forms.Label();
            this.lblCafeteriaValue = new System.Windows.Forms.Label();
            this.lblCafeteriaNote = new System.Windows.Forms.Label();
            this.cardActivity = new Kampus.CardPanel();
            this.lblActivityTitle = new System.Windows.Forms.Label();
            this.lblNoActivity = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grid.SuspendLayout();
            this.cardClasses.SuspendLayout();
            this.cardQuestions.SuspendLayout();
            this.cardEvents.SuspendLayout();
            this.cardCafeteria.SuspendLayout();
            this.cardActivity.SuspendLayout();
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
            this.grid.TabIndex = 23;
            this.grid.Controls.Add(this.cardClasses);
            this.grid.Controls.Add(this.cardQuestions);
            this.grid.Controls.Add(this.cardEvents);
            this.grid.Controls.Add(this.cardCafeteria);
            this.grid.Controls.Add(this.cardActivity);
            // 
            // cardClasses
            // 
            this.cardClasses.BackColor = System.Drawing.Color.White;
            this.cardClasses.Location = new System.Drawing.Point(0, 0);
            this.cardClasses.Name = "cardClasses";
            this.cardClasses.Size = new System.Drawing.Size(230, 130);
            this.cardClasses.TabIndex = 7;
            this.cardClasses.Controls.Add(this.panelAccentClasses);
            this.cardClasses.Controls.Add(this.lblClassesTitle);
            this.cardClasses.Controls.Add(this.lblClassesValue);
            this.cardClasses.Controls.Add(this.lblClassesNote);
            // 
            // panelAccentClasses
            // 
            this.panelAccentClasses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.panelAccentClasses.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelAccentClasses.Location = new System.Drawing.Point(0, 0);
            this.panelAccentClasses.Size = new System.Drawing.Size(5, 130);
            this.panelAccentClasses.Name = "panelAccentClasses";
            this.panelAccentClasses.TabIndex = 3;
            // 
            // lblClassesTitle
            // 
            this.lblClassesTitle.AutoSize = true;
            this.lblClassesTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblClassesTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClassesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblClassesTitle.Location = new System.Drawing.Point(24, 20);
            this.lblClassesTitle.Name = "lblClassesTitle";
            this.lblClassesTitle.Size = new System.Drawing.Size(100, 19);
            this.lblClassesTitle.TabIndex = 4;
            this.lblClassesTitle.Text = "Classes today";
            this.lblClassesTitle.UseMnemonic = false;
            // 
            // lblClassesValue
            // 
            this.lblClassesValue.AutoSize = true;
            this.lblClassesValue.BackColor = System.Drawing.Color.Transparent;
            this.lblClassesValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClassesValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblClassesValue.Location = new System.Drawing.Point(24, 46);
            this.lblClassesValue.Name = "lblClassesValue";
            this.lblClassesValue.Size = new System.Drawing.Size(100, 19);
            this.lblClassesValue.TabIndex = 5;
            this.lblClassesValue.Text = "0";
            this.lblClassesValue.UseMnemonic = false;
            // 
            // lblClassesNote
            // 
            this.lblClassesNote.AutoSize = true;
            this.lblClassesNote.BackColor = System.Drawing.Color.Transparent;
            this.lblClassesNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClassesNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblClassesNote.Location = new System.Drawing.Point(24, 98);
            this.lblClassesNote.Name = "lblClassesNote";
            this.lblClassesNote.Size = new System.Drawing.Size(100, 19);
            this.lblClassesNote.TabIndex = 6;
            this.lblClassesNote.Text = "From your class schedule";
            this.lblClassesNote.UseMnemonic = false;
            // 
            // cardQuestions
            // 
            this.cardQuestions.BackColor = System.Drawing.Color.White;
            this.cardQuestions.Location = new System.Drawing.Point(0, 0);
            this.cardQuestions.Name = "cardQuestions";
            this.cardQuestions.Size = new System.Drawing.Size(230, 130);
            this.cardQuestions.TabIndex = 12;
            this.cardQuestions.Controls.Add(this.panelAccentQuestions);
            this.cardQuestions.Controls.Add(this.lblQuestionsTitle);
            this.cardQuestions.Controls.Add(this.lblQuestionsValue);
            this.cardQuestions.Controls.Add(this.lblQuestionsNote);
            // 
            // panelAccentQuestions
            // 
            this.panelAccentQuestions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.panelAccentQuestions.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelAccentQuestions.Location = new System.Drawing.Point(0, 0);
            this.panelAccentQuestions.Size = new System.Drawing.Size(5, 130);
            this.panelAccentQuestions.Name = "panelAccentQuestions";
            this.panelAccentQuestions.TabIndex = 8;
            // 
            // lblQuestionsTitle
            // 
            this.lblQuestionsTitle.AutoSize = true;
            this.lblQuestionsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblQuestionsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestionsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblQuestionsTitle.Location = new System.Drawing.Point(24, 20);
            this.lblQuestionsTitle.Name = "lblQuestionsTitle";
            this.lblQuestionsTitle.Size = new System.Drawing.Size(100, 19);
            this.lblQuestionsTitle.TabIndex = 9;
            this.lblQuestionsTitle.Text = "Open questions";
            this.lblQuestionsTitle.UseMnemonic = false;
            // 
            // lblQuestionsValue
            // 
            this.lblQuestionsValue.AutoSize = true;
            this.lblQuestionsValue.BackColor = System.Drawing.Color.Transparent;
            this.lblQuestionsValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestionsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblQuestionsValue.Location = new System.Drawing.Point(24, 46);
            this.lblQuestionsValue.Name = "lblQuestionsValue";
            this.lblQuestionsValue.Size = new System.Drawing.Size(100, 19);
            this.lblQuestionsValue.TabIndex = 10;
            this.lblQuestionsValue.Text = "0";
            this.lblQuestionsValue.UseMnemonic = false;
            // 
            // lblQuestionsNote
            // 
            this.lblQuestionsNote.AutoSize = true;
            this.lblQuestionsNote.BackColor = System.Drawing.Color.Transparent;
            this.lblQuestionsNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestionsNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblQuestionsNote.Location = new System.Drawing.Point(24, 98);
            this.lblQuestionsNote.Name = "lblQuestionsNote";
            this.lblQuestionsNote.Size = new System.Drawing.Size(100, 19);
            this.lblQuestionsNote.TabIndex = 11;
            this.lblQuestionsNote.Text = "Waiting for an answer";
            this.lblQuestionsNote.UseMnemonic = false;
            // 
            // cardEvents
            // 
            this.cardEvents.BackColor = System.Drawing.Color.White;
            this.cardEvents.Location = new System.Drawing.Point(0, 0);
            this.cardEvents.Name = "cardEvents";
            this.cardEvents.Size = new System.Drawing.Size(230, 130);
            this.cardEvents.TabIndex = 17;
            this.cardEvents.Controls.Add(this.panelAccentEvents);
            this.cardEvents.Controls.Add(this.lblEventsTitle);
            this.cardEvents.Controls.Add(this.lblEventsValue);
            this.cardEvents.Controls.Add(this.lblEventsNote);
            // 
            // panelAccentEvents
            // 
            this.panelAccentEvents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.panelAccentEvents.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelAccentEvents.Location = new System.Drawing.Point(0, 0);
            this.panelAccentEvents.Size = new System.Drawing.Size(5, 130);
            this.panelAccentEvents.Name = "panelAccentEvents";
            this.panelAccentEvents.TabIndex = 13;
            // 
            // lblEventsTitle
            // 
            this.lblEventsTitle.AutoSize = true;
            this.lblEventsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblEventsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEventsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblEventsTitle.Location = new System.Drawing.Point(24, 20);
            this.lblEventsTitle.Name = "lblEventsTitle";
            this.lblEventsTitle.Size = new System.Drawing.Size(100, 19);
            this.lblEventsTitle.TabIndex = 14;
            this.lblEventsTitle.Text = "Events this week";
            this.lblEventsTitle.UseMnemonic = false;
            // 
            // lblEventsValue
            // 
            this.lblEventsValue.AutoSize = true;
            this.lblEventsValue.BackColor = System.Drawing.Color.Transparent;
            this.lblEventsValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEventsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblEventsValue.Location = new System.Drawing.Point(24, 46);
            this.lblEventsValue.Name = "lblEventsValue";
            this.lblEventsValue.Size = new System.Drawing.Size(100, 19);
            this.lblEventsValue.TabIndex = 15;
            this.lblEventsValue.Text = "0";
            this.lblEventsValue.UseMnemonic = false;
            // 
            // lblEventsNote
            // 
            this.lblEventsNote.AutoSize = true;
            this.lblEventsNote.BackColor = System.Drawing.Color.Transparent;
            this.lblEventsNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEventsNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblEventsNote.Location = new System.Drawing.Point(24, 98);
            this.lblEventsNote.Name = "lblEventsNote";
            this.lblEventsNote.Size = new System.Drawing.Size(100, 19);
            this.lblEventsNote.TabIndex = 16;
            this.lblEventsNote.Text = "Next 7 days";
            this.lblEventsNote.UseMnemonic = false;
            // 
            // cardCafeteria
            // 
            this.cardCafeteria.BackColor = System.Drawing.Color.White;
            this.cardCafeteria.Location = new System.Drawing.Point(0, 0);
            this.cardCafeteria.Name = "cardCafeteria";
            this.cardCafeteria.Size = new System.Drawing.Size(230, 130);
            this.cardCafeteria.TabIndex = 22;
            this.cardCafeteria.Controls.Add(this.panelAccentCafeteria);
            this.cardCafeteria.Controls.Add(this.lblCafeteriaTitle);
            this.cardCafeteria.Controls.Add(this.lblCafeteriaValue);
            this.cardCafeteria.Controls.Add(this.lblCafeteriaNote);
            // 
            // panelAccentCafeteria
            // 
            this.panelAccentCafeteria.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.panelAccentCafeteria.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelAccentCafeteria.Location = new System.Drawing.Point(0, 0);
            this.panelAccentCafeteria.Size = new System.Drawing.Size(5, 130);
            this.panelAccentCafeteria.Name = "panelAccentCafeteria";
            this.panelAccentCafeteria.TabIndex = 18;
            // 
            // lblCafeteriaTitle
            // 
            this.lblCafeteriaTitle.AutoSize = true;
            this.lblCafeteriaTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCafeteriaTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCafeteriaTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCafeteriaTitle.Location = new System.Drawing.Point(24, 20);
            this.lblCafeteriaTitle.Name = "lblCafeteriaTitle";
            this.lblCafeteriaTitle.Size = new System.Drawing.Size(100, 19);
            this.lblCafeteriaTitle.TabIndex = 19;
            this.lblCafeteriaTitle.Text = "Cafeteria today";
            this.lblCafeteriaTitle.UseMnemonic = false;
            // 
            // lblCafeteriaValue
            // 
            this.lblCafeteriaValue.AutoSize = true;
            this.lblCafeteriaValue.BackColor = System.Drawing.Color.Transparent;
            this.lblCafeteriaValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCafeteriaValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCafeteriaValue.Location = new System.Drawing.Point(24, 46);
            this.lblCafeteriaValue.Name = "lblCafeteriaValue";
            this.lblCafeteriaValue.Size = new System.Drawing.Size(100, 19);
            this.lblCafeteriaValue.TabIndex = 20;
            this.lblCafeteriaValue.Text = "-";
            this.lblCafeteriaValue.UseMnemonic = false;
            // 
            // lblCafeteriaNote
            // 
            this.lblCafeteriaNote.AutoSize = true;
            this.lblCafeteriaNote.BackColor = System.Drawing.Color.Transparent;
            this.lblCafeteriaNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCafeteriaNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCafeteriaNote.Location = new System.Drawing.Point(24, 98);
            this.lblCafeteriaNote.Name = "lblCafeteriaNote";
            this.lblCafeteriaNote.Size = new System.Drawing.Size(100, 19);
            this.lblCafeteriaNote.TabIndex = 21;
            this.lblCafeteriaNote.Text = "Lunch menu";
            this.lblCafeteriaNote.UseMnemonic = false;
            // 
            // cardActivity
            // 
            this.cardActivity.BackColor = System.Drawing.Color.White;
            this.cardActivity.Location = new System.Drawing.Point(0, 0);
            this.cardActivity.Name = "cardActivity";
            this.cardActivity.Size = new System.Drawing.Size(952, 352);
            this.cardActivity.TabIndex = 2;
            this.cardActivity.Tag = "wide";
            this.cardActivity.Controls.Add(this.lblActivityTitle);
            this.cardActivity.Controls.Add(this.lblNoActivity);
            // 
            // lblActivityTitle
            // 
            this.lblActivityTitle.AutoSize = true;
            this.lblActivityTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblActivityTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActivityTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblActivityTitle.Location = new System.Drawing.Point(24, 22);
            this.lblActivityTitle.Name = "lblActivityTitle";
            this.lblActivityTitle.Size = new System.Drawing.Size(100, 19);
            this.lblActivityTitle.TabIndex = 0;
            this.lblActivityTitle.Text = "Recent activity";
            this.lblActivityTitle.UseMnemonic = false;
            // 
            // lblNoActivity
            // 
            this.lblNoActivity.AutoSize = true;
            this.lblNoActivity.BackColor = System.Drawing.Color.Transparent;
            this.lblNoActivity.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoActivity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNoActivity.Location = new System.Drawing.Point(24, 70);
            this.lblNoActivity.Name = "lblNoActivity";
            this.lblNoActivity.Size = new System.Drawing.Size(100, 19);
            this.lblNoActivity.TabIndex = 1;
            this.lblNoActivity.Text = "Nothing yet. Posts, events and announcements will show up here.";
            this.lblNoActivity.UseMnemonic = false;
            this.lblNoActivity.Visible = false;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Size = new System.Drawing.Size(1000, 100);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.TabIndex = 26;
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
            this.lblSubtitle.TabIndex = 24;
            this.lblSubtitle.Text = "Welcome back! Here is your campus overview.";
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
            this.lblTitle.TabIndex = 25;
            this.lblTitle.Text = "Dashboard";
            this.lblTitle.UseMnemonic = false;
            // 
            // DashboardPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Name = "DashboardPage";
            this.Size = new System.Drawing.Size(1000, 600);
            this.Load += new System.EventHandler(this.DashboardPage_Load);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.panelHeader);
            this.panelHeader.ResumeLayout(false);
            this.cardActivity.ResumeLayout(false);
            this.cardCafeteria.ResumeLayout(false);
            this.cardEvents.ResumeLayout(false);
            this.cardQuestions.ResumeLayout(false);
            this.cardClasses.ResumeLayout(false);
            this.grid.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Kampus.ResponsiveGrid grid;
        private Kampus.CardPanel cardClasses;
        private System.Windows.Forms.Panel panelAccentClasses;
        private System.Windows.Forms.Label lblClassesTitle;
        private System.Windows.Forms.Label lblClassesValue;
        private System.Windows.Forms.Label lblClassesNote;
        private Kampus.CardPanel cardQuestions;
        private System.Windows.Forms.Panel panelAccentQuestions;
        private System.Windows.Forms.Label lblQuestionsTitle;
        private System.Windows.Forms.Label lblQuestionsValue;
        private System.Windows.Forms.Label lblQuestionsNote;
        private Kampus.CardPanel cardEvents;
        private System.Windows.Forms.Panel panelAccentEvents;
        private System.Windows.Forms.Label lblEventsTitle;
        private System.Windows.Forms.Label lblEventsValue;
        private System.Windows.Forms.Label lblEventsNote;
        private Kampus.CardPanel cardCafeteria;
        private System.Windows.Forms.Panel panelAccentCafeteria;
        private System.Windows.Forms.Label lblCafeteriaTitle;
        private System.Windows.Forms.Label lblCafeteriaValue;
        private System.Windows.Forms.Label lblCafeteriaNote;
        private Kampus.CardPanel cardActivity;
        private System.Windows.Forms.Label lblActivityTitle;
        private System.Windows.Forms.Label lblNoActivity;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
    }
}
