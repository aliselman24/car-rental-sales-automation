using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace vtys_proje
{
    public partial class z : Form
    {
        public z()
        {
            InitializeComponent();
        }


        private void z_Load(object sender, EventArgs e)
        {
            pnlAraba.Visible = false;
            pnlKamyonet.Visible = false;
            pnlMotosiklet.Visible = false;
            cmbTur.Items.Add("Araba");
            cmbTur.Items.Add("Kamyonet");
            cmbTur.Items.Add("Motosiklet");
            cmbTur.SelectedIndex = 0; // varsayılan Araba
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // 1️⃣ Boşlukları temizle
            string marka = txtMarka.Text.Trim();
            string model = txtModel.Text.Trim();

            // 2️⃣ Zorunlu alanlar
            if (string.IsNullOrWhiteSpace(marka))
            {
                MessageBox.Show("Marka boş bırakılamaz.");
                txtMarka.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(model))
            {
                MessageBox.Show("Model boş bırakılamaz.");
                txtModel.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbTur.Text))
            {
                MessageBox.Show("Lütfen araç türü seçin.");
                cmbTur.Focus();
                return;
            }

            // 3️⃣ Sayısal kontroller
            if (numYil.Value < 1900 || numYil.Value > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Yıl değeri geçersiz.");
                return;
            }

            if (numKm.Value < 0)
            {
                MessageBox.Show("Kilometre negatif olamaz.");
                return;
            }

            if (numKiralamaFiyat.Value <= 0)
            {
                MessageBox.Show("Kiralama fiyatı geçersiz.");
                return;
            }

            if (numSatisFiyat.Value <= 0)
            {
                MessageBox.Show("Satış fiyatı geçersiz.");
                return;
            }

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 4️⃣ ANA ARAÇ KAYDI
                        string sqlArac = @"
                INSERT INTO arac
                (marka, model, yil, kilometre, kiralama_fiyat, satis_fiyat, tur, durum)
                VALUES
                (@m1, @m2, @m3, @m4, @m5, @m6, @m7, 'Müsait')
                RETURNING arac_id";

                        int aracId;
                        using (var cmd = new Npgsql.NpgsqlCommand(sqlArac, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@m1", marka);
                            cmd.Parameters.AddWithValue("@m2", model);
                            cmd.Parameters.AddWithValue("@m3", (int)numYil.Value);
                            cmd.Parameters.AddWithValue("@m4", (int)numKm.Value);
                            cmd.Parameters.AddWithValue("@m5", numKiralamaFiyat.Value);
                            cmd.Parameters.AddWithValue("@m6", numSatisFiyat.Value);
                            cmd.Parameters.AddWithValue("@m7", cmbTur.Text);

                            aracId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 5️⃣ TÜRÜNE GÖRE ALT TABLO
                        if (cmbTur.Text == "Araba")
                        {
                            if (string.IsNullOrWhiteSpace(txtKasaTipi.Text))
                            {
                                MessageBox.Show("Kasa tipi girilmelidir.");
                                tran.Rollback();
                                return;
                            }

                            string sql = "INSERT INTO araba (arac_id, kasa_tipi) VALUES (@id, @k)";
                            using (var cmd = new Npgsql.NpgsqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@id", aracId);
                                cmd.Parameters.AddWithValue("@k", txtKasaTipi.Text.Trim());
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (cmbTur.Text == "Kamyonet")
                        {
                            if (numDingilSayisi.Value <= 0)
                            {
                                MessageBox.Show("Dingil sayısı geçersiz.");
                                tran.Rollback();
                                return;
                            }

                            string sql = "INSERT INTO kamyonet (arac_id, dingil_sayisi) VALUES (@id, @d)";
                            using (var cmd = new Npgsql.NpgsqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@id", aracId);
                                cmd.Parameters.AddWithValue("@d", (int)numDingilSayisi.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (cmbTur.Text == "Motosiklet")
                        {
                            if (numMotorHacmi.Value <= 0)
                            {
                                MessageBox.Show("Motor hacmi geçersiz.");
                                tran.Rollback();
                                return;
                            }

                            string sql = "INSERT INTO motosiklet (arac_id, motor_hacmi) VALUES (@id, @m)";
                            using (var cmd = new Npgsql.NpgsqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@id", aracId);
                                cmd.Parameters.AddWithValue("@m", (int)numMotorHacmi.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        MessageBox.Show("Araç başarıyla eklendi.", "Bilgi");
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

        private void txtSatisFiyat_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Önce hepsini kapat
            pnlAraba.Visible = false;
            pnlKamyonet.Visible = false;
            pnlMotosiklet.Visible = false;

            // Seçilen türe göre aç
            if (cmbTur.Text == "Araba")
                pnlAraba.Visible = true;
            else if (cmbTur.Text == "Kamyonet")
                pnlKamyonet.Visible = true;
            else if (cmbTur.Text == "Motosiklet")
                pnlMotosiklet.Visible = true;
        }
    }
}
