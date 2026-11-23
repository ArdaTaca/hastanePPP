namespace HastanePPP
{
    partial class FrmBilgiDuzen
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
            this.pnlUiKart = new System.Windows.Forms.Panel();
            this.btnBilgiGuncelle = new System.Windows.Forms.Button();
            this.cmbCinsiyet = new System.Windows.Forms.ComboBox();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.mskTelefon = new System.Windows.Forms.MaskedTextBox();
            this.mskTc = new System.Windows.Forms.MaskedTextBox();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnBilgiGuncelle
            // 
            this.btnBilgiGuncelle.Text = "Bilgileri Güncelle";
            this.btnBilgiGuncelle.Location = new System.Drawing.Point(165, 324);
            this.btnBilgiGuncelle.Size = new System.Drawing.Size(290, 48);
            this.btnBilgiGuncelle.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnBilgiGuncelle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnBilgiGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBilgiGuncelle.FlatAppearance.BorderSize = 0;
            this.btnBilgiGuncelle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnBilgiGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBilgiGuncelle.UseVisualStyleBackColor = false;
            this.btnBilgiGuncelle.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBilgiGuncelle.Name = "btnBilgiGuncelle";
            this.btnBilgiGuncelle.TabIndex = 37;
            this.btnBilgiGuncelle.Click += new System.EventHandler(this.btnBilgiGuncelle_Click);
            // 
            // cmbCinsiyet
            // 
            this.cmbCinsiyet.FormattingEnabled = true;
            this.cmbCinsiyet.Location = new System.Drawing.Point(165, 266);
            this.cmbCinsiyet.Size = new System.Drawing.Size(290, 30);
            this.cmbCinsiyet.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.cmbCinsiyet.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cmbCinsiyet.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbCinsiyet.Name = "cmbCinsiyet";
            this.cmbCinsiyet.TabIndex = 6;
            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(165, 218);
            this.txtSifre.Size = new System.Drawing.Size(290, 30);
            this.txtSifre.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtSifre.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifre.UseSystemPasswordChar = true;
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.TabIndex = 5;
            // 
            // mskTelefon
            // 
            this.mskTelefon.Mask = "(999) 000-0000";
            this.mskTelefon.Location = new System.Drawing.Point(165, 170);
            this.mskTelefon.Size = new System.Drawing.Size(290, 30);
            this.mskTelefon.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.mskTelefon.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.mskTelefon.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.mskTelefon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mskTelefon.Name = "mskTelefon";
            this.mskTelefon.TabIndex = 4;
            // 
            // mskTc
            // 
            this.mskTc.Location = new System.Drawing.Point(165, 122);
            this.mskTc.Size = new System.Drawing.Size(290, 30);
            this.mskTc.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.mskTc.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.mskTc.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.mskTc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mskTc.Name = "mskTc";
            this.mskTc.TabIndex = 3;
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(165, 74);
            this.txtSoyad.Size = new System.Drawing.Size(290, 30);
            this.txtSoyad.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtSoyad.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtSoyad.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.TabIndex = 2;
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(165, 26);
            this.txtAd.Size = new System.Drawing.Size(290, 30);
            this.txtAd.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtAd.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtAd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAd.Name = "txtAd";
            this.txtAd.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.Text = "Telefon";
            this.label6.Location = new System.Drawing.Point(24, 170);
            this.label6.Size = new System.Drawing.Size(130, 30);
            this.label6.AutoSize = false;
            this.label6.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label6.Name = "label6";
            this.label6.TabIndex = 30;
            // 
            // label5
            // 
            this.label5.Text = "Cinsiyet";
            this.label5.Location = new System.Drawing.Point(24, 266);
            this.label5.Size = new System.Drawing.Size(130, 30);
            this.label5.AutoSize = false;
            this.label5.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label5.Name = "label5";
            this.label5.TabIndex = 29;
            // 
            // label4
            // 
            this.label4.Text = "Soyad";
            this.label4.Location = new System.Drawing.Point(24, 74);
            this.label4.Size = new System.Drawing.Size(130, 30);
            this.label4.AutoSize = false;
            this.label4.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label4.Name = "label4";
            this.label4.TabIndex = 28;
            // 
            // label1
            // 
            this.label1.Text = "Ad";
            this.label1.Location = new System.Drawing.Point(24, 26);
            this.label1.Size = new System.Drawing.Size(130, 30);
            this.label1.AutoSize = false;
            this.label1.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Name = "label1";
            this.label1.TabIndex = 27;
            // 
            // label3
            // 
            this.label3.Text = "Şifre";
            this.label3.Location = new System.Drawing.Point(24, 218);
            this.label3.Size = new System.Drawing.Size(130, 30);
            this.label3.AutoSize = false;
            this.label3.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.Name = "label3";
            this.label3.TabIndex = 26;
            // 
            // label2
            // 
            this.label2.Text = "TC Kimlik No";
            this.label2.Location = new System.Drawing.Point(24, 122);
            this.label2.Size = new System.Drawing.Size(130, 30);
            this.label2.AutoSize = false;
            this.label2.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2.Name = "label2";
            this.label2.TabIndex = 25;
            // 
            // FrmBilgiDuzen
            // 
            this.pnlUiKart.Controls.Add(this.btnBilgiGuncelle);
            this.pnlUiKart.Controls.Add(this.cmbCinsiyet);
            this.pnlUiKart.Controls.Add(this.txtSifre);
            this.pnlUiKart.Controls.Add(this.mskTelefon);
            this.pnlUiKart.Controls.Add(this.mskTc);
            this.pnlUiKart.Controls.Add(this.txtSoyad);
            this.pnlUiKart.Controls.Add(this.txtAd);
            this.pnlUiKart.Controls.Add(this.label6);
            this.pnlUiKart.Controls.Add(this.label5);
            this.pnlUiKart.Controls.Add(this.label4);
            this.pnlUiKart.Controls.Add(this.label1);
            this.pnlUiKart.Controls.Add(this.label3);
            this.pnlUiKart.Controls.Add(this.label2);
            this.lblUiBaslik.AutoSize = false;
            this.lblUiBaslik.BackColor = System.Drawing.Color.FromArgb(19, 78, 74);
            this.lblUiBaslik.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblUiBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUiBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUiBaslik.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.lblUiBaslik.Size = new System.Drawing.Size(560, 72);
            this.lblUiBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblUiBaslik.Text = "Bilgilerimi Düzenle";
            this.lblUiBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUiBaslik.Name = "lblUiBaslik";
            this.pnlUiKart.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlUiKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUiKart.Location = new System.Drawing.Point(40, 100);
            this.pnlUiKart.Size = new System.Drawing.Size(480, 404);
            this.pnlUiKart.Name = "pnlUiKart";
            this.Controls.Add(this.pnlUiKart);
            this.Controls.Add(this.lblUiBaslik);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(560, 540);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bilgi Düzenle";
            this.Name = "FrmBilgiDuzen";
            this.Load += new System.EventHandler(this.FrmBilgiDuzen_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUiBaslik;
        private System.Windows.Forms.Panel pnlUiKart;

        private System.Windows.Forms.Button btnBilgiGuncelle;
        private System.Windows.Forms.ComboBox cmbCinsiyet;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.MaskedTextBox mskTelefon;
        private System.Windows.Forms.MaskedTextBox mskTc;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
    }
}