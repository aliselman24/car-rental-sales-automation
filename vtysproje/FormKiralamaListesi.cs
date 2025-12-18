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
    public partial class FormKiralamaListesi : Form
    {
        public FormKiralamaListesi()
        {
            InitializeComponent();
        }
        void KiralamalariGetir()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT k.kiralama_id,
                   k.arac_id,
                   m.ad AS musteri,
                   a.marka || ' ' || a.model AS arac,
                   k.baslangic_tarihi,
                   k.bitis_tarihi,
                   k.toplam_ucret,
                   COALESCE(SUM(o.miktar), 0) AS odenen,
                   (k.toplam_ucret - COALESCE(SUM(o.miktar), 0)) AS kalan_borc,
                   k.durum,
                   k.teslim_durum
                   
            FROM kiralama k
            JOIN musteri m ON k.musteri_id = m.musteri_id
            JOIN arac a ON k.arac_id = a.arac_id
            LEFT JOIN kiralamaodeme o ON o.kiralama_id = k.kiralama_id
            GROUP BY k.kiralama_id, m.ad, a.marka, a.model
            ORDER BY k.kiralama_id DESC";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvKiralama.DataSource = dt;
                }
            }
        }

        private void FormKiralamaListesi_Load(object sender, EventArgs e)
        {

            
            dgvKiralama.AutoGenerateColumns = true;

            KiralamalariGetir();

            // Teslim Et buton sütunu daha önce eklendiyse tekrar ekleme
            if (!dgvKiralama.Columns.Contains("islem"))
            {
                DataGridViewButtonColumn teslimBtn = new DataGridViewButtonColumn();
                teslimBtn.HeaderText = "İşlem";
                teslimBtn.Name = "islem";
                teslimBtn.Text = "Teslim Et";
                teslimBtn.UseColumnTextForButtonValue = true;

                dgvKiralama.Columns.Add(teslimBtn);
            }

            // Başlıklar (kolonlar geldikten sonra)
            if (dgvKiralama.Columns.Contains("kalan_borc"))
                dgvKiralama.Columns["kalan_borc"].HeaderText = "Kalan Borç (₺)";

            if (dgvKiralama.Columns.Contains("teslim_durum"))
                dgvKiralama.Columns["teslim_durum"].HeaderText = "Teslim Durumu";

            // Gizle
            if (dgvKiralama.Columns.Contains("kiralama_id"))
                dgvKiralama.Columns["kiralama_id"].Visible = false;

            if (dgvKiralama.Columns.Contains("arac_id"))
                dgvKiralama.Columns["arac_id"].Visible = false;
        }

        
        void TeslimEt(int kiralamaId, int aracId)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1️⃣ Zaten teslim edilmiş mi?
                        string kontrolSql = @"SELECT teslim_durum 
                                      FROM kiralama 
                                      WHERE kiralama_id = @id";

                        using (var kontrolCmd = new NpgsqlCommand(kontrolSql, conn, tran))
                        {
                            kontrolCmd.Parameters.AddWithValue("@id", kiralamaId);
                            string teslimDurum = kontrolCmd.ExecuteScalar()?.ToString();

                            if (teslimDurum == "Teslim Edildi")
                            {
                                MessageBox.Show("Bu araç zaten teslim edilmiş.");
                                tran.Rollback();
                                return;
                            }
                        }

                        // 2️⃣ Kiralamayı teslim edildi yap
                        string sql1 = @"UPDATE kiralama 
                                SET teslim_durum = 'Teslim Edildi'
                                WHERE kiralama_id = @id";

                        using (var cmd1 = new NpgsqlCommand(sql1, conn, tran))
                        {
                            cmd1.Parameters.AddWithValue("@id", kiralamaId);
                            cmd1.ExecuteNonQuery();
                        }

                        // 3️⃣ Aracı müsait yap
                        string sql2 = @"UPDATE arac 
                                SET durum = 'Müsait' 
                                WHERE arac_id = @a";

                        using (var cmd2 = new NpgsqlCommand(sql2, conn, tran))
                        {
                            cmd2.Parameters.AddWithValue("@a", aracId);
                            cmd2.ExecuteNonQuery();
                        }
                        Database.LogEkle(
                         "Teslim",
                         $"Kiralama ID {kiralamaId} teslim edildi"
                            );

                        tran.Commit();
                        MessageBox.Show("Araç teslim edildi.");
                        KiralamalariGetir();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("Hata: " + ex.Message);
                    }
                }
            }
        }


        private void dgvKiralama_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvKiralama.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                string teslimDurum = dgvKiralama.Rows[e.RowIndex]
                    .Cells["teslim_durum"].Value.ToString();

                if (teslimDurum == "Teslim Edildi")
                {
                    MessageBox.Show("Bu kiralama zaten teslim edilmiş.");
                    return;
                }

                decimal kalanBorc = Convert.ToDecimal(
                    dgvKiralama.Rows[e.RowIndex].Cells["kalan_borc"].Value);

                if (kalanBorc > 0)
                {
                    MessageBox.Show("Borç bitmeden araç teslim edilemez!");
                    return;
                }

                int kiralamaId = Convert.ToInt32(
                    dgvKiralama.Rows[e.RowIndex].Cells["kiralama_id"].Value);

                int aracId = Convert.ToInt32(
                    dgvKiralama.Rows[e.RowIndex].Cells["arac_id"].Value);

                TeslimEt(kiralamaId, aracId);
            }
        }

        private void dgvKiralama_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        
    }
}
