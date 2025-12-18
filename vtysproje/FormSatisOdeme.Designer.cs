namespace vtys_proje
{
    partial class FormSatisOdeme
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbSatis = new ComboBox();
            numMiktar = new NumericUpDown();
            cmbYontem = new ComboBox();
            dtTarih = new DateTimePicker();
            btnKaydet = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtToplamTutar = new TextBox();
            txtKalanBorc = new TextBox();
            ((System.ComponentModel.ISupportInitialize)numMiktar).BeginInit();
            SuspendLayout();
            // 
            // cmbSatis
            // 
            cmbSatis.FormattingEnabled = true;
            cmbSatis.Location = new Point(52, 37);
            cmbSatis.Name = "cmbSatis";
            cmbSatis.Size = new Size(684, 33);
            cmbSatis.TabIndex = 0;
            cmbSatis.SelectedIndexChanged += cmbSatis_SelectedIndexChanged;
            // 
            // numMiktar
            // 
            numMiktar.Location = new Point(54, 138);
            numMiktar.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numMiktar.Name = "numMiktar";
            numMiktar.Size = new Size(180, 31);
            numMiktar.TabIndex = 1;
            // 
            // cmbYontem
            // 
            cmbYontem.FormattingEnabled = true;
            cmbYontem.Location = new Point(54, 253);
            cmbYontem.Name = "cmbYontem";
            cmbYontem.Size = new Size(182, 33);
            cmbYontem.TabIndex = 2;
            // 
            // dtTarih
            // 
            dtTarih.Location = new Point(423, 251);
            dtTarih.Name = "dtTarih";
            dtTarih.Size = new Size(300, 31);
            dtTarih.TabIndex = 3;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(611, 373);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 9);
            label1.Name = "label1";
            label1.Size = new Size(49, 25);
            label1.TabIndex = 5;
            label1.Text = "Satış";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(70, 97);
            label2.Name = "label2";
            label2.Size = new Size(130, 25);
            label2.TabIndex = 6;
            label2.Text = "Ödeme Miktarı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(70, 204);
            label3.Name = "label3";
            label3.Size = new Size(72, 25);
            label3.TabIndex = 7;
            label3.Text = "Yöntem";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(423, 204);
            label4.Name = "label4";
            label4.Size = new Size(116, 25);
            label4.TabIndex = 8;
            label4.Text = "Ödeme Tarihi";
            // 
            // txtToplamTutar
            // 
            txtToplamTutar.Location = new Point(70, 334);
            txtToplamTutar.Name = "txtToplamTutar";
            txtToplamTutar.ReadOnly = true;
            txtToplamTutar.Size = new Size(150, 31);
            txtToplamTutar.TabIndex = 9;
            txtToplamTutar.Text = "Toplam Satış";
            txtToplamTutar.TextChanged += textBox1_TextChanged;
            // 
            // txtKalanBorc
            // 
            txtKalanBorc.Location = new Point(70, 398);
            txtKalanBorc.Name = "txtKalanBorc";
            txtKalanBorc.ReadOnly = true;
            txtKalanBorc.Size = new Size(150, 31);
            txtKalanBorc.TabIndex = 10;
            txtKalanBorc.Text = "Kalan Borç";
            // 
            // FormSatisOdeme
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtKalanBorc);
            Controls.Add(txtToplamTutar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnKaydet);
            Controls.Add(dtTarih);
            Controls.Add(cmbYontem);
            Controls.Add(numMiktar);
            Controls.Add(cmbSatis);
            Name = "FormSatisOdeme";
            Text = "Form Satış Ödeme";
            Load += FormSatisOdeme_Load;
            ((System.ComponentModel.ISupportInitialize)numMiktar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbSatis;
        private NumericUpDown numMiktar;
        private ComboBox cmbYontem;
        private DateTimePicker dtTarih;
        private Button btnKaydet;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtToplamTutar;
        private TextBox txtKalanBorc;
    }
}