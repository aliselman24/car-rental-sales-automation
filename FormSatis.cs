using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace vtys_proje
{
    public partial class FormSatis : Form
    {
        DataTable _araclarSatisTablosu;

        public FormSatis()
        {
            InitializeComponent();
            cmbAracSatis.SelectedIndexChanged += cmbAracSatis_SelectedIndexChanged;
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

                    cmbMusteriSatis.DataSource = dt;
                    cmbMusteriSatis.DisplayMember = "ad";
                    cmbMusteriSatis.ValueMember = "musteri_id";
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

                    cmbCalisanSatis.DataSource = dt;
                    cmbCalisanSatis.DisplayMember = "ad";
                    cmbCalisanSatis.ValueMember = "calisan_id";
                }
            }
        }
        void AraclariYukle_SatisIcin()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT 
                arac_id,
                marka || ' ' || model AS ad,
                satis_fiyat,
                durum
            FROM arac
            WHERE durum = 'Müsait'
            ORDER BY marka, model";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbAracSatis.DataSource = dt;
                    cmbAracSatis.DisplayMember = "ad";
                    cmbAracSatis.ValueMember = "arac_id";
                }
            }
        }

        

        private void FormSatis_Load(object sender, EventArgs e)
        {
            MusterileriYukle();
            CalisanlariYukle();
            AraclariYukle_SatisIcin();
        }

        private void cmbAracSatis_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAracSatis.SelectedItem == null) return;

            DataRowView satir = (DataRowView)cmbAracSatis.SelectedItem;
            txtSatisFiyat.Text = satir["satis_fiyat"].ToString();
        }

        private void btnSatisYap_Click(object sender, EventArgs e)
        {
            // 1️⃣ Zorunlu alan kontrolleri
            if (cmbMusteriSatis.SelectedValue == null)
            {
                MessageBox.Show("Lütfen müşteri seçin.");
                return;
            }

            if (cmbAracSatis.SelectedValue == null)
            {
                MessageBox.Show("Lütfen araç seçin.");
                return;
            }

            if (cmbCalisanSatis.SelectedValue == null)
            {
                MessageBox.Show("Lütfen çalışan seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSatisFiyat.Text) ||
                !decimal.TryParse(txtSatisFiyat.Text, out decimal satisFiyat) ||
                satisFiyat <= 0)
            {
                MessageBox.Show("Satış fiyatı geçersiz.");
                return;
            }

            int musteriId = Convert.ToInt32(cmbMusteriSatis.SelectedValue);
            int aracId = Convert.ToInt32(cmbAracSatis.SelectedValue);
            int calisanId = Convert.ToInt32(cmbCalisanSatis.SelectedValue);
            DateTime satisTarihi = dtSatisTarihi.Value.Date;

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 2️⃣ Araç durumu kontrolü
                        string sqlDurum = "SELECT durum FROM arac WHERE arac_id = @id";
                        using (var cmdDurum = new NpgsqlCommand(sqlDurum, conn, tran))
                        {
                            cmdDurum.Parameters.AddWithValue("@id", aracId);
                            string durum = cmdDurum.ExecuteScalar()?.ToString();

                            if (durum == "Kirada")
                            {
                                MessageBox.Show("Kirada olan araç satılamaz.");
                                tran.Rollback();
                                return;
                            }

                            if (durum == "Satıldı")
                            {
                                MessageBox.Show("Bu araç zaten satılmış.");
                                tran.Rollback();
                                return;
                            }
                        }

                        // 3️⃣ Satış kaydı ekle
                        string sqlSatis = @"
                    INSERT INTO satis
                        (musteri_id, arac_id, calisan_id, satis_fiyati, satis_tarihi)
                    VALUES
                        (@m, @a, @c, @f, @t)";

                        using (var cmdSatis = new NpgsqlCommand(sqlSatis, conn, tran))
                        {
                            cmdSatis.Parameters.AddWithValue("@m", musteriId);
                            cmdSatis.Parameters.AddWithValue("@a", aracId);
                            cmdSatis.Parameters.AddWithValue("@c", calisanId);
                            cmdSatis.Parameters.AddWithValue("@f", satisFiyat);
                            cmdSatis.Parameters.AddWithValue("@t", satisTarihi);

                            cmdSatis.ExecuteNonQuery();
                        }

                        // 4️⃣ Araç durumunu Satıldı yap
                        string sqlArac = "UPDATE arac SET durum = 'Satıldı' WHERE arac_id = @id";
                        using (var cmdArac = new NpgsqlCommand(sqlArac, conn, tran))
                        {
                            cmdArac.Parameters.AddWithValue("@id", aracId);
                            cmdArac.ExecuteNonQuery();
                        }
                        Database.LogEkle(
                        "Satış",
                           $"Araç ID {aracId}, Müşteri ID {musteriId}’ye satıldı"
                            );

                        tran.Commit();
                        MessageBox.Show("Satış başarıyla tamamlandı.");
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

        private void txtSatisFiyat_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
