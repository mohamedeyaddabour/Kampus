namespace Kampus
{
    partial class MealDayForm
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
            this.panelFooter = new System.Windows.Forms.Panel();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblDay = new System.Windows.Forms.Label();
            this.cmbDay = new System.Windows.Forms.ComboBox();
            this.lblSoup = new System.Windows.Forms.Label();
            this.txtSoup = new System.Windows.Forms.TextBox();
            this.lblMainDish = new System.Windows.Forms.Label();
            this.txtMainDish = new System.Windows.Forms.TextBox();
            this.lblSideDish = new System.Windows.Forms.Label();
            this.txtSideDish = new System.Windows.Forms.TextBox();
            this.lblDessert = new System.Windows.Forms.Label();
            this.txtDessert = new System.Windows.Forms.TextBox();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelFooter.Controls.Add(this.btnSave);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 468);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(540, 72);
            this.panelFooter.TabIndex = 12;
            // 
            // btnSave
            // 
            this.btnSave.BorderRadius = 10;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnSave.Location = new System.Drawing.Point(416, 14);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 44);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnCancel.Location = new System.Drawing.Point(300, 16);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(104, 40);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // lblDay
            // 
            this.lblDay.AutoSize = true;
            this.lblDay.BackColor = System.Drawing.Color.Transparent;
            this.lblDay.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDay.Location = new System.Drawing.Point(24, 16);
            this.lblDay.Name = "lblDay";
            this.lblDay.Size = new System.Drawing.Size(100, 17);
            this.lblDay.TabIndex = 0;
            this.lblDay.Text = "Day *";
            this.lblDay.UseMnemonic = false;
            // 
            // cmbDay
            // 
            this.cmbDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDay.FormattingEnabled = true;
            this.cmbDay.Items.AddRange(new object[] {
            "Monday",
            "Tuesday",
            "Wednesday",
            "Thursday",
            "Friday",
            "Saturday",
            "Sunday"});
            this.cmbDay.Location = new System.Drawing.Point(24, 40);
            this.cmbDay.Name = "cmbDay";
            this.cmbDay.Size = new System.Drawing.Size(492, 23);
            this.cmbDay.TabIndex = 1;
            // 
            // lblSoup
            // 
            this.lblSoup.AutoSize = true;
            this.lblSoup.BackColor = System.Drawing.Color.Transparent;
            this.lblSoup.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSoup.Location = new System.Drawing.Point(24, 94);
            this.lblSoup.Name = "lblSoup";
            this.lblSoup.Size = new System.Drawing.Size(100, 17);
            this.lblSoup.TabIndex = 2;
            this.lblSoup.Text = "Soup";
            this.lblSoup.UseMnemonic = false;
            // 
            // txtSoup
            // 
            this.txtSoup.Location = new System.Drawing.Point(24, 118);
            this.txtSoup.Name = "txtSoup";
            this.txtSoup.Size = new System.Drawing.Size(492, 23);
            this.txtSoup.TabIndex = 3;
            // 
            // lblMainDish
            // 
            this.lblMainDish.AutoSize = true;
            this.lblMainDish.BackColor = System.Drawing.Color.Transparent;
            this.lblMainDish.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMainDish.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblMainDish.Location = new System.Drawing.Point(24, 172);
            this.lblMainDish.Name = "lblMainDish";
            this.lblMainDish.Size = new System.Drawing.Size(100, 17);
            this.lblMainDish.TabIndex = 4;
            this.lblMainDish.Text = "Main dish";
            this.lblMainDish.UseMnemonic = false;
            // 
            // txtMainDish
            // 
            this.txtMainDish.Location = new System.Drawing.Point(24, 196);
            this.txtMainDish.Name = "txtMainDish";
            this.txtMainDish.Size = new System.Drawing.Size(492, 23);
            this.txtMainDish.TabIndex = 5;
            // 
            // lblSideDish
            // 
            this.lblSideDish.AutoSize = true;
            this.lblSideDish.BackColor = System.Drawing.Color.Transparent;
            this.lblSideDish.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSideDish.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSideDish.Location = new System.Drawing.Point(24, 250);
            this.lblSideDish.Name = "lblSideDish";
            this.lblSideDish.Size = new System.Drawing.Size(100, 17);
            this.lblSideDish.TabIndex = 6;
            this.lblSideDish.Text = "Side dish";
            this.lblSideDish.UseMnemonic = false;
            // 
            // txtSideDish
            // 
            this.txtSideDish.Location = new System.Drawing.Point(24, 274);
            this.txtSideDish.Name = "txtSideDish";
            this.txtSideDish.Size = new System.Drawing.Size(492, 23);
            this.txtSideDish.TabIndex = 7;
            // 
            // lblDessert
            // 
            this.lblDessert.AutoSize = true;
            this.lblDessert.BackColor = System.Drawing.Color.Transparent;
            this.lblDessert.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDessert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDessert.Location = new System.Drawing.Point(24, 328);
            this.lblDessert.Name = "lblDessert";
            this.lblDessert.Size = new System.Drawing.Size(100, 17);
            this.lblDessert.TabIndex = 8;
            this.lblDessert.Text = "Dessert";
            this.lblDessert.UseMnemonic = false;
            // 
            // txtDessert
            // 
            this.txtDessert.Location = new System.Drawing.Point(24, 352);
            this.txtDessert.Name = "txtDessert";
            this.txtDessert.Size = new System.Drawing.Size(492, 23);
            this.txtDessert.TabIndex = 9;
            // 
            // MealDayForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(540, 540);
            this.Controls.Add(this.txtDessert);
            this.Controls.Add(this.lblDessert);
            this.Controls.Add(this.txtSideDish);
            this.Controls.Add(this.lblSideDish);
            this.Controls.Add(this.txtMainDish);
            this.Controls.Add(this.lblMainDish);
            this.Controls.Add(this.txtSoup);
            this.Controls.Add(this.lblSoup);
            this.Controls.Add(this.cmbDay);
            this.Controls.Add(this.lblDay);
            this.Controls.Add(this.panelFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MealDayForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Menu day";
            this.Load += new System.EventHandler(this.MealDayForm_Load);
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelFooter;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblDay;
        private System.Windows.Forms.ComboBox cmbDay;
        private System.Windows.Forms.Label lblSoup;
        private System.Windows.Forms.TextBox txtSoup;
        private System.Windows.Forms.Label lblMainDish;
        private System.Windows.Forms.TextBox txtMainDish;
        private System.Windows.Forms.Label lblSideDish;
        private System.Windows.Forms.TextBox txtSideDish;
        private System.Windows.Forms.Label lblDessert;
        private System.Windows.Forms.TextBox txtDessert;
    }
}
