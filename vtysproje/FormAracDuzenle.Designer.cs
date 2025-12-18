namespace vtys_proje
{
    partial class FormAracDuzenle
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
            lblMarka = new Label();
            txtMarka = new TextBox();
            txtModel = new TextBox();
            lblKm = new Label();
            lblYil = new Label();
            numKm = new NumericUpDown();
            numKiralamaFiyat = new NumericUpDown();
            lblTur = new Label();
            lblFiyat = new Label();
            numYil = new NumericUpDown();
            cmbTur = new ComboBox();
            lblModel = new Label();
            btnGuncelle = new Button();
            label1 = new Label();
            numSatisFiyat = new NumericUpDown();
            panelAraba = new Panel();
            label2 = new Label();
            txtKasaTipi = new TextBox();
            panelKamyonet = new Panel();
            label3 = new Label();
            numDingil = new NumericUpDown();
            panelMotosiklet = new Panel();
            label4 = new Label();
            numMotor = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numKm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numKiralamaFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numYil).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSatisFiyat).BeginInit();
            panelAraba.SuspendLayout();
            panelKamyonet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDingil).BeginInit();
            panelMotosiklet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMotor).BeginInit();
            SuspendLayout();
            // 
            // lblMarka
            // 
            lblMarka.AutoSize = true;
            lblMarka.Location = new Point(36, 38);
            lblMarka.Name = "lblMarka";
            lblMarka.Size = new Size(61, 25);
            lblMarka.TabIndex = 0;
            lblMarka.Text = "Marka";
            lblMarka.Click += lblMarka_Click;
            // 
            // txtMarka
            // 
            txtMarka.Location = new Point(36, 75);
            txtMarka.Name = "txtMarka";
            txtMarka.Size = new Size(150, 31);
            txtMarka.TabIndex = 1;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(261, 75);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(150, 31);
            txtModel.TabIndex = 2;
            // 
            // lblKm
            // 
            lblKm.AutoSize = true;
            lblKm.Location = new Point(738, 38);
            lblKm.Name = "lblKm";
            lblKm.Size = new Size(87, 25);
            lblKm.TabIndex = 3;
            lblKm.Text = "Kilometre";
            // 
            // lblYil
            // 
            lblYil.AutoSize = true;
            lblYil.Location = new Point(487, 38);
            lblYil.Name = "lblYil";
            lblYil.Size = new Size(30, 25);
            lblYil.TabIndex = 4;
            lblYil.Text = "Yıl";
            // 
            // numKm
            // 
            numKm.Location = new Point(738, 75);
            numKm.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numKm.Name = "numKm";
            numKm.Size = new Size(180, 31);
            numKm.TabIndex = 5;
            // 
            // numKiralamaFiyat
            // 
            numKiralamaFiyat.Location = new Point(261, 215);
            numKiralamaFiyat.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            numKiralamaFiyat.Name = "numKiralamaFiyat";
            numKiralamaFiyat.Size = new Size(180, 31);
            numKiralamaFiyat.TabIndex = 6;
            numKiralamaFiyat.ValueChanged += numFiyat_ValueChanged;
            // 
            // lblTur
            // 
            lblTur.AutoSize = true;
            lblTur.Location = new Point(36, 166);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(37, 25);
            lblTur.TabIndex = 7;
            lblTur.Text = "Tür";
            // 
            // lblFiyat
            // 
            lblFiyat.AutoSize = true;
            lblFiyat.Location = new Point(261, 178);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(125, 25);
            lblFiyat.TabIndex = 8;
            lblFiyat.Text = "Kiralama Fiyatı";
            // 
            // numYil
            // 
            numYil.Location = new Point(487, 75);
            numYil.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numYil.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numYil.Name = "numYil";
            numYil.Size = new Size(180, 31);
            numYil.TabIndex = 9;
            numYil.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            numYil.ValueChanged += numericUpDown3_ValueChanged;
            // 
            // cmbTur
            // 
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.FormattingEnabled = true;
            cmbTur.Location = new Point(36, 213);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(182, 33);
            cmbTur.TabIndex = 10;
            cmbTur.SelectedIndexChanged += cmbTur_SelectedIndexChanged;
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Location = new Point(261, 38);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(63, 25);
            lblModel.TabIndex = 11;
            lblModel.Text = "Model";
            lblModel.Click += label6_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(885, 250);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 12;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(487, 178);
            label1.Name = "label1";
            label1.Size = new Size(95, 25);
            label1.TabIndex = 13;
            label1.Text = "Satış Fiyatı";
            // 
            // numSatisFiyat
            // 
            numSatisFiyat.Location = new Point(487, 213);
            numSatisFiyat.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            numSatisFiyat.Name = "numSatisFiyat";
            numSatisFiyat.Size = new Size(180, 31);
            numSatisFiyat.TabIndex = 14;
            // 
            // panelAraba
            // 
            panelAraba.Controls.Add(label2);
            panelAraba.Controls.Add(txtKasaTipi);
            panelAraba.Location = new Point(36, 312);
            panelAraba.Name = "panelAraba";
            panelAraba.Size = new Size(300, 150);
            panelAraba.TabIndex = 15;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(113, 38);
            label2.Name = "label2";
            label2.Size = new Size(81, 25);
            label2.TabIndex = 1;
            label2.Text = "Kasa Tipi";
            // 
            // txtKasaTipi
            // 
            txtKasaTipi.Location = new Point(76, 80);
            txtKasaTipi.Name = "txtKasaTipi";
            txtKasaTipi.Size = new Size(150, 31);
            txtKasaTipi.TabIndex = 0;
            // 
            // panelKamyonet
            // 
            panelKamyonet.Controls.Add(label3);
            panelKamyonet.Controls.Add(numDingil);
            panelKamyonet.Location = new Point(367, 312);
            panelKamyonet.Name = "panelKamyonet";
            panelKamyonet.Size = new Size(300, 150);
            panelKamyonet.TabIndex = 16;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(122, 41);
            label3.Name = "label3";
            label3.Size = new Size(107, 25);
            label3.TabIndex = 1;
            label3.Text = "Dingil Sayısı";
            // 
            // numDingil
            // 
            numDingil.Location = new Point(70, 81);
            numDingil.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDingil.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDingil.Name = "numDingil";
            numDingil.Size = new Size(180, 31);
            numDingil.TabIndex = 0;
            numDingil.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // panelMotosiklet
            // 
            panelMotosiklet.Controls.Add(label4);
            panelMotosiklet.Controls.Add(numMotor);
            panelMotosiklet.Location = new Point(697, 312);
            panelMotosiklet.Name = "panelMotosiklet";
            panelMotosiklet.Size = new Size(300, 150);
            panelMotosiklet.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(104, 41);
            label4.Name = "label4";
            label4.Size = new Size(117, 25);
            label4.TabIndex = 1;
            label4.Text = "Motor Hacmi";
            // 
            // numMotor
            // 
            numMotor.Location = new Point(64, 80);
            numMotor.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numMotor.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            numMotor.Name = "numMotor";
            numMotor.Size = new Size(180, 31);
            numMotor.TabIndex = 0;
            numMotor.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // FormAracDuzenle
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 769);
            Controls.Add(panelMotosiklet);
            Controls.Add(panelKamyonet);
            Controls.Add(panelAraba);
            Controls.Add(numSatisFiyat);
            Controls.Add(label1);
            Controls.Add(btnGuncelle);
            Controls.Add(lblModel);
            Controls.Add(cmbTur);
            Controls.Add(numYil);
            Controls.Add(lblFiyat);
            Controls.Add(lblTur);
            Controls.Add(numKiralamaFiyat);
            Controls.Add(numKm);
            Controls.Add(lblYil);
            Controls.Add(lblKm);
            Controls.Add(txtModel);
            Controls.Add(txtMarka);
            Controls.Add(lblMarka);
            Name = "FormAracDuzenle";
            Text = "Araç Düzenle";
            Load += FormAracDuzenle_Load;
            ((System.ComponentModel.ISupportInitialize)numKm).EndInit();
            ((System.ComponentModel.ISupportInitialize)numKiralamaFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)numYil).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSatisFiyat).EndInit();
            panelAraba.ResumeLayout(false);
            panelAraba.PerformLayout();
            panelKamyonet.ResumeLayout(false);
            panelKamyonet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDingil).EndInit();
            panelMotosiklet.ResumeLayout(false);
            panelMotosiklet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMotor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMarka;
        private TextBox txtMarka;
        private TextBox txtModel;
        private Label lblKm;
        private Label lblYil;
        private NumericUpDown numKm;
        private NumericUpDown numKiralamaFiyat;
        private Label lblTur;
        private Label lblFiyat;
        private NumericUpDown numYil;
        private ComboBox cmbTur;
        private Label lblModel;
        private Button btnGuncelle;
        private Label label1;
        private NumericUpDown numSatisFiyat;
        private Panel panelAraba;
        private Label label2;
        private TextBox txtKasaTipi;
        private Panel panelKamyonet;
        private Label label3;
        private NumericUpDown numDingil;
        private Panel panelMotosiklet;
        private Label label4;
        private NumericUpDown numMotor;
    }
}