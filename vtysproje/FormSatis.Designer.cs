namespace vtys_proje
{
    partial class FormSatis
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
            cmbMusteriSatis = new ComboBox();
            cmbAracSatis = new ComboBox();
            cmbCalisanSatis = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtSatisFiyat = new TextBox();
            btnSatisYap = new Button();
            label4 = new Label();
            dtSatisTarihi = new DateTimePicker();
            label5 = new Label();
            SuspendLayout();
            // 
            // cmbMusteriSatis
            // 
            cmbMusteriSatis.FormattingEnabled = true;
            cmbMusteriSatis.Location = new Point(69, 67);
            cmbMusteriSatis.Name = "cmbMusteriSatis";
            cmbMusteriSatis.Size = new Size(227, 33);
            cmbMusteriSatis.TabIndex = 0;
            // 
            // cmbAracSatis
            // 
            cmbAracSatis.FormattingEnabled = true;
            cmbAracSatis.Location = new Point(69, 176);
            cmbAracSatis.Name = "cmbAracSatis";
            cmbAracSatis.Size = new Size(227, 33);
            cmbAracSatis.TabIndex = 1;
            cmbAracSatis.SelectedIndexChanged += cmbAracSatis_SelectedIndexChanged;
            // 
            // cmbCalisanSatis
            // 
            cmbCalisanSatis.FormattingEnabled = true;
            cmbCalisanSatis.Location = new Point(69, 306);
            cmbCalisanSatis.Name = "cmbCalisanSatis";
            cmbCalisanSatis.Size = new Size(227, 33);
            cmbCalisanSatis.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(69, 23);
            label1.Name = "label1";
            label1.Size = new Size(71, 25);
            label1.TabIndex = 3;
            label1.Text = "Müşteri";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(69, 124);
            label2.Name = "label2";
            label2.Size = new Size(47, 25);
            label2.TabIndex = 4;
            label2.Text = "Araç";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(69, 249);
            label3.Name = "label3";
            label3.Size = new Size(67, 25);
            label3.TabIndex = 5;
            label3.Text = "Çalışan";
            // 
            // txtSatisFiyat
            // 
            txtSatisFiyat.Location = new Point(405, 69);
            txtSatisFiyat.Name = "txtSatisFiyat";
            txtSatisFiyat.ReadOnly = true;
            txtSatisFiyat.Size = new Size(232, 31);
            txtSatisFiyat.TabIndex = 6;
            txtSatisFiyat.TextChanged += txtSatisFiyat_TextChanged;
            // 
            // btnSatisYap
            // 
            btnSatisYap.Location = new Point(472, 306);
            btnSatisYap.Name = "btnSatisYap";
            btnSatisYap.Size = new Size(112, 34);
            btnSatisYap.TabIndex = 7;
            btnSatisYap.Text = "Satış Yap";
            btnSatisYap.UseVisualStyleBackColor = true;
            btnSatisYap.Click += btnSatisYap_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(405, 23);
            label4.Name = "label4";
            label4.Size = new Size(95, 25);
            label4.TabIndex = 8;
            label4.Text = "Satış Fiyatı";
            // 
            // dtSatisTarihi
            // 
            dtSatisTarihi.Location = new Point(405, 174);
            dtSatisTarihi.Name = "dtSatisTarihi";
            dtSatisTarihi.Size = new Size(300, 31);
            dtSatisTarihi.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(405, 124);
            label5.Name = "label5";
            label5.Size = new Size(94, 25);
            label5.TabIndex = 10;
            label5.Text = "Satış Tarihi";
            // 
            // FormSatis
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(dtSatisTarihi);
            Controls.Add(label4);
            Controls.Add(btnSatisYap);
            Controls.Add(txtSatisFiyat);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbCalisanSatis);
            Controls.Add(cmbAracSatis);
            Controls.Add(cmbMusteriSatis);
            Name = "FormSatis";
            Text = "Satış";
            Load += FormSatis_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbMusteriSatis;
        private ComboBox cmbAracSatis;
        private ComboBox cmbCalisanSatis;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtSatisFiyat;
        private Button btnSatisYap;
        private Label label4;
        private DateTimePicker dtSatisTarihi;
        private Label label5;
    }
}