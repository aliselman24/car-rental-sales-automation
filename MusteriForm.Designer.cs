namespace vtys_proje
{
    partial class MusteriForm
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
            dataGridMusteri = new DataGridView();
            btnMusteriEkle = new Button();
            btnMusteriDuzenle = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridMusteri).BeginInit();
            SuspendLayout();
            // 
            // dataGridMusteri
            // 
            dataGridMusteri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridMusteri.Dock = DockStyle.Top;
            dataGridMusteri.Location = new Point(0, 0);
            dataGridMusteri.MultiSelect = false;
            dataGridMusteri.Name = "dataGridMusteri";
            dataGridMusteri.ReadOnly = true;
            dataGridMusteri.RowHeadersWidth = 62;
            dataGridMusteri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridMusteri.Size = new Size(1154, 459);
            dataGridMusteri.TabIndex = 0;
            dataGridMusteri.CellDoubleClick += dataGridMusteri_CellDoubleClick;
            // 
            // btnMusteriEkle
            // 
            btnMusteriEkle.Location = new Point(266, 574);
            btnMusteriEkle.Name = "btnMusteriEkle";
            btnMusteriEkle.Size = new Size(112, 34);
            btnMusteriEkle.TabIndex = 1;
            btnMusteriEkle.Text = "Ekle";
            btnMusteriEkle.UseVisualStyleBackColor = true;
            btnMusteriEkle.Click += btnMusteriEkle_Click;
            // 
            // btnMusteriDuzenle
            // 
            btnMusteriDuzenle.Location = new Point(644, 574);
            btnMusteriDuzenle.Name = "btnMusteriDuzenle";
            btnMusteriDuzenle.Size = new Size(112, 34);
            btnMusteriDuzenle.TabIndex = 2;
            btnMusteriDuzenle.Text = "Düzenle";
            btnMusteriDuzenle.UseVisualStyleBackColor = true;
            btnMusteriDuzenle.Click += btnMusteriDuzenle_Click;
            // 
            // MusteriForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1154, 773);
            Controls.Add(btnMusteriDuzenle);
            Controls.Add(btnMusteriEkle);
            Controls.Add(dataGridMusteri);
            Name = "MusteriForm";
            Text = "Müşteri Form";
            Load += MusteriForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridMusteri).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridMusteri;
        private Button btnMusteriEkle;
        private Button btnMusteriDuzenle;
    }
}