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
    public partial class FormSatisListesi : Form
    {
        public FormSatisListesi()
        {
            InitializeComponent();
        }
        void SatislariGetir()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
                SELECT 
                    s.satis_id,
                    m.ad AS musteri,
                    a.marka || ' ' || a.model AS arac,
                    s.satis_fiyati,
                    s.satis_tarihi,
                    COALESCE(SUM(o.miktar), 0) AS odenen,
                    (s.satis_fiyati - COALESCE(SUM(o.miktar), 0)) AS kalan_borc
                FROM satis s
                JOIN musteri m ON m.musteri_id = s.musteri_id
                JOIN arac a ON a.arac_id = s.arac_id
                LEFT JOIN satisodeme o ON o.satis_id = s.satis_id
                GROUP BY 
                    s.satis_id, 
                    m.ad, 
                    a.marka, 
                    a.model, 
                    s.satis_fiyati, 
                    s.satis_tarihi
                ORDER BY s.satis_id DESC";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSatis.DataSource = dt;
                }
            }
        }

        private void dgvSatis_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormSatisListesi_Load(object sender, EventArgs e)
        {
            SatislariGetir();

            dgvSatis.Columns["satis_id"].Visible = false;
            dgvSatis.Columns["kalan_borc"].HeaderText = "Kalan Borç (₺)";
        }
    }
}
