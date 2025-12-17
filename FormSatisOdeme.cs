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
    public partial class FormSatisOdeme : Form
    {
        public FormSatisOdeme()
        {
            InitializeComponent();
        }
        void SatislariYukle()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
        SELECT 
            s.satis_id,
            ('#' || s.satis_id || ' - ' || m.ad || ' - ' || a.marka || ' ' || a.model) AS aciklama
        FROM satis s
        JOIN musteri m ON m.musteri_id = s.musteri_id
        JOIN arac a ON a.arac_id = s.arac_id
        ORDER BY s.satis_id DESC";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbSatis.DataSource = dt;
                    cmbSatis.DisplayMember = "aciklama";
                    cmbSatis.ValueMember = "satis_id";
                }
            }
        }

        private void FormSatisOdeme_Load(object sender, EventArgs e)
        {
            SatislariYukle();

            cmbYontem.Items.Clear();
            cmbYontem.Items.Add("Nakit");
            cmbYontem.Items.Add("Kredi Kartı");
            cmbYontem.Items.Add("Havale / EFT");
            cmbYontem.SelectedIndex = 0;

            dtTarih.Value = DateTime.Today;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            decimal kalan = Convert.ToDecimal(txtKalanBorc.Text);
            if (numMiktar.Value > kalan)
            {
                MessageBox.Show("Ödeme tutarı kalan borçtan fazla olamaz.");
                return;
            }

            if (cmbSatis.SelectedValue == null)
            {
                MessageBox.Show("Satış seçin.");
                return;
            }

            if (numMiktar.Value <= 0)
            {
                MessageBox.Show("Ödeme tutarı geçersiz.");
                return;
            }

            int satisId = Convert.ToInt32(cmbSatis.SelectedValue);
            decimal miktar = numMiktar.Value;
            DateTime tarih = dtTarih.Value.Date;
            string yontem = cmbYontem.Text;

            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
        INSERT INTO satisodeme
        (satis_id, miktar, odeme_tarihi, yontem)
        VALUES (@s, @m, @t, @y)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@s", satisId);
                    cmd.Parameters.AddWithValue("@m", miktar);
                    cmd.Parameters.AddWithValue("@t", tarih);
                    cmd.Parameters.AddWithValue("@y", yontem);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Satış ödemesi kaydedildi.");
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbSatis_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSatis.SelectedItem == null) return;

            int satisId = Convert.ToInt32(
                ((DataRowView)cmbSatis.SelectedItem)["satis_id"]);

            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
        SELECT 
            s.satis_fiyati,
            s.satis_fiyati - COALESCE(SUM(o.miktar), 0) AS kalan
        FROM satis s
        LEFT JOIN satisodeme o ON o.satis_id = s.satis_id
        WHERE s.satis_id = @id
        GROUP BY s.satis_fiyati";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", satisId);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtToplamTutar.Text = dr["satis_fiyati"].ToString();
                            txtKalanBorc.Text = dr["kalan"].ToString();
                        }
                    }
                }
            }
        }
    }
}
