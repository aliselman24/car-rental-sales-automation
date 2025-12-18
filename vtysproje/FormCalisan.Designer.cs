namespace vtys_proje
{
    partial class FormCalisan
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
            label2 = new Label();
            label3 = new Label();
            txtAd = new TextBox();
            txtTelefon = new TextBox();
            txtGorev = new TextBox();
            numMaas = new NumericUpDown();
            label4 = new Label();
            label5 = new Label();
            dgvCalisan = new DataGridView();
            btnEkle = new Button();
            btnGuncelle = new Button();
            
            comboSube = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)numMaas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCalisan).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 387);
            label1.Name = "label1";
            label1.Size = new Size(99, 25);
            label1.TabIndex = 0;
            label1.Text = "Çalışan Adı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 274);
            label2.Name = "label2";
            label2.Size = new Size(93, 25);
            label2.TabIndex = 1;
            label2.Text = "Telefon     ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 327);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 2;
            label3.Text = "Görev";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(123, 384);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(150, 31);
            txtAd.TabIndex = 3;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(117, 271);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(150, 31);
            txtTelefon.TabIndex = 4;
            // 
            // txtGorev
            // 
            txtGorev.Location = new Point(117, 324);
            txtGorev.Name = "txtGorev";
            txtGorev.Size = new Size(150, 31);
            txtGorev.TabIndex = 5;
            // 
            // numMaas
            // 
            numMaas.Location = new Point(366, 330);
            numMaas.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numMaas.Name = "numMaas";
            numMaas.Size = new Size(180, 31);
            numMaas.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(304, 330);
            label4.Name = "label4";
            label4.Size = new Size(54, 25);
            label4.TabIndex = 7;
            label4.Text = "Maaş";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(306, 390);
            label5.Name = "label5";
            label5.Size = new Size(52, 25);
            label5.TabIndex = 9;
            label5.Text = "Şube";
            // 
            // dgvCalisan
            // 
            dgvCalisan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCalisan.Dock = DockStyle.Top;
            dgvCalisan.Location = new Point(0, 0);
            dgvCalisan.Name = "dgvCalisan";
            dgvCalisan.RowHeadersWidth = 62;
            dgvCalisan.Size = new Size(800, 210);
            dgvCalisan.TabIndex = 10;
            dgvCalisan.CellClick += dgvCalisan_CellClick;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(646, 306);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(112, 34);
            btnEkle.TabIndex = 11;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(646, 346);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 12;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            
            // 
            // comboSube
            // 
            comboSube.FormattingEnabled = true;
            comboSube.Location = new Point(364, 387);
            comboSube.Name = "comboSube";
            comboSube.Size = new Size(182, 33);
            comboSube.TabIndex = 14;
            // 
            // FormCalisan
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(comboSube);
            
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(dgvCalisan);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(numMaas);
            Controls.Add(txtGorev);
            Controls.Add(txtTelefon);
            Controls.Add(txtAd);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormCalisan";
            Text = "Çalışan";
            Load += FormCalisan_Load;
            ((System.ComponentModel.ISupportInitialize)numMaas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCalisan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtAd;
        private TextBox txtTelefon;
        private TextBox txtGorev;
        private NumericUpDown numMaas;
        private Label label4;
        private ComboBox cmbSube;
        private Label label5;
        private DataGridView dgvCalisan;
        private Button btnEkle;
        private Button btnGuncelle;
        
        private ComboBox comboSube;
    }
}