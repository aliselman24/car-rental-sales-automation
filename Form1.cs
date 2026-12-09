using Npgsql;
using System.Data;

namespace vtys_proje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        void AraclariGetir()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM arac ORDER BY arac_id";

                NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvArac.DataSource = dt;
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            AraclariGetir();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            AraclariGetir();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            z frm = new z();
            frm.ShowDialog();
            AraclariGetir(); // yeni araç eklendikten sonra listeyi yenile
        }



        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (dgvArac.SelectedRows.Count == 0)
            {
                MessageBox.Show("Düzenlemek için bir araç seçin.");
                return;
            }

            int id = Convert.ToInt32(dgvArac.SelectedRows[0].Cells["arac_id"].Value);

            FormAracDuzenle frm = new FormAracDuzenle();
            frm.aracId = id;
            frm.ShowDialog();

            AraclariGetir(); // Güncellemeden sonra liste yenilensin
        }

        private void btnMusteriIslemleri_Click(object sender, EventArgs e)
        {
            MusteriForm frm = new MusteriForm();
            frm.ShowDialog();
        }

        private void btnKiralamaOdeme_Click(object sender, EventArgs e)
        {
            KiralamaOdemeForm frm = new KiralamaOdemeForm();
            frm.ShowDialog();
        }

        private void btnKiralama_Click(object sender, EventArgs e)
        {
            KiralamaForm frm = new KiralamaForm();
            frm.ShowDialog();
        }

        private void btnCalisan_Click(object sender, EventArgs e)
        {
            FormCalisan frm = new FormCalisan();
            frm.ShowDialog();
        }

        private void btnSube_Click(object sender, EventArgs e)
        {
            ŞubeForm f = new ŞubeForm();
            f.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormKiralamaListesi fk = new FormKiralamaListesi();
            fk.ShowDialog();
        }

        private void btnSatis_Click(object sender, EventArgs e)
        {
            FormSatis fs = new FormSatis();
            fs.ShowDialog();
        }

        private void btnSatisListele_Click(object sender, EventArgs e)
        {
            FormSatisListesi frm = new FormSatisListesi();
            frm.ShowDialog();
        }

        private void btnSatisOdeme_Click(object sender, EventArgs e)
        {
            FormSatisOdeme frm = new FormSatisOdeme();
            frm.ShowDialog();
        }

        private void btnPasifYap_Click(object sender, EventArgs e)
        {
            if (dgvArac.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir araç seçin.");
                return;
            }

            int aracId = Convert.ToInt32(
                dgvArac.SelectedRows[0].Cells["arac_id"].Value);

            string mevcutDurum =
                dgvArac.SelectedRows[0].Cells["durum"].Value.ToString();
            if (dgvArac.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir araç seçin.");
                return;
            }


            string durum = dgvArac.SelectedRows[0].Cells["durum"].Value.ToString();

            if (durum == "Kirada" || durum == "Satıldı")
            {
                MessageBox.Show("Kirada veya satılmış araç pasif yapılamaz.");
                return;
            }

            if (durum == "Pasif")
            {
                MessageBox.Show("Araç zaten pasif.");
                return;
            }

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE arac SET durum='Pasif' WHERE arac_id=@id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", aracId);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Araç pasif yapıldı.");
            AraclariGetir(); // listeyi yenile

        }

        private void btnAktifYap_Click(object sender, EventArgs e)
        {
            if (dgvArac.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir araç seçin.");
                return;
            }

            int aracId = Convert.ToInt32(
                dgvArac.SelectedRows[0].Cells["arac_id"].Value);

            string mevcutDurum =
                dgvArac.SelectedRows[0].Cells["durum"].Value.ToString();
            if (dgvArac.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir araç seçin.");
                return;
            }


            string durum = dgvArac.SelectedRows[0].Cells["durum"].Value.ToString();

            if (durum != "Pasif")
            {
                MessageBox.Show("Sadece pasif araçlar aktifleştirilebilir.");
                return;
            }

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE arac SET durum='Müsait' WHERE arac_id=@id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", aracId);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Araç tekrar müsait yapıldı.");
            AraclariGetir(); // listeyi yenile

        }

        private void btnLogKayitlari_Click(object sender, EventArgs e)
        {
            FormLogListe frm = new FormLogListe();
            frm.ShowDialog();
        }

        private void btnArabaListele_Click(object sender, EventArgs e)
        {
            new FormArabaListele().ShowDialog();
        }

        private void btnMotosikletListele_Click(object sender, EventArgs e)
        {
            new FormMotosikletListele().ShowDialog();
        }

        private void btnKamyonetListele_Click(object sender, EventArgs e)
        {
            new FormKamyonetListele().ShowDialog();
        }
    }
}
