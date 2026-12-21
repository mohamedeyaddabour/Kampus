namespace Kampus
{
    partial class RegisterForm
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panelForm = new Panel();
            cardRegister = new CardPanel();
            linkLogin = new LinkLabel();
            btnRegister = new Guna.UI2.WinForms.Guna2Button();
            txtConfirm = new Guna.UI2.WinForms.Guna2TextBox();
            txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            lblConfirm = new Label();
            lblPassword = new Label();
            txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            lblEmail = new Label();
            cmbDepartment = new ComboBox();
            lblDepartment = new Label();
            cmbYear = new ComboBox();
            txtStudentNo = new Guna.UI2.WinForms.Guna2TextBox();
            lblYear = new Label();
            lblStudentNo = new Label();
            txtFullName = new Guna.UI2.WinForms.Guna2TextBox();
            lblFullName = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            brandPanel1 = new BrandPanel();
            panelForm.SuspendLayout();
            cardRegister.SuspendLayout();
            SuspendLayout();
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.FromArgb(241, 245, 249);
            panelForm.Controls.Add(cardRegister);
            panelForm.Dock = DockStyle.Fill;
            panelForm.Location = new Point(0, 0);
            panelForm.Margin = new Padding(3, 4, 3, 4);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(777, 933);
            panelForm.TabIndex = 0;
            // 
            // cardRegister
            // 
            cardRegister.Anchor = AnchorStyles.None;
            cardRegister.BackColor = Color.White;
            cardRegister.Controls.Add(linkLogin);
            cardRegister.Controls.Add(btnRegister);
            cardRegister.Controls.Add(txtConfirm);
            cardRegister.Controls.Add(txtPassword);
            cardRegister.Controls.Add(lblConfirm);
            cardRegister.Controls.Add(lblPassword);
            cardRegister.Controls.Add(txtEmail);
            cardRegister.Controls.Add(lblEmail);
            cardRegister.Controls.Add(cmbDepartment);
            cardRegister.Controls.Add(lblDepartment);
            cardRegister.Controls.Add(cmbYear);
            cardRegister.Controls.Add(txtStudentNo);
            cardRegister.Controls.Add(lblYear);
            cardRegister.Controls.Add(lblStudentNo);
            cardRegister.Controls.Add(txtFullName);
            cardRegister.Controls.Add(lblFullName);
            cardRegister.Controls.Add(lblSubtitle);
            cardRegister.Controls.Add(lblTitle);
            cardRegister.Location = new Point(160, 67);
            cardRegister.Margin = new Padding(3, 4, 3, 4);
            cardRegister.Name = "cardRegister";
            cardRegister.Size = new Size(457, 800);
            cardRegister.TabIndex = 0;
            // 
            // linkLogin
            // 
            linkLogin.ActiveLinkColor = Color.FromArgb(30, 58, 138);
            linkLogin.AutoSize = true;
            linkLogin.BackColor = Color.Transparent;
            linkLogin.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkLogin.LinkColor = Color.FromArgb(37, 99, 235);
            linkLogin.Location = new Point(46, 749);
            linkLogin.Name = "linkLogin";
            linkLogin.Size = new Size(253, 23);
            linkLogin.TabIndex = 8;
            linkLogin.TabStop = true;
            linkLogin.Text = "Already have an account? Login";
            linkLogin.LinkClicked += linkLogin_LinkClicked;
            // 
            // btnRegister
            // 
            btnRegister.BorderRadius = 10;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.CustomizableEdges = customizableEdges1;
            btnRegister.FillColor = Color.FromArgb(37, 99, 235);
            btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.HoverState.FillColor = Color.FromArgb(30, 58, 138);
            btnRegister.Location = new Point(46, 672);
            btnRegister.Margin = new Padding(3, 4, 3, 4);
            btnRegister.Name = "btnRegister";
            btnRegister.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnRegister.Size = new Size(366, 59);
            btnRegister.TabIndex = 7;
            btnRegister.Text = "Register";
            btnRegister.Click += btnRegister_Click;
            // 
            // txtConfirm
            // 
            txtConfirm.BorderColor = Color.FromArgb(226, 232, 240);
            txtConfirm.BorderRadius = 10;
            txtConfirm.Cursor = Cursors.IBeam;
            txtConfirm.CustomizableEdges = customizableEdges3;
            txtConfirm.DefaultText = "";
            txtConfirm.FocusedState.BorderColor = Color.FromArgb(37, 99, 235);
            txtConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirm.ForeColor = Color.FromArgb(15, 23, 42);
            txtConfirm.Location = new Point(238, 587);
            txtConfirm.Margin = new Padding(3, 5, 3, 5);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.PasswordChar = '•';
            txtConfirm.PlaceholderText = "";
            txtConfirm.SelectedText = "";
            txtConfirm.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtConfirm.Size = new Size(174, 56);
            txtConfirm.TabIndex = 6;
            // 
            // txtPassword
            // 
            txtPassword.BorderColor = Color.FromArgb(226, 232, 240);
            txtPassword.BorderRadius = 10;
            txtPassword.Cursor = Cursors.IBeam;
            txtPassword.CustomizableEdges = customizableEdges5;
            txtPassword.DefaultText = "";
            txtPassword.FocusedState.BorderColor = Color.FromArgb(37, 99, 235);
            txtPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.FromArgb(15, 23, 42);
            txtPassword.Location = new Point(46, 587);
            txtPassword.Margin = new Padding(3, 5, 3, 5);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '•';
            txtPassword.PlaceholderText = "";
            txtPassword.SelectedText = "";
            txtPassword.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtPassword.Size = new Size(174, 56);
            txtPassword.TabIndex = 5;
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.BackColor = Color.Transparent;
            lblConfirm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirm.ForeColor = Color.FromArgb(15, 23, 42);
            lblConfirm.Location = new Point(238, 555);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(148, 21);
            lblConfirm.TabIndex = 17;
            lblConfirm.Text = "Confirm password";
            lblConfirm.UseMnemonic = false;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(15, 23, 42);
            lblPassword.Location = new Point(46, 555);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(82, 21);
            lblPassword.TabIndex = 16;
            lblPassword.Text = "Password";
            lblPassword.UseMnemonic = false;
            // 
            // txtEmail
            // 
            txtEmail.BorderColor = Color.FromArgb(226, 232, 240);
            txtEmail.BorderRadius = 10;
            txtEmail.Cursor = Cursors.IBeam;
            txtEmail.CustomizableEdges = customizableEdges7;
            txtEmail.DefaultText = "";
            txtEmail.FocusedState.BorderColor = Color.FromArgb(37, 99, 235);
            txtEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.FromArgb(15, 23, 42);
            txtEmail.Location = new Point(46, 488);
            txtEmail.Margin = new Padding(3, 5, 3, 5);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "name@campus.edu";
            txtEmail.SelectedText = "";
            txtEmail.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtEmail.Size = new Size(366, 56);
            txtEmail.TabIndex = 4;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.FromArgb(15, 23, 42);
            lblEmail.Location = new Point(46, 456);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(117, 21);
            lblEmail.TabIndex = 15;
            lblEmail.Text = "Student email";
            lblEmail.UseMnemonic = false;
            // 
            // cmbDepartment
            // 
            cmbDepartment.BackColor = Color.White;
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.FlatStyle = FlatStyle.Flat;
            cmbDepartment.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbDepartment.ForeColor = Color.FromArgb(15, 23, 42);
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Location = new Point(46, 389);
            cmbDepartment.Margin = new Padding(3, 4, 3, 4);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(365, 31);
            cmbDepartment.TabIndex = 3;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.BackColor = Color.Transparent;
            lblDepartment.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDepartment.ForeColor = Color.FromArgb(15, 23, 42);
            lblDepartment.Location = new Point(46, 357);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(170, 21);
            lblDepartment.TabIndex = 14;
            lblDepartment.Text = "Faculty / department";
            lblDepartment.UseMnemonic = false;
            // 
            // cmbYear
            // 
            cmbYear.BackColor = Color.White;
            cmbYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYear.FlatStyle = FlatStyle.Flat;
            cmbYear.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbYear.ForeColor = Color.FromArgb(15, 23, 42);
            cmbYear.FormattingEnabled = true;
            cmbYear.Location = new Point(238, 291);
            cmbYear.Margin = new Padding(3, 4, 3, 4);
            cmbYear.Name = "cmbYear";
            cmbYear.Size = new Size(173, 31);
            cmbYear.TabIndex = 2;
            // 
            // txtStudentNo
            // 
            txtStudentNo.BorderColor = Color.FromArgb(226, 232, 240);
            txtStudentNo.BorderRadius = 10;
            txtStudentNo.Cursor = Cursors.IBeam;
            txtStudentNo.CustomizableEdges = customizableEdges9;
            txtStudentNo.DefaultText = "";
            txtStudentNo.FocusedState.BorderColor = Color.FromArgb(37, 99, 235);
            txtStudentNo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStudentNo.ForeColor = Color.FromArgb(15, 23, 42);
            txtStudentNo.Location = new Point(46, 291);
            txtStudentNo.Margin = new Padding(3, 5, 3, 5);
            txtStudentNo.Name = "txtStudentNo";
            txtStudentNo.PlaceholderText = "";
            txtStudentNo.SelectedText = "";
            txtStudentNo.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtStudentNo.Size = new Size(174, 56);
            txtStudentNo.TabIndex = 1;
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.BackColor = Color.Transparent;
            lblYear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblYear.ForeColor = Color.FromArgb(15, 23, 42);
            lblYear.Location = new Point(238, 259);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(43, 21);
            lblYear.TabIndex = 13;
            lblYear.Text = "Year";
            lblYear.UseMnemonic = false;
            // 
            // lblStudentNo
            // 
            lblStudentNo.AutoSize = true;
            lblStudentNo.BackColor = Color.Transparent;
            lblStudentNo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudentNo.ForeColor = Color.FromArgb(15, 23, 42);
            lblStudentNo.Location = new Point(46, 259);
            lblStudentNo.Name = "lblStudentNo";
            lblStudentNo.Size = new Size(134, 21);
            lblStudentNo.TabIndex = 12;
            lblStudentNo.Text = "Student number";
            lblStudentNo.UseMnemonic = false;
            // 
            // txtFullName
            // 
            txtFullName.BorderColor = Color.FromArgb(226, 232, 240);
            txtFullName.BorderRadius = 10;
            txtFullName.Cursor = Cursors.IBeam;
            txtFullName.CustomizableEdges = customizableEdges11;
            txtFullName.DefaultText = "";
            txtFullName.FocusedState.BorderColor = Color.FromArgb(37, 99, 235);
            txtFullName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullName.ForeColor = Color.FromArgb(15, 23, 42);
            txtFullName.Location = new Point(46, 192);
            txtFullName.Margin = new Padding(3, 5, 3, 5);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "As written on your student card";
            txtFullName.SelectedText = "";
            txtFullName.ShadowDecoration.CustomizableEdges = customizableEdges12;
            txtFullName.Size = new Size(366, 56);
            txtFullName.TabIndex = 0;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.BackColor = Color.Transparent;
            lblFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.FromArgb(15, 23, 42);
            lblFullName.Location = new Point(46, 160);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(85, 21);
            lblFullName.TabIndex = 11;
            lblFullName.Text = "Full name";
            lblFullName.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(46, 104);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(227, 23);
            lblSubtitle.TabIndex = 10;
            lblSubtitle.Text = "Join the Kampüs community";
            lblSubtitle.UseMnemonic = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(46, 40);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(281, 50);
            lblTitle.TabIndex = 9;
            lblTitle.Text = "Create account";
            lblTitle.UseMnemonic = false;
            // 
            // brandPanel1
            // 
            brandPanel1.BackColor = Color.FromArgb(30, 58, 138);
            brandPanel1.Dock = DockStyle.Right;
            brandPanel1.Location = new Point(777, 0);
            brandPanel1.Margin = new Padding(3, 5, 3, 5);
            brandPanel1.Name = "brandPanel1";
            brandPanel1.Size = new Size(480, 933);
            brandPanel1.TabIndex = 1;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1257, 933);
            Controls.Add(panelForm);
            Controls.Add(brandPanel1);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1026, 918);
            Name = "RegisterForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kampüs - Register";
            Load += RegisterForm_Load;
            panelForm.ResumeLayout(false);
            cardRegister.ResumeLayout(false);
            cardRegister.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelForm;
        private Kampus.BrandPanel brandPanel1;
        private Kampus.CardPanel cardRegister;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblFullName;
        private Guna.UI2.WinForms.Guna2TextBox txtFullName;
        private System.Windows.Forms.Label lblStudentNo;
        private System.Windows.Forms.Label lblYear;
        private Guna.UI2.WinForms.Guna2TextBox txtStudentNo;
        private System.Windows.Forms.ComboBox cmbYear;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblConfirm;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirm;
        private Guna.UI2.WinForms.Guna2Button btnRegister;
        private System.Windows.Forms.LinkLabel linkLogin;
    }
}
