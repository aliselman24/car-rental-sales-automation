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
    public partial class FormAracDuzenle : Form
    {

        public int aracId;

        public FormAracDuzenle()
        {
            InitializeComponent();
        }

        private void lblMarka_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void FormAracDuzenle_Load(object sender, EventArgs e)
        {
            cmbTur.Items.Clear();
            cmbTur.Items.Add("Araba");
            cmbTur.Items.Add("Kamyonet");
            cmbTur.Items.Add("Motosiklet");

            // 1️⃣ Panelleri kapat
            panelAraba.Visible = false;
            panelKamyonet.Visible = false;
            panelMotosiklet.Visible = false;

            using (var conn = Database.GetConnection())
            {
                conn.Open();

                // 2️⃣ Ana araç bilgilerini çek
                string sqlArac = @"SELECT marka, model, yil, kilometre,
                                  kiralama_fiyat, satis_fiyat, tur
                           FROM arac WHERE arac_id=@id";

                using (var cmd = new NpgsqlCommand(sqlArac, conn))
                {
                    cmd.Parameters.AddWithValue("@id", aracId);

                    using (var dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            MessageBox.Show("Araç bulunamadı!");
                            Close();
                            return;
                        }

                        txtMarka.Text = dr["marka"].ToString();
                        txtModel.Text = dr["model"].ToString();
                        numYil.Value = Convert.ToInt32(dr["yil"]);
                        numKm.Value = Convert.ToInt32(dr["kilometre"]);
                        numKiralamaFiyat.Value = Convert.ToDecimal(dr["kiralama_fiyat"]);
                        numSatisFiyat.Value = Convert.ToDecimal(dr["satis_fiyat"]);

                        // 🔥 ÖNCE TÜRÜ ATA
                        cmbTur.Text = dr["tur"].ToString();
                    }
                }

                // 3️⃣ ŞİMDİ tür belli → panel aç
                if (cmbTur.Text == "Araba")
                {
                    panelAraba.Visible = true;

                    string sql = "SELECT kasa_tipi FROM araba WHERE arac_id=@id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", aracId);
                        txtKasaTipi.Text = cmd.ExecuteScalar()?.ToString() ?? "";
                    }
                }
                else if (cmbTur.Text == "Kamyonet")
                {
                    panelKamyonet.Visible = true;

                    string sql = "SELECT dingil_sayisi FROM kamyonet WHERE arac_id=@id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", aracId);
                        numDingil.Value = Convert.ToInt32(cmd.ExecuteScalar() ?? 1);
                    }
                }
                else if (cmbTur.Text == "Motosiklet")
                {
                    panelMotosiklet.Visible = true;

                    string sql = "SELECT motor_hacmi FROM motosiklet WHERE arac_id=@id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", aracId);
                        numMotor.Value = Convert.ToInt32(cmd.ExecuteScalar() ?? 50);
                    }
                }
            }

            // 4️⃣ EN SON KİLİTLE
            cmbTur.Enabled = false;


        }

        private void btnGuncelle_Click(object sender, EventArgs e)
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

            // 3️⃣ Sayısal kontroller
            if (numYil.Value < 1900 || numYil.Value > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Yıl değeri geçersiz.");
                numYil.Focus();
                return;
            }

            if (numKm.Value < 0)
            {
                MessageBox.Show("Kilometre negatif olamaz.");
                numKm.Focus();
                return;
            }

            if (numKiralamaFiyat.Value <= 0)
            {
                MessageBox.Show("Kiralama fiyatı geçersiz.");
                numKiralamaFiyat.Focus();
                return;
            }

            if (numSatisFiyat.Value <= 0)
            {
                MessageBox.Show("Satış fiyatı geçersiz.");
                numSatisFiyat.Focus();
                return;
            }

            // 4️⃣ Tür sabit – ama alt alanlar zorunlu
            if (cmbTur.Text == "Araba")
            {
                if (string.IsNullOrWhiteSpace(txtKasaTipi.Text))
                {
                    MessageBox.Show("Kasa tipi girilmelidir.");
                    txtKasaTipi.Focus();
                    return;
                }
            }
            else if (cmbTur.Text == "Kamyonet")
            {
                if (numDingil.Value <= 0)
                {
                    MessageBox.Show("Dingil sayısı geçersiz.");
                    numDingil.Focus();
                    return;
                }
            }
            else if (cmbTur.Text == "Motosiklet")
            {
                if (numMotor.Value <= 0)
                {
                    MessageBox.Show("Motor hacmi geçersiz.");
                    numMotor.Focus();
                    return;
                }
            }

            // 5️⃣ VERİTABANI GÜNCELLEME (TRANSACTION)
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 🔹 ANA ARAÇ TABLOSU
                        string sqlArac = @"
                UPDATE arac SET
                    marka=@m1,
                    model=@m2,
                    yil=@m3,
                    kilometre=@m4,
                    kiralama_fiyat=@m5,
                    satis_fiyat=@m6
                WHERE arac_id=@id";

                        using (var cmd = new Npgsql.NpgsqlCommand(sqlArac, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@m1", marka);
                            cmd.Parameters.AddWithValue("@m2", model);
                            cmd.Parameters.AddWithValue("@m3", (int)numYil.Value);
                            cmd.Parameters.AddWithValue("@m4", (int)numKm.Value);
                            cmd.Parameters.AddWithValue("@m5", numKiralamaFiyat.Value);
                            cmd.Parameters.AddWithValue("@m6", numSatisFiyat.Value);
                            cmd.Parameters.AddWithValue("@id", aracId);
                            cmd.ExecuteNonQuery();
                        }

                        // 🔹 TÜRÜNE GÖRE ALT TABLO
                        if (cmbTur.Text == "Araba")
                        {
                            string sql = "UPDATE araba SET kasa_tipi=@k WHERE arac_id=@id";
                            using (var cmd = new Npgsql.NpgsqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@k", txtKasaTipi.Text.Trim());
                                cmd.Parameters.AddWithValue("@id", aracId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (cmbTur.Text == "Kamyonet")
                        {
                            string sql = "UPDATE kamyonet SET dingil_sayisi=@d WHERE arac_id=@id";
                            using (var cmd = new Npgsql.NpgsqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@d", (int)numDingil.Value);
                                cmd.Parameters.AddWithValue("@id", aracId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (cmbTur.Text == "Motosiklet")
                        {
                            string sql = "UPDATE motosiklet SET motor_hacmi=@m WHERE arac_id=@id";
                            using (var cmd = new Npgsql.NpgsqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@m", (int)numMotor.Value);
                                cmd.Parameters.AddWithValue("@id", aracId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        MessageBox.Show("Araç bilgileri güncellendi.", "Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        private void numFiyat_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Önce hepsini kapat
            panelAraba.Visible = false;
            panelKamyonet.Visible = false;
            panelMotosiklet.Visible = false;

            if (cmbTur.Text == "Araba")
            {
                panelAraba.Visible = true;
            }
            else if (cmbTur.Text == "Kamyonet")
            {
                panelKamyonet.Visible = true;
            }
            else if (cmbTur.Text == "Motosiklet")
            {
                panelMotosiklet.Visible = true;
            }
        }
    }
}
