namespace vtys_proje
{
    partial class FormKiralamaListesi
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
            dgvKiralama = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvKiralama).BeginInit();
            SuspendLayout();
            // 
            // dgvKiralama
            // 
            dgvKiralama.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKiralama.Dock = DockStyle.Fill;
            dgvKiralama.Location = new Point(0, 0);
            dgvKiralama.MultiSelect = false;
            dgvKiralama.Name = "dgvKiralama";
            dgvKiralama.RowHeadersWidth = 62;
            dgvKiralama.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKiralama.Size = new Size(800, 450);
            dgvKiralama.TabIndex = 0;
            dgvKiralama.CellClick += dgvKiralama_CellClick;
            dgvKiralama.CellContentClick += dgvKiralama_CellContentClick;
            // 
            // FormKiralamaListesi
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvKiralama);
            Name = "FormKiralamaListesi";
            Text = "Kiralama Listesi";
            Load += FormKiralamaListesi_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKiralama).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvKiralama;
    }
}