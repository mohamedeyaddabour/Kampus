namespace Kampus
{
    partial class PostDetailForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMeta = new System.Windows.Forms.Label();
            this.txtBody = new System.Windows.Forms.TextBox();
            this.lblReplies = new System.Windows.Forms.Label();
            this.txtReplies = new System.Windows.Forms.TextBox();
            this.txtReply = new System.Windows.Forms.TextBox();
            this.btnReply = new Guna.UI2.WinForms.Guna2Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(532, 48);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Title";
            this.lblTitle.UseMnemonic = false;
            // 
            // lblMeta
            // 
            this.lblMeta.AutoSize = true;
            this.lblMeta.BackColor = System.Drawing.Color.Transparent;
            this.lblMeta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblMeta.Location = new System.Drawing.Point(24, 70);
            this.lblMeta.Name = "lblMeta";
            this.lblMeta.Size = new System.Drawing.Size(300, 19);
            this.lblMeta.TabIndex = 1;
            this.lblMeta.Text = "Category | Department | Author | Date";
            this.lblMeta.UseMnemonic = false;
            // 
            // txtBody
            // 
            this.txtBody.Location = new System.Drawing.Point(24, 100);
            this.txtBody.Multiline = true;
            this.txtBody.Name = "txtBody";
            this.txtBody.ReadOnly = true;
            this.txtBody.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBody.Size = new System.Drawing.Size(532, 110);
            this.txtBody.TabIndex = 2;
            // 
            // lblReplies
            // 
            this.lblReplies.AutoSize = true;
            this.lblReplies.BackColor = System.Drawing.Color.Transparent;
            this.lblReplies.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReplies.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblReplies.Location = new System.Drawing.Point(24, 228);
            this.lblReplies.Name = "lblReplies";
            this.lblReplies.Size = new System.Drawing.Size(100, 21);
            this.lblReplies.TabIndex = 3;
            this.lblReplies.Text = "Replies (0)";
            this.lblReplies.UseMnemonic = false;
            // 
            // txtReplies
            // 
            this.txtReplies.Location = new System.Drawing.Point(24, 258);
            this.txtReplies.Multiline = true;
            this.txtReplies.Name = "txtReplies";
            this.txtReplies.ReadOnly = true;
            this.txtReplies.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReplies.Size = new System.Drawing.Size(532, 260);
            this.txtReplies.TabIndex = 4;
            // 
            // txtReply
            // 
            this.txtReply.Location = new System.Drawing.Point(24, 540);
            this.txtReply.Name = "txtReply";
            this.txtReply.Size = new System.Drawing.Size(420, 23);
            this.txtReply.TabIndex = 0;
            // 
            // btnReply
            // 
            this.btnReply.BorderRadius = 10;
            this.btnReply.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReply.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnReply.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReply.ForeColor = System.Drawing.Color.White;
            this.btnReply.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnReply.Location = new System.Drawing.Point(456, 536);
            this.btnReply.Name = "btnReply";
            this.btnReply.Size = new System.Drawing.Size(100, 44);
            this.btnReply.TabIndex = 1;
            this.btnReply.Text = "Reply";
            this.btnReply.Click += new System.EventHandler(this.btnReply_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnClose.Location = new System.Drawing.Point(440, 586);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(116, 36);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // PostDetailForm
            // 
            this.AcceptButton = this.btnReply;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(580, 640);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnReply);
            this.Controls.Add(this.txtReply);
            this.Controls.Add(this.txtReplies);
            this.Controls.Add(this.lblReplies);
            this.Controls.Add(this.txtBody);
            this.Controls.Add(this.lblMeta);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PostDetailForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Post";
            this.Load += new System.EventHandler(this.PostDetailForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMeta;
        private System.Windows.Forms.TextBox txtBody;
        private System.Windows.Forms.Label lblReplies;
        private System.Windows.Forms.TextBox txtReplies;
        private System.Windows.Forms.TextBox txtReply;
        private Guna.UI2.WinForms.Guna2Button btnReply;
        private System.Windows.Forms.Button btnClose;
    }
}
