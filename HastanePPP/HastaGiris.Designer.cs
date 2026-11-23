namespace HastanePPP
{
    partial class HastaGiris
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
            this.pnlUiKart = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.LnkUyeOL = new System.Windows.Forms.LinkLabel();
            this.mskTc = new System.Windows.Forms.MaskedTextBox();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.AutoSize = false;
            this.label1.BackColor = System.Drawing.Color.FromArgb(19, 78, 74);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(520, 72);
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Text = "Hasta Girişi";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Name = "label1";
            this.label1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.Text = "TC Kimlik No";
            this.label2.Location = new System.Drawing.Point(24, 28);
            this.label2.Size = new System.Drawing.Size(120, 30);
            this.label2.AutoSize = false;
            this.label2.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2.Name = "label2";
            this.label2.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.Text = "Şifre";
            this.label3.Location = new System.Drawing.Point(24, 78);
            this.label3.Size = new System.Drawing.Size(120, 30);
            this.label3.AutoSize = false;
            this.label3.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.Name = "label3";
            this.label3.TabIndex = 3;
            // 
            // LnkUyeOL
            // 
            this.LnkUyeOL.Text = "Hesabın yok mu? Üye Ol";
            this.LnkUyeOL.Location = new System.Drawing.Point(150, 194);
            this.LnkUyeOL.Size = new System.Drawing.Size(266, 28);
            this.LnkUyeOL.AutoSize = false;
            this.LnkUyeOL.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.LnkUyeOL.LinkColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.LnkUyeOL.ActiveLinkColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.LnkUyeOL.VisitedLinkColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.LnkUyeOL.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.LnkUyeOL.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LnkUyeOL.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.LnkUyeOL.Name = "LnkUyeOL";
            this.LnkUyeOL.TabIndex = 4;
            this.LnkUyeOL.TabStop = true;
            this.LnkUyeOL.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LnkUyeOL_LinkClicked);
            // 
            // mskTc
            // 
            this.mskTc.Mask = "00000000000";
            this.mskTc.Location = new System.Drawing.Point(150, 28);
            this.mskTc.Size = new System.Drawing.Size(266, 30);
            this.mskTc.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.mskTc.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.mskTc.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.mskTc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mskTc.Name = "mskTc";
            this.mskTc.TabIndex = 5;
            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(150, 78);
            this.txtSifre.Size = new System.Drawing.Size(266, 30);
            this.txtSifre.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtSifre.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifre.UseSystemPasswordChar = true;
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.TabIndex = 6;
            // 
            // button1
            // 
            this.button1.Text = "Giriş Yap";
            this.button1.Location = new System.Drawing.Point(150, 132);
            this.button1.Size = new System.Drawing.Size(266, 46);
            this.button1.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.button1.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.Name = "button1";
            this.button1.TabIndex = 7;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // HastaGiris
            // 
            this.AcceptButton = this.button1;
            this.pnlUiKart.Controls.Add(this.button1);
            this.pnlUiKart.Controls.Add(this.txtSifre);
            this.pnlUiKart.Controls.Add(this.mskTc);
            this.pnlUiKart.Controls.Add(this.LnkUyeOL);
            this.pnlUiKart.Controls.Add(this.label3);
            this.pnlUiKart.Controls.Add(this.label2);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlUiKart.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlUiKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUiKart.Location = new System.Drawing.Point(40, 104);
            this.pnlUiKart.Size = new System.Drawing.Size(440, 256);
            this.pnlUiKart.Name = "pnlUiKart";
            this.Controls.Add(this.pnlUiKart);
            this.Controls.Add(this.label1);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(520, 390);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hasta Girişi";
            this.Name = "HastaGiris";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlUiKart;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.LinkLabel LnkUyeOL;
        private System.Windows.Forms.MaskedTextBox mskTc;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button button1;
    }
}