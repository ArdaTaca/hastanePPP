namespace HastanePPP
{
    partial class FrmGirisler
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblUiBaslik = new System.Windows.Forms.Label();
            this.btnHastaGirisler = new System.Windows.Forms.Button();
            this.btnDoktorGirisler = new System.Windows.Forms.Button();
            this.btnSekreterGİrisler = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnHastaGirisler
            // 
            this.btnHastaGirisler.Text = "Hasta Girişi";
            this.btnHastaGirisler.Location = new System.Drawing.Point(48, 124);
            this.btnHastaGirisler.Size = new System.Drawing.Size(256, 170);
            this.btnHastaGirisler.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnHastaGirisler.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnHastaGirisler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHastaGirisler.FlatAppearance.BorderSize = 0;
            this.btnHastaGirisler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnHastaGirisler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHastaGirisler.UseVisualStyleBackColor = false;
            this.btnHastaGirisler.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHastaGirisler.Name = "btnHastaGirisler";
            this.btnHastaGirisler.TabIndex = 0;
            this.btnHastaGirisler.Click += new System.EventHandler(this.btnHastaGirisler_Click);
            // 
            // btnDoktorGirisler
            // 
            this.btnDoktorGirisler.Text = "Doktor Girişi";
            this.btnDoktorGirisler.Location = new System.Drawing.Point(352, 124);
            this.btnDoktorGirisler.Size = new System.Drawing.Size(256, 170);
            this.btnDoktorGirisler.BackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnDoktorGirisler.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnDoktorGirisler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoktorGirisler.FlatAppearance.BorderSize = 0;
            this.btnDoktorGirisler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnDoktorGirisler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDoktorGirisler.UseVisualStyleBackColor = false;
            this.btnDoktorGirisler.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDoktorGirisler.Name = "btnDoktorGirisler";
            this.btnDoktorGirisler.TabIndex = 1;
            this.btnDoktorGirisler.Click += new System.EventHandler(this.btnDoktorGirisler_Click);
            // 
            // btnSekreterGİrisler
            // 
            this.btnSekreterGİrisler.Text = "Sekreter Girişi";
            this.btnSekreterGİrisler.Location = new System.Drawing.Point(656, 124);
            this.btnSekreterGİrisler.Size = new System.Drawing.Size(256, 170);
            this.btnSekreterGİrisler.BackColor = System.Drawing.Color.FromArgb(67, 56, 202);
            this.btnSekreterGİrisler.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSekreterGİrisler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSekreterGİrisler.FlatAppearance.BorderSize = 0;
            this.btnSekreterGİrisler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(55, 48, 163);
            this.btnSekreterGİrisler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSekreterGİrisler.UseVisualStyleBackColor = false;
            this.btnSekreterGİrisler.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSekreterGİrisler.Name = "btnSekreterGİrisler";
            this.btnSekreterGİrisler.TabIndex = 2;
            this.btnSekreterGİrisler.Click += new System.EventHandler(this.btnSekreterGİrisler_Click);
            // 
            // label1
            // 
            this.label1.Text = "Randevu al, geçmişini görüntüle";
            this.label1.Location = new System.Drawing.Point(48, 310);
            this.label1.Size = new System.Drawing.Size(256, 56);
            this.label1.AutoSize = false;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label1.Name = "label1";
            this.label1.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Text = "Randevu ve hasta şikayetlerini takip et";
            this.label2.Location = new System.Drawing.Point(352, 310);
            this.label2.Size = new System.Drawing.Size(256, 56);
            this.label2.AutoSize = false;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label2.Name = "label2";
            this.label2.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.Text = "Randevu, branş ve doktorları yönet";
            this.label3.Location = new System.Drawing.Point(656, 310);
            this.label3.Size = new System.Drawing.Size(256, 56);
            this.label3.AutoSize = false;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label3.Name = "label3";
            this.label3.TabIndex = 7;
            // 
            // FrmGirisler
            // 
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSekreterGİrisler);
            this.Controls.Add(this.btnDoktorGirisler);
            this.Controls.Add(this.btnHastaGirisler);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lblUiBaslik.AutoSize = false;
            this.lblUiBaslik.BackColor = System.Drawing.Color.FromArgb(19, 78, 74);
            this.lblUiBaslik.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblUiBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUiBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUiBaslik.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.lblUiBaslik.Size = new System.Drawing.Size(960, 72);
            this.lblUiBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblUiBaslik.Text = "Hastane Yönetim Sistemi";
            this.lblUiBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUiBaslik.Name = "lblUiBaslik";
            this.Controls.Add(this.lblUiBaslik);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(960, 450);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hastane Yönetim Sistemi";
            this.Name = "FrmGirisler";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUiBaslik;

        private System.Windows.Forms.Button btnHastaGirisler;
        private System.Windows.Forms.Button btnDoktorGirisler;
        private System.Windows.Forms.Button btnSekreterGİrisler;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

