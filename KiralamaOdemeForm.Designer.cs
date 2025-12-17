namespace vtys_proje
{
    partial class KiralamaOdemeForm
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
            cmbKiralama = new ComboBox();
            label1 = new Label();
            numMiktar = new NumericUpDown();
            label2 = new Label();
            dtTarih = new DateTimePicker();
            label3 = new Label();
            cmbYontem = new ComboBox();
            label4 = new Label();
            button1 = new Button();
            lblToplamUcret = new Label();
            lblKalanBorc = new Label();
            ((System.ComponentModel.ISupportInitialize)numMiktar).BeginInit();
            SuspendLayout();
            // 
            // cmbKiralama
            // 
            cmbKiralama.FormattingEnabled = true;
            cmbKiralama.Location = new Point(83, 50);
            cmbKiralama.Name = "cmbKiralama";
            cmbKiralama.Size = new Size(634, 33);
            cmbKiralama.TabIndex = 0;
            cmbKiralama.SelectedIndexChanged += cmbKiralama_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(83, 9);
            label1.Name = "label1";
            label1.Size = new Size(79, 25);
            label1.TabIndex = 1;
            label1.Text = "Kiralama";
            // 
            // numMiktar
            // 
            numMiktar.Location = new Point(387, 153);
            numMiktar.Maximum = new decimal(new int[] { 410065408, 2, 0, 0 });
            numMiktar.Name = "numMiktar";
            numMiktar.Size = new Size(180, 31);
            numMiktar.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(387, 111);
            label2.Name = "label2";
            label2.Size = new Size(130, 25);
            label2.TabIndex = 3;
            label2.Text = "Ödeme Miktarı";
            // 
            // dtTarih
            // 
            dtTarih.Location = new Point(364, 269);
            dtTarih.Name = "dtTarih";
            dtTarih.Size = new Size(300, 31);
            dtTarih.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(451, 222);
            label3.Name = "label3";
            label3.Size = new Size(116, 25);
            label3.TabIndex = 5;
            label3.Text = "Ödeme Tarihi";
            // 
            // cmbYontem
            // 
            cmbYontem.FormattingEnabled = true;
            cmbYontem.Location = new Point(83, 153);
            cmbYontem.Name = "cmbYontem";
            cmbYontem.Size = new Size(182, 33);
            cmbYontem.TabIndex = 6;
            cmbYontem.SelectedIndexChanged += cmbYontem_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(83, 111);
            label4.Name = "label4";
            label4.Size = new Size(140, 25);
            label4.TabIndex = 7;
            label4.Text = "Ödeme Yöntemi";
            // 
            // button1
            // 
            button1.Location = new Point(633, 388);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 8;
            button1.Text = "Kaydet";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblToplamUcret
            // 
            lblToplamUcret.AutoSize = true;
            lblToplamUcret.Location = new Point(83, 248);
            lblToplamUcret.Name = "lblToplamUcret";
            lblToplamUcret.Size = new Size(157, 25);
            lblToplamUcret.TabIndex = 9;
            lblToplamUcret.Text = "Toplam Ücret: 0 TL";
            // 
            // lblKalanBorc
            // 
            lblKalanBorc.AutoSize = true;
            lblKalanBorc.Location = new Point(88, 309);
            lblKalanBorc.Name = "lblKalanBorc";
            lblKalanBorc.Size = new Size(135, 25);
            lblKalanBorc.TabIndex = 10;
            lblKalanBorc.Text = "Kalan Borç: 0 TL";
            // 
            // KiralamaOdemeForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblKalanBorc);
            Controls.Add(lblToplamUcret);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(cmbYontem);
            Controls.Add(label3);
            Controls.Add(dtTarih);
            Controls.Add(label2);
            Controls.Add(numMiktar);
            Controls.Add(label1);
            Controls.Add(cmbKiralama);
            Name = "KiralamaOdemeForm";
            Text = "Kiralama Ödeme Form";
            Load += KiralamaOdemeForm_Load;
            ((System.ComponentModel.ISupportInitialize)numMiktar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbKiralama;
        private Label label1;
        private NumericUpDown numMiktar;
        private Label label2;
        private DateTimePicker dtTarih;
        private Label label3;
        private ComboBox cmbYontem;
        private Label label4;
        private Button button1;
        private Label lblToplamUcret;
        private Label lblKalanBorc;
    }
}