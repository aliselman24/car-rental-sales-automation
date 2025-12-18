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
    public partial class ŞubeForm : Form
    {
        public ŞubeForm()
        {
            InitializeComponent();
        }
        void SubeleriGetir()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = "SELECT sube_id, ad FROM sube ORDER BY ad";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSube.DataSource = dt;
                }
            }
        }
        private void ŞubeForm_Load(object sender, EventArgs e)
        {
            SubeleriGetir();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string subeAd = txtSubeAd.Text.Trim();
            

            if (string.IsNullOrWhiteSpace(subeAd))
            {
                MessageBox.Show("Şube adı boş olamaz.");
                txtSubeAd.Focus();
                return;
            }

            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"INSERT INTO sube (ad) VALUES (@ad)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ad", txtSubeAd.Text);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Şube eklendi!");
            SubeleriGetir();
        }
        int seciliID = -1;
        private void dgvSube_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            seciliID = Convert.ToInt32(dgvSube.Rows[e.RowIndex].Cells["sube_id"].Value);
            txtSubeAd.Text = dgvSube.Rows[e.RowIndex].Cells["ad"].Value.ToString();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliID < 0)
            {
                MessageBox.Show("Lütfen bir şube seçiniz.");
                return;
            }

            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"UPDATE sube SET ad=@ad WHERE sube_id=@id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ad", txtSubeAd.Text);
                    cmd.Parameters.AddWithValue("@id", seciliID);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Şube güncellendi!");
            SubeleriGetir();
        }

        
    }
}
