namespace vtys_proje
{
    partial class FormKamyonetListele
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
            dgvKamyonet = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvKamyonet).BeginInit();
            SuspendLayout();
            // 
            // dgvKamyonet
            // 
            dgvKamyonet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKamyonet.Dock = DockStyle.Fill;
            dgvKamyonet.Location = new Point(0, 0);
            dgvKamyonet.Name = "dgvKamyonet";
            dgvKamyonet.RowHeadersWidth = 62;
            dgvKamyonet.Size = new Size(800, 450);
            dgvKamyonet.TabIndex = 0;
            // 
            // FormKamyonetListele
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvKamyonet);
            Name = "FormKamyonetListele";
            Text = "Kamyonet Listele";
            Load += FormKamyonetListele_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKamyonet).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvKamyonet;
    }
}