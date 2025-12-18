namespace vtys_proje
{
    partial class FormArabaListele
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
            dgvAraba = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvAraba).BeginInit();
            SuspendLayout();
            // 
            // dgvAraba
            // 
            dgvAraba.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAraba.Dock = DockStyle.Fill;
            dgvAraba.Location = new Point(0, 0);
            dgvAraba.Name = "dgvAraba";
            dgvAraba.RowHeadersWidth = 62;
            dgvAraba.Size = new Size(800, 450);
            dgvAraba.TabIndex = 0;
            // 
            // FormArabaListele
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvAraba);
            Name = "FormArabaListele";
            Text = "Araba Listele";
            Load += FormArabaListele_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAraba).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvAraba;
    }
}