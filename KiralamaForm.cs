using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Npgsql;

namespace vtys_proje
{
    public partial class KiralamaForm : Form
    {

        private DataTable _araclarTablosu;
        public KiralamaForm()
        {
            InitializeComponent();
        }
        void MusterileriYukle()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT musteri_id, ad FROM musteri ORDER BY ad";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbMusteri.DataSource = dt;
                    cmbMusteri.DisplayMember = "ad";
                    cmbMusteri.ValueMember = "musteri_id";
                }
            }
        }
        void AraclariYukle()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT arac_id,
                              marka || ' ' || model AS ad,
                              kiralama_fiyat
                       FROM arac
                       ORDER BY marka, model";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    _araclarTablosu = new DataTable();
                    da.Fill(_araclarTablosu);

                    cmbArac.DataSource = _araclarTablosu;
                    cmbArac.DisplayMember = "ad";
                    cmbArac.ValueMember = "arac_id";
                }
            }
        }

        void CalisanlariYukle()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT calisan_id, ad FROM calisan ORDER BY ad";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbCalisan.DataSource = dt;
                    cmbCalisan.DisplayMember = "ad";
                    cmbCalisan.ValueMember = "calisan_id";
                }
            }
        }
        decimal SeciliAracGunlukFiyat()
        {
            if (cmbArac.SelectedItem == null || _araclarTablosu == null)
                return 0;

            int id = Convert.ToInt32(((DataRowView)cmbArac.SelectedItem)["arac_id"]);

            DataRow[] satir = _araclarTablosu.Select("arac_id = " + id);
            if (satir.Length == 0)
                return 0;

            return Convert.ToDecimal(satir[0]["kiralama_fiyat"]);
        }


        void UcretHesapla()
        {
            decimal gunluk = SeciliAracGunlukFiyat();
            if (gunluk <= 0)
            {
                txtToplamUcret.Text = "";
                return;
            }

            int gun = (dtBitis.Value.Date - dtBaslangic.Value.Date).Days;
            if (gun <= 0) gun = 1;   // aynı gün bile olsa en az 1 gün say

            decimal toplam = gunluk * gun;
            txtToplamUcret.Text = toplam.ToString("0.00");
        }


        private void KiralamaForm_Load(object sender, EventArgs e)
        {
            MusterileriYukle();
            AraclariYukle();
            CalisanlariYukle();

            dtBaslangic.Value = DateTime.Today;
            dtBitis.Value = DateTime.Today.AddDays(1);

            UcretHesapla();
        }

        private void dtBaslangic_ValueChanged(object sender, EventArgs e)
        {
            UcretHesapla();
        }

        private void dtBitis_ValueChanged(object sender, EventArgs e)
        {
            UcretHesapla();
        }

        private void cmbArac_SelectedIndexChanged(object sender, EventArgs e)
        {
            UcretHesapla();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            int aracId = Convert.ToInt32(cmbArac.SelectedValue);

            // Araç durumu kontrolü
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sqlDurum = "SELECT durum FROM arac WHERE arac_id = @id";

                using (var cmd = new NpgsqlCommand(sqlDurum, conn))
                {
                    cmd.Parameters.AddWithValue("@id", aracId);
                    string durum = cmd.ExecuteScalar()?.ToString();

                    if (durum == "Kirada")
                    {
                        MessageBox.Show("Bu araç zaten kirada!");
                        return;
                    }
                    if (durum == "Satıldı")
                    {
                        MessageBox.Show("Satılmış bir araç kiralanamaz!");
                        return;

                    }
                    if (durum == "Pasif")
                    {
                        MessageBox.Show("Pasif durumdaki araç kiralanamaz!");
                        return;
                    }
                }
            }

            if (cmbMusteri.SelectedValue == null)
            {
                MessageBox.Show("Lütfen müşteri seçin.");
                return;
            }

            if (cmbArac.SelectedValue == null)
            {
                MessageBox.Show("Lütfen araç seçin.");
                return;
            }

            if (cmbCalisan.SelectedValue == null)
            {
                MessageBox.Show("Lütfen çalışan seçin.");
                return;
            }

            if (dtBitis.Value.Date < dtBaslangic.Value.Date)
            {
                MessageBox.Show("Bitiş tarihi başlangıç tarihinden önce olamaz.");
                return;
            }

            if (!decimal.TryParse(txtToplamUcret.Text, out decimal toplamUcret) || toplamUcret <= 0)
            {
                MessageBox.Show("Toplam ücret hesaplanamadı.");
                return;
            }

            int musteriId = Convert.ToInt32(cmbMusteri.SelectedValue);
           
            int calisanId = Convert.ToInt32(cmbCalisan.SelectedValue);
            DateTime bas = dtBaslangic.Value.Date;
            DateTime bit = dtBitis.Value.Date;

            using (var conn = Database.GetConnection())
            {
                conn.Open();

                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1) Kiralama kaydı
                        string sqlKiralama = @"
                    INSERT INTO kiralama
                    (musteri_id, arac_id, calisan_id, baslangic_tarihi, bitis_tarihi, toplam_ucret)
                    VALUES (@m, @a, @c, @b, @bt, @u);";

                        using (var cmd = new NpgsqlCommand(sqlKiralama, conn))
                        {
                            cmd.Parameters.AddWithValue("@m", musteriId);
                            cmd.Parameters.AddWithValue("@a", aracId);
                            cmd.Parameters.AddWithValue("@c", calisanId);
                            cmd.Parameters.AddWithValue("@b", bas);
                            cmd.Parameters.AddWithValue("@bt", bit);
                            cmd.Parameters.AddWithValue("@u", toplamUcret);

                            cmd.ExecuteNonQuery();
                        }

                        // 2) Araç durumunu Kirada yap (durum kolonu varsa)
                        string sqlArac = @"UPDATE arac 
                                   SET durum = 'Kirada'
                                   WHERE arac_id = @id";

                        using (var cmd2 = new NpgsqlCommand(sqlArac, conn))
                        {
                            cmd2.Parameters.AddWithValue("@id", aracId);
                            cmd2.ExecuteNonQuery();
                        }
                        Database.LogEkle(
                         "Kiralama",
                        $"Araç ID {aracId}, Müşteri ID {musteriId} tarafından kiralandı"
                            );


                        tran.Commit();
                        MessageBox.Show("Kiralama başarıyla kaydedildi.");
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
    }
}
