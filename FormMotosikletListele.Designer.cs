namespace vtys_proje
{
    partial class FormMotosikletListele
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
            dgvMotosiklet = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvMotosiklet).BeginInit();
            SuspendLayout();
            // 
            // dgvMotosiklet
            // 
            dgvMotosiklet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMotosiklet.Dock = DockStyle.Fill;
            dgvMotosiklet.Location = new Point(0, 0);
            dgvMotosiklet.Name = "dgvMotosiklet";
            dgvMotosiklet.RowHeadersWidth = 62;
            dgvMotosiklet.Size = new Size(800, 450);
            dgvMotosiklet.TabIndex = 0;
            // 
            // FormMotosikletListele
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvMotosiklet);
            Name = "FormMotosikletListele";
            Text = "Motosiklet Listele";
            Load += FormMotosikletListele_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMotosiklet).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvMotosiklet;
    }
}