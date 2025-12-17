namespace vtys_proje
{
    partial class KiralamaForm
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
            label1 = new Label();
            cmbMusteri = new ComboBox();
            label2 = new Label();
            cmbArac = new ComboBox();
            label3 = new Label();
            dtBaslangic = new DateTimePicker();
            dtBitis = new DateTimePicker();
            label4 = new Label();
            label5 = new Label();
            txtToplamUcret = new TextBox();
            btnKaydet = new Button();
            label6 = new Label();
            cmbCalisan = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 41);
            label1.Name = "label1";
            label1.Size = new Size(71, 25);
            label1.TabIndex = 0;
            label1.Text = "Müşteri";
            // 
            // cmbMusteri
            // 
            cmbMusteri.FormattingEnabled = true;
            cmbMusteri.Location = new Point(32, 85);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(182, 33);
            cmbMusteri.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 164);
            label2.Name = "label2";
            label2.Size = new Size(47, 25);
            label2.TabIndex = 2;
            label2.Text = "Araç";
            // 
            // cmbArac
            // 
            cmbArac.FormattingEnabled = true;
            cmbArac.Location = new Point(32, 208);
            cmbArac.Name = "cmbArac";
            cmbArac.Size = new Size(182, 33);
            cmbArac.TabIndex = 3;
            cmbArac.SelectedIndexChanged += cmbArac_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 305);
            label3.Name = "label3";
            label3.Size = new Size(130, 25);
            label3.TabIndex = 4;
            label3.Text = "Başlangıç Tarihi";
            // 
            // dtBaslangic
            // 
            dtBaslangic.Location = new Point(32, 358);
            dtBaslangic.Name = "dtBaslangic";
            dtBaslangic.Size = new Size(300, 31);
            dtBaslangic.TabIndex = 5;
            dtBaslangic.ValueChanged += dtBaslangic_ValueChanged;
            // 
            // dtBitis
            // 
            dtBitis.Location = new Point(374, 358);
            dtBitis.Name = "dtBitis";
            dtBitis.Size = new Size(300, 31);
            dtBitis.TabIndex = 6;
            dtBitis.ValueChanged += dtBitis_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(387, 305);
            label4.Name = "label4";
            label4.Size = new Size(89, 25);
            label4.TabIndex = 7;
            label4.Text = "Bitiş Tarihi";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(315, 164);
            label5.Name = "label5";
            label5.Size = new Size(116, 25);
            label5.TabIndex = 8;
            label5.Text = "Toplam Ücret";
            // 
            // txtToplamUcret
            // 
            txtToplamUcret.Enabled = false;
            txtToplamUcret.Location = new Point(315, 208);
            txtToplamUcret.Name = "txtToplamUcret";
            txtToplamUcret.Size = new Size(182, 31);
            txtToplamUcret.TabIndex = 9;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(595, 208);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(161, 34);
            btnKaydet.TabIndex = 10;
            btnKaydet.Text = "Kiralama Yap";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(315, 41);
            label6.Name = "label6";
            label6.Size = new Size(67, 25);
            label6.TabIndex = 11;
            label6.Text = "Çalışan";
            // 
            // cmbCalisan
            // 
            cmbCalisan.FormattingEnabled = true;
            cmbCalisan.Location = new Point(315, 85);
            cmbCalisan.Name = "cmbCalisan";
            cmbCalisan.Size = new Size(182, 33);
            cmbCalisan.TabIndex = 12;
            // 
            // KiralamaForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbCalisan);
            Controls.Add(label6);
            Controls.Add(btnKaydet);
            Controls.Add(txtToplamUcret);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(dtBitis);
            Controls.Add(dtBaslangic);
            Controls.Add(label3);
            Controls.Add(cmbArac);
            Controls.Add(label2);
            Controls.Add(cmbMusteri);
            Controls.Add(label1);
            Name = "KiralamaForm";
            Text = "Kiralama Form";
            Load += KiralamaForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbMusteri;
        private Label label2;
        private ComboBox cmbArac;
        private Label label3;
        private DateTimePicker dtBaslangic;
        private DateTimePicker dtBitis;
        private Label label4;
        private Label label5;
        private TextBox txtToplamUcret;
        private Button btnKaydet;
        private Label label6;
        private ComboBox cmbCalisan;
    }
}