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
    public partial class FormMotosikletListele : Form
    {
        public FormMotosikletListele()
        {
            InitializeComponent();
        }
        void MotosikletleriGetir()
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
            m.motor_hacmi
        FROM arac a
        JOIN motosiklet m ON m.arac_id = a.arac_id
        WHERE a.tur = 'Motosiklet'
        ORDER BY a.arac_id DESC";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMotosiklet.DataSource = dt;
                }
            }
        }

        private void FormMotosikletListele_Load(object sender, EventArgs e)
        {

            MotosikletleriGetir();

            dgvMotosiklet.Columns["arac_id"].Visible = false;

            dgvMotosiklet.Columns["marka"].HeaderText = "Marka";
            dgvMotosiklet.Columns["model"].HeaderText = "Model";
            dgvMotosiklet.Columns["yil"].HeaderText = "Yıl";
            dgvMotosiklet.Columns["kilometre"].HeaderText = "KM";
            dgvMotosiklet.Columns["kiralama_fiyat"].HeaderText = "Kiralama ₺";
            dgvMotosiklet.Columns["satis_fiyat"].HeaderText = "Satış ₺";
            dgvMotosiklet.Columns["motor_hacmi"].HeaderText = "Motor (cc)";
        }
    }
}
