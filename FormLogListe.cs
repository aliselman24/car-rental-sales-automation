using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace vtys_proje
{
    public partial class FormLogListe : Form
    {
        public FormLogListe()
        {
            InitializeComponent();
        }
        void LoglariGetir()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        tarih,
                        islem,
                        aciklama
                    FROM logkayit
                    ORDER BY tarih DESC";

                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvLog.DataSource = dt;
                }
                dgvLog.Columns["tarih"].HeaderText = "Tarih";
                dgvLog.Columns["islem"].HeaderText = "İşlem";
                dgvLog.Columns["aciklama"].HeaderText = "Açıklama";
            }
        }
        private void FormLogListe_Load(object sender, EventArgs e)
        {
            LoglariGetir();
        }
    }
}
