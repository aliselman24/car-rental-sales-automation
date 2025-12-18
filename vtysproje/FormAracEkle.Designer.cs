namespace vtys_proje
{
    partial class z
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
            txtMarka = new TextBox();
            txtModel = new TextBox();
            label2 = new Label();
            label3 = new Label();
            numYil = new NumericUpDown();
            numKm = new NumericUpDown();
            numKiralamaFiyat = new NumericUpDown();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            cmbTur = new ComboBox();
            btnKaydet = new Button();
            label7 = new Label();
            numSatisFiyat = new NumericUpDown();
            pnlAraba = new Panel();
            label8 = new Label();
            txtKasaTipi = new TextBox();
            pnlKamyonet = new Panel();
            label9 = new Label();
            numDingilSayisi = new NumericUpDown();
            pnlMotosiklet = new Panel();
            label10 = new Label();
            numMotorHacmi = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numYil).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numKm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numKiralamaFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSatisFiyat).BeginInit();
            pnlAraba.SuspendLayout();
            pnlKamyonet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDingilSayisi).BeginInit();
            pnlMotosiklet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMotorHacmi).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 0);
            label1.Name = "label1";
            label1.Size = new Size(61, 25);
            label1.TabIndex = 0;
            label1.Text = "Marka";
            // 
            // txtMarka
            // 
            txtMarka.Location = new Point(12, 28);
            txtMarka.Name = "txtMarka";
            txtMarka.Size = new Size(150, 31);
            txtMarka.TabIndex = 1;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(12, 120);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(150, 31);
            txtModel.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 92);
            label2.Name = "label2";
            label2.Size = new Size(63, 25);
            label2.TabIndex = 3;
            label2.Text = "Model";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 197);
            label3.Name = "label3";
            label3.Size = new Size(30, 25);
            label3.TabIndex = 4;
            label3.Text = "Yıl";
            // 
            // numYil
            // 
            numYil.Location = new Point(12, 253);
            numYil.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numYil.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numYil.Name = "numYil";
            numYil.Size = new Size(180, 31);
            numYil.TabIndex = 5;
            numYil.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // numKm
            // 
            numKm.Location = new Point(330, 121);
            numKm.Maximum = new decimal(new int[] { 1215752192, 23, 0, 0 });
            numKm.Name = "numKm";
            numKm.Size = new Size(180, 31);
            numKm.TabIndex = 6;
            // 
            // numKiralamaFiyat
            // 
            numKiralamaFiyat.Location = new Point(12, 393);
            numKiralamaFiyat.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            numKiralamaFiyat.Name = "numKiralamaFiyat";
            numKiralamaFiyat.Size = new Size(180, 31);
            numKiralamaFiyat.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(330, 92);
            label4.Name = "label4";
            label4.Size = new Size(87, 25);
            label4.TabIndex = 8;
            label4.Text = "Kilometre";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 354);
            label5.Name = "label5";
            label5.Size = new Size(125, 25);
            label5.TabIndex = 9;
            label5.Text = "Kiralama Fiyatı";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(330, 9);
            label6.Name = "label6";
            label6.Size = new Size(37, 25);
            label6.TabIndex = 10;
            label6.Text = "Tür";
            // 
            // cmbTur
            // 
            cmbTur.FormattingEnabled = true;
            cmbTur.Location = new Point(330, 37);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(182, 33);
            cmbTur.TabIndex = 11;
            cmbTur.SelectedIndexChanged += cmbTur_SelectedIndexChanged;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(398, 354);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 12;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(330, 208);
            label7.Name = "label7";
            label7.Size = new Size(95, 25);
            label7.TabIndex = 13;
            label7.Text = "Satış Fiyatı";
            // 
            // numSatisFiyat
            // 
            numSatisFiyat.Location = new Point(330, 253);
            numSatisFiyat.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            numSatisFiyat.Name = "numSatisFiyat";
            numSatisFiyat.Size = new Size(180, 31);
            numSatisFiyat.TabIndex = 14;
            numSatisFiyat.ValueChanged += txtSatisFiyat_ValueChanged;
            // 
            // pnlAraba
            // 
            pnlAraba.Controls.Add(label8);
            pnlAraba.Controls.Add(txtKasaTipi);
            pnlAraba.Location = new Point(592, 28);
            pnlAraba.Name = "pnlAraba";
            pnlAraba.Size = new Size(300, 150);
            pnlAraba.TabIndex = 15;
            pnlAraba.Paint += panel1_Paint;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(111, 44);
            label8.Name = "label8";
            label8.Size = new Size(78, 25);
            label8.TabIndex = 1;
            label8.Text = "Kasa tipi";
            // 
            // txtKasaTipi
            // 
            txtKasaTipi.Location = new Point(73, 79);
            txtKasaTipi.Name = "txtKasaTipi";
            txtKasaTipi.Size = new Size(150, 31);
            txtKasaTipi.TabIndex = 0;
            // 
            // pnlKamyonet
            // 
            pnlKamyonet.Controls.Add(label9);
            pnlKamyonet.Controls.Add(numDingilSayisi);
            pnlKamyonet.Location = new Point(592, 184);
            pnlKamyonet.Name = "pnlKamyonet";
            pnlKamyonet.Size = new Size(300, 150);
            pnlKamyonet.TabIndex = 16;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(100, 53);
            label9.Name = "label9";
            label9.Size = new Size(107, 25);
            label9.TabIndex = 1;
            label9.Text = "Dingil Sayısı";
            // 
            // numDingilSayisi
            // 
            numDingilSayisi.Location = new Point(69, 81);
            numDingilSayisi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDingilSayisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDingilSayisi.Name = "numDingilSayisi";
            numDingilSayisi.Size = new Size(180, 31);
            numDingilSayisi.TabIndex = 0;
            numDingilSayisi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // pnlMotosiklet
            // 
            pnlMotosiklet.Controls.Add(label10);
            pnlMotosiklet.Controls.Add(numMotorHacmi);
            pnlMotosiklet.Location = new Point(592, 340);
            pnlMotosiklet.Name = "pnlMotosiklet";
            pnlMotosiklet.Size = new Size(300, 150);
            pnlMotosiklet.TabIndex = 17;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(75, 40);
            label10.Name = "label10";
            label10.Size = new Size(148, 25);
            label10.TabIndex = 1;
            label10.Text = "Motor Hacmi (cc)";
            // 
            // numMotorHacmi
            // 
            numMotorHacmi.Location = new Point(60, 82);
            numMotorHacmi.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numMotorHacmi.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            numMotorHacmi.Name = "numMotorHacmi";
            numMotorHacmi.Size = new Size(180, 31);
            numMotorHacmi.TabIndex = 0;
            numMotorHacmi.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // z
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(981, 710);
            Controls.Add(pnlMotosiklet);
            Controls.Add(pnlKamyonet);
            Controls.Add(pnlAraba);
            Controls.Add(numSatisFiyat);
            Controls.Add(label7);
            Controls.Add(btnKaydet);
            Controls.Add(cmbTur);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(numKiralamaFiyat);
            Controls.Add(numKm);
            Controls.Add(numYil);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtModel);
            Controls.Add(txtMarka);
            Controls.Add(label1);
            Name = "z";
            Text = "Araç Ekle";
            Load += z_Load;
            ((System.ComponentModel.ISupportInitialize)numYil).EndInit();
            ((System.ComponentModel.ISupportInitialize)numKm).EndInit();
            ((System.ComponentModel.ISupportInitialize)numKiralamaFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSatisFiyat).EndInit();
            pnlAraba.ResumeLayout(false);
            pnlAraba.PerformLayout();
            pnlKamyonet.ResumeLayout(false);
            pnlKamyonet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDingilSayisi).EndInit();
            pnlMotosiklet.ResumeLayout(false);
            pnlMotosiklet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMotorHacmi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMarka;
        private TextBox txtModel;
        private Label label2;
        private Label label3;
        private NumericUpDown numYil;
        private NumericUpDown numKm;
        private NumericUpDown numKiralamaFiyat;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox cmbTur;
        private Button btnKaydet;
        private Label label7;
        private NumericUpDown numSatisFiyat;
        private Panel pnlAraba;
        private Label label8;
        private TextBox txtKasaTipi;
        private Panel pnlKamyonet;
        private Panel pnlMotosiklet;
        private Label label9;
        private NumericUpDown numDingilSayisi;
        private Label label10;
        private NumericUpDown numMotorHacmi;
    }
}