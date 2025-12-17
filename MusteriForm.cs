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
    public partial class MusteriForm : Form
    {
        void MusterileriGetir()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM musteri ORDER BY musteri_id";

                NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridMusteri.DataSource = dt;
            }
        }

        public MusteriForm()
        {
            InitializeComponent();
        }

        private void MusteriForm_Load(object sender, EventArgs e)
        {
            MusterileriGetir();
        }

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {

            MusteriEkleForm frm = new MusteriEkleForm();
            frm.ShowDialog();
            MusterileriGetir();
        }

        private void dataGridMusteri_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int id = Convert.ToInt32(dataGridMusteri.Rows[e.RowIndex].Cells["musteri_id"].Value);

                MusteriDuzenleForm frm = new MusteriDuzenleForm();
                frm.MusteriID = id;
                frm.ShowDialog();

                MusterileriGetir();  // listeyi yenile
            }
        }

        private void btnMusteriDuzenle_Click(object sender, EventArgs e)
        {
            // 1) Tablo üzerinde satır seçilmiş mi?
            if (dataGridMusteri.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen düzenlemek için bir müşteri seçin.");
                return;
            }

            // 2) Seçili satırdan musteri_id'yi al
            int id = Convert.ToInt32(
                dataGridMusteri.SelectedRows[0].Cells["musteri_id"].Value
            );

            // 3) Düzenleme formunu aç ve ID’yi gönder
            MusteriDuzenleForm frm = new MusteriDuzenleForm();
            frm.MusteriID = id;     // <<< BURASI ÖNEMLİ
            frm.ShowDialog();

            // 4) Form kapandıktan sonra listeyi yenile
            MusterileriGetir();
        }

    }
}
