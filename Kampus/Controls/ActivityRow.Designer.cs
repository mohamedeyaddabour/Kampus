namespace Kampus
{
    partial class ActivityRow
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
            this.panelDot = new System.Windows.Forms.Panel();
            this.lblText = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.panelLine = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // panelDot
            // 
            this.panelDot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.panelDot.Location = new System.Drawing.Point(0, 13);
            this.panelDot.Size = new System.Drawing.Size(10, 10);
            this.panelDot.Name = "panelDot";
            this.panelDot.TabIndex = 0;
            // 
            // lblText
            // 
            this.lblText.AutoSize = false;
            this.lblText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblText.BackColor = System.Drawing.Color.Transparent;
            this.lblText.AutoEllipsis = true;
            this.lblText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblText.Location = new System.Drawing.Point(24, 6);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(300, 20);
            this.lblText.TabIndex = 1;
            this.lblText.Text = "Title";
            this.lblText.UseMnemonic = false;
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = false;
            this.lblTime.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTime.BackColor = System.Drawing.Color.Transparent;
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTime.Location = new System.Drawing.Point(24, 29);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(300, 18);
            this.lblTime.TabIndex = 2;
            this.lblTime.Text = "Date";
            this.lblTime.UseMnemonic = false;
            // 
            // panelLine
            // 
            this.panelLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelLine.Location = new System.Drawing.Point(0, 55);
            this.panelLine.Size = new System.Drawing.Size(900, 1);
            this.panelLine.Name = "panelLine";
            this.panelLine.TabIndex = 3;
            // 
            // ActivityRow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Name = "ActivityRow";
            this.Size = new System.Drawing.Size(900, 56);
            this.Load += new System.EventHandler(this.ActivityRow_Load);
            this.Controls.Add(this.panelDot);
            this.Controls.Add(this.lblText);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.panelLine);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelDot;
        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Panel panelLine;
    }
}
