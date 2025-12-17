using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace vtys_proje
{
    public partial class MusteriDuzenleForm : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int MusteriID { get; set; }

        public MusteriDuzenleForm()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void MusteriDuzenleForm_Load(object sender, EventArgs e)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM musteri WHERE musteri_id = @id";

                using (var cmd = new Npgsql.NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", MusteriID);
                        
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtAd.Text = dr["ad"].ToString();
                            txtEhliyet.Text = dr["ehliyet_no"].ToString();
                            txtEmail.Text = dr["email"].ToString();
                            txtTelefon.Text = dr["telefon"].ToString();
                        }
                    }
                }
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string ehliyet = txtEhliyet.Text.Trim();
            string email = txtEmail.Text.Trim();

            // Ad
            if (string.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Müşteri adı boş olamaz.");
                txtAd.Focus();
                return;
            }

            // Telefon (sadece rakam, 10–11 hane)
            if (string.IsNullOrWhiteSpace(telefon) || !telefon.All(char.IsDigit) || telefon.Length < 10)
            {
                MessageBox.Show("Telefon numarası geçersiz.");
                txtTelefon.Focus();
                return;
            }

            // Ehliyet No
            if (string.IsNullOrWhiteSpace(ehliyet))
            {
                MessageBox.Show("Ehliyet numarası boş olamaz.");
                txtEhliyet.Focus();
                return;
            }

            // Email (opsiyonel ama formatlı)
            if (!string.IsNullOrWhiteSpace(email))
            {
                try
                {
                    var addr = new System.Net.Mail.MailAddress(email);
                }
                catch
                {
                    MessageBox.Show("E-posta formatı geçersiz.");
                    txtEmail.Focus();
                    return;
                }
            }

            var emailKontrol = new System.Text.RegularExpressions.Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

            if (!emailKontrol.IsMatch(txtEmail.Text))
            {
                MessageBox.Show("Lütfen geçerli bir email adresi girin.");
                return;
            }
            if (txtTelefon.Text.Length != 10)
            {
                MessageBox.Show("Telefon numarası 10 haneli olmalıdır.");
                return;
            }

            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"UPDATE musteri 
                   SET ad = @ad,
                       ehliyet_no = @ehliyet,
                       email = @email,
                       telefon = @telefon
                   WHERE musteri_id = @id";

                using (var cmd = new Npgsql.NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", MusteriID);
                    cmd.Parameters.AddWithValue("@ad", ad);
                    cmd.Parameters.AddWithValue("@telefon", telefon);
                    cmd.Parameters.AddWithValue("@ehliyet", ehliyet);
                    cmd.Parameters.AddWithValue("@email", email);


                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Müşteri başarıyla güncellendi!");
            this.Close();

        }

        private void txtTelefon_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTelefon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void txtEhliyet_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void txtEmail_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
                e.Handled = true;

            string turkce = "şŞıİğĞüÜöÖçÇ";
            if (turkce.Contains(e.KeyChar))
                e.Handled = true;
        }
    }
}
