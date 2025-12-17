using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace vtys_proje
{
    public partial class MusteriEkleForm : Form
    {
        public MusteriEkleForm()
        {
            InitializeComponent();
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


          

            if (!emailKontrol.IsMatch(txtEmail.Text))
            {
                MessageBox.Show("Lütfen geçerli bir email adresi girin.");
                return;
            }

            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"INSERT INTO musteri (ad, ehliyet_no, email, telefon)
                       VALUES (@ad, @ehliyet, @email, @telefon)";

                using (var cmd = new Npgsql.NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ad", ad);
                    cmd.Parameters.AddWithValue("@telefon", telefon);
                    cmd.Parameters.AddWithValue("@ehliyet", ehliyet);
                    cmd.Parameters.AddWithValue("@email", email);


                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Müşteri başarıyla eklendi.");
            this.Close();
        }

        private void txtAdSoyad_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAd_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtTelefon_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Sadece rakamlara izin ver
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txtEmail_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Boşluk tamamen yasak
            if (e.KeyChar == ' ')
            {
                e.Handled = true;
                return;
            }

            // Türkçe karakterleri engelle
            string turkce = "şŞıİğĞüÜöÖçÇ";
            if (turkce.Contains(e.KeyChar))
            {
                e.Handled = true;
                return;
            }
        }

        private void txtEhliyet_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Harf + rakam + backspace dışındaki her şeyi engelle
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
    }
}
