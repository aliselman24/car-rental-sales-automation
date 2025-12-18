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
    public partial class FormArabaListele : Form
    {
        public FormArabaListele()
        {
            InitializeComponent();
        }

        private void FormArabaListele_Load(object sender, EventArgs e)
        {
            ArabalariGetir();

            dgvAraba.Columns["arac_id"].Visible = false;

            dgvAraba.Columns["marka"].HeaderText = "Marka";
            dgvAraba.Columns["model"].HeaderText = "Model";
            dgvAraba.Columns["yil"].HeaderText = "Yıl";
            dgvAraba.Columns["kilometre"].HeaderText = "KM";
            dgvAraba.Columns["kiralama_fiyat"].HeaderText = "Kiralama ₺";
            dgvAraba.Columns["satis_fiyat"].HeaderText = "Satış ₺";
            dgvAraba.Columns["kasa_tipi"].HeaderText = "Kasa Tipi";
        }
        void ArabalariGetir()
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
            ar.kasa_tipi
        FROM arac a
        JOIN araba ar ON ar.arac_id = a.arac_id
        WHERE a.tur = 'Araba'
        ORDER BY a.arac_id DESC";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvAraba.DataSource = dt;
                }
            }
        }

    }
}
