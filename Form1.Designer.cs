namespace vtys_proje
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvArac = new DataGridView();
            btnListele = new Button();
            btnEkle = new Button();
            btnDuzenle = new Button();
            btnMusteriIslemleri = new Button();
            btnKiralamaOdeme = new Button();
            btnKiralama = new Button();
            btnCalisan = new Button();
            btnSube = new Button();
            btnSatis = new Button();
            btnKiralamaListesi = new Button();
            btnSatisListele = new Button();
            btnSatisOdeme = new Button();
            btnAktifYap = new Button();
            btnPasifYap = new Button();
            btnLogKayitlari = new Button();
            btnArabaListele = new Button();
            btnMotosikletListele = new Button();
            btnKamyonetListele = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvArac).BeginInit();
            SuspendLayout();
            // 
            // dgvArac
            // 
            dgvArac.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArac.Dock = DockStyle.Top;
            dgvArac.Location = new Point(0, 0);
            dgvArac.Name = "dgvArac";
            dgvArac.RowHeadersWidth = 62;
            dgvArac.Size = new Size(1965, 387);
            dgvArac.TabIndex = 0;
            dgvArac.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(32, 446);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(237, 34);
            btnListele.TabIndex = 1;
            btnListele.Text = "Araçları Listele / Yenile";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(32, 486);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(237, 34);
            btnEkle.TabIndex = 2;
            btnEkle.Text = "Yeni Araç Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Location = new Point(32, 526);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(237, 34);
            btnDuzenle.TabIndex = 3;
            btnDuzenle.Text = "Araç Düzenle";
            btnDuzenle.UseVisualStyleBackColor = true;
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnMusteriIslemleri
            // 
            btnMusteriIslemleri.Location = new Point(333, 519);
            btnMusteriIslemleri.Name = "btnMusteriIslemleri";
            btnMusteriIslemleri.Size = new Size(237, 34);
            btnMusteriIslemleri.TabIndex = 5;
            btnMusteriIslemleri.Text = "Müşteri İşlemleri";
            btnMusteriIslemleri.UseVisualStyleBackColor = true;
            btnMusteriIslemleri.Click += btnMusteriIslemleri_Click;
            // 
            // btnKiralamaOdeme
            // 
            btnKiralamaOdeme.Location = new Point(931, 519);
            btnKiralamaOdeme.Name = "btnKiralamaOdeme";
            btnKiralamaOdeme.Size = new Size(237, 34);
            btnKiralamaOdeme.TabIndex = 6;
            btnKiralamaOdeme.Text = "Kiralama Ödemeleri";
            btnKiralamaOdeme.UseVisualStyleBackColor = true;
            btnKiralamaOdeme.Click += btnKiralamaOdeme_Click;
            // 
            // btnKiralama
            // 
            btnKiralama.Location = new Point(931, 559);
            btnKiralama.Name = "btnKiralama";
            btnKiralama.Size = new Size(237, 34);
            btnKiralama.TabIndex = 7;
            btnKiralama.Text = "Kiralama Yap";
            btnKiralama.UseVisualStyleBackColor = true;
            btnKiralama.Click += btnKiralama_Click;
            // 
            // btnCalisan
            // 
            btnCalisan.Location = new Point(625, 519);
            btnCalisan.Name = "btnCalisan";
            btnCalisan.Size = new Size(237, 34);
            btnCalisan.TabIndex = 8;
            btnCalisan.Text = "Çalışan İşlemleri";
            btnCalisan.UseVisualStyleBackColor = true;
            btnCalisan.Click += btnCalisan_Click;
            // 
            // btnSube
            // 
            btnSube.Location = new Point(625, 559);
            btnSube.Name = "btnSube";
            btnSube.Size = new Size(237, 34);
            btnSube.TabIndex = 9;
            btnSube.Text = "Şube İşlemleri";
            btnSube.UseVisualStyleBackColor = true;
            btnSube.Click += btnSube_Click;
            // 
            // btnSatis
            // 
            btnSatis.Location = new Point(637, 679);
            btnSatis.Name = "btnSatis";
            btnSatis.Size = new Size(237, 34);
            btnSatis.TabIndex = 10;
            btnSatis.Text = "Satış İşlemleri";
            btnSatis.UseVisualStyleBackColor = true;
            btnSatis.Click += btnSatis_Click;
            // 
            // btnKiralamaListesi
            // 
            btnKiralamaListesi.Location = new Point(637, 719);
            btnKiralamaListesi.Name = "btnKiralamaListesi";
            btnKiralamaListesi.Size = new Size(237, 34);
            btnKiralamaListesi.TabIndex = 11;
            btnKiralamaListesi.Text = "Kiralama Listesi";
            btnKiralamaListesi.UseVisualStyleBackColor = true;
            btnKiralamaListesi.Click += button1_Click;
            // 
            // btnSatisListele
            // 
            btnSatisListele.Location = new Point(1216, 519);
            btnSatisListele.Name = "btnSatisListele";
            btnSatisListele.Size = new Size(220, 34);
            btnSatisListele.TabIndex = 12;
            btnSatisListele.Text = "Satış Listele";
            btnSatisListele.UseVisualStyleBackColor = true;
            btnSatisListele.Click += btnSatisListele_Click;
            // 
            // btnSatisOdeme
            // 
            btnSatisOdeme.Location = new Point(1216, 559);
            btnSatisOdeme.Name = "btnSatisOdeme";
            btnSatisOdeme.Size = new Size(220, 34);
            btnSatisOdeme.TabIndex = 13;
            btnSatisOdeme.Text = "Satış Ödeme";
            btnSatisOdeme.UseVisualStyleBackColor = true;
            btnSatisOdeme.Click += btnSatisOdeme_Click;
            // 
            // btnAktifYap
            // 
            btnAktifYap.Location = new Point(32, 606);
            btnAktifYap.Name = "btnAktifYap";
            btnAktifYap.Size = new Size(237, 34);
            btnAktifYap.TabIndex = 14;
            btnAktifYap.Text = "Araç Aktif Yap";
            btnAktifYap.UseVisualStyleBackColor = true;
            btnAktifYap.Click += btnAktifYap_Click;
            // 
            // btnPasifYap
            // 
            btnPasifYap.Location = new Point(32, 566);
            btnPasifYap.Name = "btnPasifYap";
            btnPasifYap.Size = new Size(237, 34);
            btnPasifYap.TabIndex = 15;
            btnPasifYap.Text = "Araç Pasif Yap";
            btnPasifYap.UseVisualStyleBackColor = true;
            btnPasifYap.Click += btnPasifYap_Click;
            // 
            // btnLogKayitlari
            // 
            btnLogKayitlari.Location = new Point(333, 578);
            btnLogKayitlari.Name = "btnLogKayitlari";
            btnLogKayitlari.Size = new Size(237, 34);
            btnLogKayitlari.TabIndex = 16;
            btnLogKayitlari.Text = "Log Kayıtları";
            btnLogKayitlari.UseVisualStyleBackColor = true;
            btnLogKayitlari.Click += btnLogKayitlari_Click;
            // 
            // btnArabaListele
            // 
            btnArabaListele.Location = new Point(32, 646);
            btnArabaListele.Name = "btnArabaListele";
            btnArabaListele.Size = new Size(237, 34);
            btnArabaListele.TabIndex = 17;
            btnArabaListele.Text = "Arabaları Listele";
            btnArabaListele.UseVisualStyleBackColor = true;
            btnArabaListele.Click += btnArabaListele_Click;
            // 
            // btnMotosikletListele
            // 
            btnMotosikletListele.Location = new Point(32, 686);
            btnMotosikletListele.Name = "btnMotosikletListele";
            btnMotosikletListele.Size = new Size(237, 34);
            btnMotosikletListele.TabIndex = 18;
            btnMotosikletListele.Text = "Motosiklet Listele";
            btnMotosikletListele.UseVisualStyleBackColor = true;
            btnMotosikletListele.Click += btnMotosikletListele_Click;
            // 
            // btnKamyonetListele
            // 
            btnKamyonetListele.Location = new Point(37, 726);
            btnKamyonetListele.Name = "btnKamyonetListele";
            btnKamyonetListele.Size = new Size(232, 34);
            btnKamyonetListele.TabIndex = 19;
            btnKamyonetListele.Text = "Kamyonet Listele";
            btnKamyonetListele.UseVisualStyleBackColor = true;
            btnKamyonetListele.Click += btnKamyonetListele_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1965, 896);
            Controls.Add(btnKamyonetListele);
            Controls.Add(btnMotosikletListele);
            Controls.Add(btnArabaListele);
            Controls.Add(btnLogKayitlari);
            Controls.Add(btnPasifYap);
            Controls.Add(btnAktifYap);
            Controls.Add(btnSatisOdeme);
            Controls.Add(btnSatisListele);
            Controls.Add(btnKiralamaListesi);
            Controls.Add(btnSatis);
            Controls.Add(btnSube);
            Controls.Add(btnCalisan);
            Controls.Add(btnKiralama);
            Controls.Add(btnKiralamaOdeme);
            Controls.Add(btnMusteriIslemleri);
            Controls.Add(btnDuzenle);
            Controls.Add(btnEkle);
            Controls.Add(btnListele);
            Controls.Add(dgvArac);
            Name = "Form1";
            Text = "Galeri Uygulaması";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvArac).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvArac;
        private Button btnListele;
        private Button btnEkle;
        private Button btnDuzenle;
        private Button btnMusteriIslemleri;
        private Button btnKiralamaOdeme;
        private Button btnKiralama;
        private Button btnCalisan;
        private Button btnSube;
        private Button btnSatis;
        private Button btnKiralamaListesi;
        private Button btnSatisListele;
        private Button btnSatisOdeme;
        private Button btnAktifYap;
        private Button btnPasifYap;
        private Button btnLogKayitlari;
        private Button btnArabaListele;
        private Button btnMotosikletListele;
        private Button btnKamyonetListele;
    }
}
