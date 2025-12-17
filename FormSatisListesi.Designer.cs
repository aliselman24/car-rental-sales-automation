namespace vtys_proje
{
    partial class FormSatisListesi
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
            dgvSatis = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSatis).BeginInit();
            SuspendLayout();
            // 
            // dgvSatis
            // 
            dgvSatis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSatis.Dock = DockStyle.Fill;
            dgvSatis.Location = new Point(0, 0);
            dgvSatis.Name = "dgvSatis";
            dgvSatis.RowHeadersWidth = 62;
            dgvSatis.Size = new Size(800, 450);
            dgvSatis.TabIndex = 0;
            dgvSatis.CellContentClick += dgvSatis_CellContentClick;
            // 
            // FormSatisListesi
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvSatis);
            Name = "FormSatisListesi";
            Text = "Satış Listesi";
            Load += FormSatisListesi_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSatis).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvSatis;
    }
}