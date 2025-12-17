namespace vtys_proje
{
    partial class ŞubeForm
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
            txtSubeAd = new TextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            dgvSube = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSube).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(62, 272);
            label1.Name = "label1";
            label1.Size = new Size(88, 25);
            label1.TabIndex = 0;
            label1.Text = "Şube Adı:";
            // 
            // txtSubeAd
            // 
            txtSubeAd.Location = new Point(62, 317);
            txtSubeAd.Name = "txtSubeAd";
            txtSubeAd.Size = new Size(150, 31);
            txtSubeAd.TabIndex = 1;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(346, 317);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(112, 34);
            btnEkle.TabIndex = 2;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(500, 317);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 3;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(0, 0);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(75, 23);
            btnSil.TabIndex = 6;
            // 
            // dgvSube
            // 
            dgvSube.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSube.Dock = DockStyle.Top;
            dgvSube.Location = new Point(0, 0);
            dgvSube.Name = "dgvSube";
            dgvSube.RowHeadersWidth = 62;
            dgvSube.Size = new Size(800, 225);
            dgvSube.TabIndex = 5;
            dgvSube.CellClick += dgvSube_CellClick;
            // 
            // ŞubeForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvSube);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(txtSubeAd);
            Controls.Add(label1);
            Name = "ŞubeForm";
            Text = "Şube Form";
            Load += ŞubeForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSube).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSubeAd;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private DataGridView dgvSube;
    }
}