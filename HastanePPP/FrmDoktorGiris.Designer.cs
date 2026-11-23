namespace HastanePPP
{
    partial class frmDoktorGiris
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
            this.lblUiBaslik = new System.Windows.Forms.Label();
            this.components = new System.ComponentModel.Container();
            this.pnlUiKart = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.mskTc = new System.Windows.Forms.MaskedTextBox();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.btnGiris = new System.Windows.Forms.Button();
            this.pnlUiKart.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlUiKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUiKart.Location = new System.Drawing.Point(40, 104);
            this.pnlUiKart.Size = new System.Drawing.Size(440, 216);
            this.pnlUiKart.Name = "pnlUiKart";
            this.pnlUiKart.Controls.Add(this.btnGiris);
            this.pnlUiKart.Controls.Add(this.txtSifre);
            this.pnlUiKart.Controls.Add(this.mskTc);
            this.pnlUiKart.Controls.Add(this.label3);
            this.pnlUiKart.Controls.Add(this.label2);
            this.label2.AutoSize = false;
            this.label2.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(24, 28);
            this.label2.Size = new System.Drawing.Size(120, 30);
            this.label2.Text = "TC Kimlik No";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2.Name = "label2";
            this.label3.AutoSize = false;
            this.label3.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(24, 78);
            this.label3.Size = new System.Drawing.Size(120, 30);
            this.label3.Text = "Şifre";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.Name = "label3";
            this.mskTc.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.mskTc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mskTc.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.mskTc.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.mskTc.Location = new System.Drawing.Point(150, 28);
            this.mskTc.Mask = "00000000000";
            this.mskTc.Size = new System.Drawing.Size(266, 30);
            this.mskTc.TabIndex = 0;
            this.mskTc.Name = "mskTc";
            this.txtSifre.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifre.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSifre.Location = new System.Drawing.Point(150, 78);
            this.txtSifre.Size = new System.Drawing.Size(266, 30);
            this.txtSifre.TabIndex = 1;
            this.txtSifre.UseSystemPasswordChar = true;
            this.txtSifre.Name = "txtSifre";
            this.btnGiris.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnGiris.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiris.FlatAppearance.BorderSize = 0;
            this.btnGiris.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGiris.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGiris.Location = new System.Drawing.Point(150, 136);
            this.btnGiris.Size = new System.Drawing.Size(266, 46);
            this.btnGiris.TabIndex = 2;
            this.btnGiris.Text = "Giriş Yap";
            this.btnGiris.UseVisualStyleBackColor = false;
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            this.lblUiBaslik.AutoSize = false;
            this.lblUiBaslik.BackColor = System.Drawing.Color.FromArgb(19, 78, 74);
            this.lblUiBaslik.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblUiBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUiBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUiBaslik.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.lblUiBaslik.Size = new System.Drawing.Size(520, 72);
            this.lblUiBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblUiBaslik.Text = "Doktor Girişi";
            this.lblUiBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUiBaslik.Name = "lblUiBaslik";
            this.Controls.Add(this.pnlUiKart);
            this.Controls.Add(this.lblUiBaslik);
            this.AcceptButton = this.btnGiris;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(520, 350);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Doktor Girişi";
        }

        #endregion

        private System.Windows.Forms.Label lblUiBaslik;
        private System.Windows.Forms.Panel pnlUiKart;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.MaskedTextBox mskTc;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnGiris;
    }
}