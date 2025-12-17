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
    public partial class FormCalisan : Form
    {
        void SubeleriYukle()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT sube_id, ad FROM sube ORDER BY ad";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboSube.DataSource = dt;
                    comboSube.DisplayMember = "ad";
                    comboSube.ValueMember = "sube_id";
                }
            }
        }

        void CalisanlariGetir()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT c.calisan_id, c.ad, c.gorev, c.maas, c.telefon, s.ad AS sube
                       FROM calisan c
                       LEFT JOIN sube s ON s.sube_id = c.sube_id
                       ORDER BY c.ad";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCalisan.DataSource = dt;
                }
            }
        }

        public FormCalisan()
        {
            InitializeComponent();
        }

        private void FormCalisan_Load(object sender, EventArgs e)
        {
            SubeleriYukle();
            CalisanlariGetir();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string gorev = txtGorev.Text.Trim();

            if (string.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Çalışan adı boş olamaz.");
                txtAd.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(telefon) || !telefon.All(char.IsDigit) || telefon.Length < 10)
            {
                MessageBox.Show("Telefon numarası geçersiz.");
                txtTelefon.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(gorev))
            {
                MessageBox.Show("Görev alanı boş olamaz.");
                txtGorev.Focus();
                return;
            }

            if (comboSube.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir şube seçin.");
                comboSube.Focus();
                return;
            }

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO calisan (ad, gorev, maas, sube_id, telefon)
                       VALUES (@ad, @gorev, @maas, @sube, @telefon)";

                using (var cmd = new Npgsql.NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ad", ad);
                    cmd.Parameters.AddWithValue("@telefon", telefon);
                    cmd.Parameters.AddWithValue("@gorev", gorev);
                    cmd.Parameters.AddWithValue("@sube_id", comboSube.SelectedValue);

                    cmd.Parameters.AddWithValue("@maas", (int)numMaas.Value);
                    cmd.Parameters.AddWithValue("@sube", (int)comboSube.SelectedValue);
                    

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Çalışan eklendi!");
            CalisanlariGetir();

            MessageBox.Show("Çalışan eklendi!");
            CalisanlariGetir();
        }
        private int seciliID = -1;
        private void dgvCalisan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            seciliID = Convert.ToInt32(dgvCalisan.Rows[e.RowIndex].Cells["calisan_id"].Value);
            txtAd.Text = dgvCalisan.Rows[e.RowIndex].Cells["ad"].Value.ToString();
            txtGorev.Text = dgvCalisan.Rows[e.RowIndex].Cells["gorev"].Value.ToString();
            numMaas.Value = Convert.ToInt32(dgvCalisan.Rows[e.RowIndex].Cells["maas"].Value);
            txtTelefon.Text = dgvCalisan.Rows[e.RowIndex].Cells["telefon"].Value.ToString();
            comboSube.Text = dgvCalisan.Rows[e.RowIndex].Cells["sube"].Value.ToString();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string gorev = txtGorev.Text.Trim();

            if (string.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Çalışan adı boş olamaz.");
                txtAd.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(telefon) || !telefon.All(char.IsDigit) || telefon.Length < 10)
            {
                MessageBox.Show("Telefon numarası geçersiz.");
                txtTelefon.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(gorev))
            {
                MessageBox.Show("Görev alanı boş olamaz.");
                txtGorev.Focus();
                return;
            }

            if (comboSube.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir şube seçin.");
                comboSube.Focus();
                return;
            }

            if (seciliID < 0)
            {
                MessageBox.Show("Çalışan seçiniz.");
                return;
            }

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                // SQL sorgusundaki parametre isimlerini C# ile aynı yaptım
                string sql = @"UPDATE calisan 
                   SET ad=@ad, gorev=@gorev, maas=@maas, sube_id=@sube_id, telefon=@telefon
                   WHERE calisan_id=@id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    // Parametre isimleri artık yukarıdaki SQL ile birebir aynı
                    cmd.Parameters.AddWithValue("@ad", ad);
                    cmd.Parameters.AddWithValue("@gorev", gorev);
                    cmd.Parameters.AddWithValue("@maas", (int)numMaas.Value); // numMaas'ın int olduğundan emin ol
                    cmd.Parameters.AddWithValue("@sube_id", (int)comboSube.SelectedValue);
                    cmd.Parameters.AddWithValue("@telefon", telefon);

                    // EKSİK OLAN KISIM BURASIYDI:
                    cmd.Parameters.AddWithValue("@id", seciliID);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Çalışan güncellendi!");
            CalisanlariGetir();
        }

        
    }
}
