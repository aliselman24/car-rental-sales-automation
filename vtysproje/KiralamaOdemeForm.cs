using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;


using System.Windows.Forms;
using Npgsql;

using System.Text;


namespace vtys_proje
{
    public partial class KiralamaOdemeForm : Form
    {
        void KiralamalariYukle()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT 
                k.kiralama_id,
                ('#' || k.kiralama_id || ' - ' || m.ad || ' - ' || a.marka || ' ' || a.model) AS aciklama
            FROM kiralama k
            JOIN musteri m ON m.musteri_id = k.musteri_id
            JOIN arac a ON a.arac_id = k.arac_id
            ORDER BY k.kiralama_id DESC";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbKiralama.DataSource = dt;
                    cmbKiralama.DisplayMember = "aciklama";      // ekranda görünen
                    cmbKiralama.ValueMember = "kiralama_id";     // arkada ID
                }
            }
        }


        void BorcBilgisiGuncelle()
        {
            if (cmbKiralama.SelectedValue == null)
                return;

            int kiralamaId = Convert.ToInt32(
       ((DataRowView)cmbKiralama.SelectedItem)["kiralama_id"]
   );


            decimal toplam = 0;
            decimal odenen = 0;

            using (var conn = Database.GetConnection())
            {
                conn.Open();

                // Toplam ücret
                using (var cmd = new NpgsqlCommand(
                    "SELECT toplam_ucret FROM kiralama WHERE kiralama_id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", kiralamaId);
                    toplam = Convert.ToDecimal(cmd.ExecuteScalar());
                }

                // Ödenen toplam
                using (var cmd = new NpgsqlCommand(
                    "SELECT COALESCE(SUM(miktar),0) FROM kiralamaodeme WHERE kiralama_id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", kiralamaId);
                    odenen = Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }

            decimal kalan = toplam - odenen;

            lblToplamUcret.Text = $"Toplam Ücret: {toplam:0.00} TL";
            lblKalanBorc.Text = $"Kalan Borç: {kalan:0.00} TL";
        }

        public KiralamaOdemeForm()
        {
            InitializeComponent();
        }

        private void KiralamaOdemeForm_Load(object sender, EventArgs e)
        {

            KiralamalariYukle();

            // Ödeme yöntemlerini doldur
            cmbYontem.Items.Clear();
            cmbYontem.Items.Add("Nakit");
            cmbYontem.Items.Add("Kredi Kartı");
            cmbYontem.Items.Add("Havale/EFT");
            cmbYontem.SelectedIndex = 0; // varsayılan Nakit

            dtTarih.Value = DateTime.Today;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1️⃣ Zorunlu kontroller
            if (cmbKiralama.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir kiralama seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbYontem.Text))
            {
                MessageBox.Show("Lütfen ödeme yöntemi seçin.");
                return;
            }

            int kiralamaId = Convert.ToInt32(cmbKiralama.SelectedValue);
            decimal miktar = numMiktar.Value;
            DateTime tarih = dtTarih.Value.Date;
            string yontem = cmbYontem.Text;

            if (miktar <= 0)
            {
                MessageBox.Show("Ödeme tutarı 0'dan büyük olmalıdır.");
                return;
            }

            decimal toplamUcret = 0;
            decimal odenenToplam = 0;

            // 2️⃣ Toplam ücret + ödenen tutarı çek
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                // Toplam kiralama ücreti
                using (var cmd = new NpgsqlCommand(
                    "SELECT toplam_ucret FROM kiralama WHERE kiralama_id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", kiralamaId);
                    toplamUcret = Convert.ToDecimal(cmd.ExecuteScalar());
                }

                // Daha önce ödenen toplam
                using (var cmd = new NpgsqlCommand(
                    "SELECT COALESCE(SUM(miktar),0) FROM kiralamaodeme WHERE kiralama_id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", kiralamaId);
                    odenenToplam = Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }

            decimal kalanBorc = toplamUcret - odenenToplam;

            // 3️⃣ Fazla ödeme engeli
            if (miktar > kalanBorc)
            {
                MessageBox.Show($"Bu kiralama için kalan borç {kalanBorc:0.00} TL.");
                return;
            }

            // 4️⃣ Ödeme + gerekirse kiralamayı kapat (TRANSACTION)
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Ödeme ekle
                        string sqlOdeme = @"INSERT INTO kiralamaodeme
                            (kiralama_id, miktar, odeme_tarihi, yontem)
                            VALUES (@k, @m, @t, @y)";
                        Database.LogEkle(
                        "Kiralama Ödeme",
                         $"Kiralama ID {kiralamaId} için {miktar} ₺ ödeme alındı"
                        );

                        using (var cmd = new NpgsqlCommand(sqlOdeme, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@k", kiralamaId);
                            cmd.Parameters.AddWithValue("@m", miktar);
                            cmd.Parameters.AddWithValue("@t", tarih);
                            cmd.Parameters.AddWithValue("@y", yontem);
                            cmd.ExecuteNonQuery();
                        }

                        // Borç tamamen bittiyse kiralamayı tamamla
                        if (miktar == kalanBorc)
                        {
                            string sqlKapat = @"UPDATE kiralama 
                                SET durum='Tamamlandı'
                                WHERE kiralama_id=@id";

                            using (var cmd = new NpgsqlCommand(sqlKapat, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@id", kiralamaId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        MessageBox.Show("Ödeme başarıyla kaydedildi.");
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("Hata: " + ex.Message);
                    }
                }
            }
        }

        private void cmbKiralama_SelectedIndexChanged(object sender, EventArgs e)
        {
            BorcBilgisiGuncelle();
        }

        private void cmbYontem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}