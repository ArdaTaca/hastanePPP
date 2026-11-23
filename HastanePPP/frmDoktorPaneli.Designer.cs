namespace HastanePPP
{
    partial class frmDoktorPaneli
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblUiBaslik = new System.Windows.Forms.Label();
            this.pnlUiKart = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtad = new System.Windows.Forms.TextBox();
            this.cmbBrans = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtsoyad = new System.Windows.Forms.TextBox();
            this.mskTc = new System.Windows.Forms.MaskedTextBox();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGucnelle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Text = "Ad";
            this.label1.Location = new System.Drawing.Point(24, 16);
            this.label1.Size = new System.Drawing.Size(292, 24);
            this.label1.AutoSize = false;
            this.label1.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Name = "label1";
            this.label1.TabIndex = 0;
            // 
            // txtad
            // 
            this.txtad.Location = new System.Drawing.Point(24, 42);
            this.txtad.Size = new System.Drawing.Size(292, 30);
            this.txtad.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtad.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtad.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtad.Name = "txtad";
            this.txtad.TabIndex = 1;
            // 
            // cmbBrans
            // 
            this.cmbBrans.FormattingEnabled = true;
            this.cmbBrans.Location = new System.Drawing.Point(24, 170);
            this.cmbBrans.Size = new System.Drawing.Size(292, 30);
            this.cmbBrans.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.cmbBrans.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cmbBrans.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbBrans.Name = "cmbBrans";
            this.cmbBrans.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.Text = "Soyad";
            this.label2.Location = new System.Drawing.Point(24, 80);
            this.label2.Size = new System.Drawing.Size(292, 24);
            this.label2.AutoSize = false;
            this.label2.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2.Name = "label2";
            this.label2.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.Text = "Branş";
            this.label3.Location = new System.Drawing.Point(24, 144);
            this.label3.Size = new System.Drawing.Size(292, 24);
            this.label3.AutoSize = false;
            this.label3.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.Name = "label3";
            this.label3.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.Text = "TC Kimlik No";
            this.label4.Location = new System.Drawing.Point(24, 208);
            this.label4.Size = new System.Drawing.Size(292, 24);
            this.label4.AutoSize = false;
            this.label4.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label4.Name = "label4";
            this.label4.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.Text = "Şifre";
            this.label5.Location = new System.Drawing.Point(24, 272);
            this.label5.Size = new System.Drawing.Size(292, 24);
            this.label5.AutoSize = false;
            this.label5.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label5.Name = "label5";
            this.label5.TabIndex = 6;
            // 
            // txtsoyad
            // 
            this.txtsoyad.Location = new System.Drawing.Point(24, 106);
            this.txtsoyad.Size = new System.Drawing.Size(292, 30);
            this.txtsoyad.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtsoyad.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtsoyad.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtsoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsoyad.Name = "txtsoyad";
            this.txtsoyad.TabIndex = 7;
            // 
            // mskTc
            // 
            this.mskTc.Mask = "00000000000";
            this.mskTc.Location = new System.Drawing.Point(24, 234);
            this.mskTc.Size = new System.Drawing.Size(292, 30);
            this.mskTc.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.mskTc.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.mskTc.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.mskTc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mskTc.Name = "mskTc";
            this.mskTc.TabIndex = 8;
            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(24, 298);
            this.txtSifre.Size = new System.Drawing.Size(292, 30);
            this.txtSifre.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtSifre.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifre.UseSystemPasswordChar = true;
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.TabIndex = 9;
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(19, 78, 74);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(19, 78, 74);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(204, 251, 241);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(240, 253, 250);
            this.dataGridView1.Location = new System.Drawing.Point(388, 96);
            this.dataGridView1.Size = new System.Drawing.Size(688, 520);
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.ColumnHeadersHeight = 38;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 32;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.TabIndex = 10;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // btnEkle
            // 
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Location = new System.Drawing.Point(24, 350);
            this.btnEkle.Size = new System.Drawing.Size(142, 44);
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnEkle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.TabIndex = 11;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Text = "Sil";
            this.btnSil.Location = new System.Drawing.Point(174, 350);
            this.btnSil.Size = new System.Drawing.Size(142, 44);
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnSil.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(153, 27, 27);
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.Name = "btnSil";
            this.btnSil.TabIndex = 12;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGucnelle
            // 
            this.btnGucnelle.Text = "Güncelle";
            this.btnGucnelle.Location = new System.Drawing.Point(24, 404);
            this.btnGucnelle.Size = new System.Drawing.Size(292, 44);
            this.btnGucnelle.BackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnGucnelle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnGucnelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGucnelle.FlatAppearance.BorderSize = 0;
            this.btnGucnelle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnGucnelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGucnelle.UseVisualStyleBackColor = false;
            this.btnGucnelle.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGucnelle.Name = "btnGucnelle";
            this.btnGucnelle.TabIndex = 13;
            this.btnGucnelle.Click += new System.EventHandler(this.btnGucnelle_Click);
            // 
            // frmDoktorPaneli
            // 
            this.pnlUiKart.Controls.Add(this.btnGucnelle);
            this.pnlUiKart.Controls.Add(this.btnSil);
            this.pnlUiKart.Controls.Add(this.btnEkle);
            this.Controls.Add(this.dataGridView1);
            this.pnlUiKart.Controls.Add(this.txtSifre);
            this.pnlUiKart.Controls.Add(this.mskTc);
            this.pnlUiKart.Controls.Add(this.txtsoyad);
            this.pnlUiKart.Controls.Add(this.label5);
            this.pnlUiKart.Controls.Add(this.label4);
            this.pnlUiKart.Controls.Add(this.label3);
            this.pnlUiKart.Controls.Add(this.label2);
            this.pnlUiKart.Controls.Add(this.cmbBrans);
            this.pnlUiKart.Controls.Add(this.txtad);
            this.pnlUiKart.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lblUiBaslik.AutoSize = false;
            this.lblUiBaslik.BackColor = System.Drawing.Color.FromArgb(19, 78, 74);
            this.lblUiBaslik.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblUiBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUiBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUiBaslik.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.lblUiBaslik.Size = new System.Drawing.Size(1100, 72);
            this.lblUiBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblUiBaslik.Text = "Doktor Paneli";
            this.lblUiBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUiBaslik.Name = "lblUiBaslik";
            this.pnlUiKart.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlUiKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUiKart.Location = new System.Drawing.Point(24, 96);
            this.pnlUiKart.Size = new System.Drawing.Size(340, 520);
            this.pnlUiKart.Name = "pnlUiKart";
            this.Controls.Add(this.pnlUiKart);
            this.Controls.Add(this.lblUiBaslik);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Doktor Paneli";
            this.Name = "frmDoktorPaneli";
            this.Load += new System.EventHandler(this.frmDoktorPaneli_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUiBaslik;
        private System.Windows.Forms.Panel pnlUiKart;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtad;
        private System.Windows.Forms.ComboBox cmbBrans;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtsoyad;
        private System.Windows.Forms.MaskedTextBox mskTc;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGucnelle;
    }
}