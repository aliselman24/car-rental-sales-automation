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
    public partial class FormKamyonetListele : Form
    {
        public FormKamyonetListele()
        {
            InitializeComponent();
        }
        void KamyonetleriGetir()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
        SELECT 
            a.arac_id,
            a.marka,
            a.model,
            a.yil,
            a.kilometre,
            a.kiralama_fiyat,
            a.satis_fiyat,
            k.dingil_sayisi
        FROM arac a
        JOIN kamyonet k ON k.arac_id = a.arac_id
        WHERE a.tur = 'Kamyonet'
        ORDER BY a.arac_id DESC";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvKamyonet.DataSource = dt;
                }
            }
        }

        private void FormKamyonetListele_Load(object sender, EventArgs e)
        {
            KamyonetleriGetir();

            dgvKamyonet.Columns["arac_id"].Visible = false;

            dgvKamyonet.Columns["marka"].HeaderText = "Marka";
            dgvKamyonet.Columns["model"].HeaderText = "Model";
            dgvKamyonet.Columns["yil"].HeaderText = "Yıl";
            dgvKamyonet.Columns["kilometre"].HeaderText = "KM";
            dgvKamyonet.Columns["kiralama_fiyat"].HeaderText = "Kiralama ₺";
            dgvKamyonet.Columns["satis_fiyat"].HeaderText = "Satış ₺";
            dgvKamyonet.Columns["dingil_sayisi"].HeaderText = "Dingil Sayısı";
        }
    }
}
