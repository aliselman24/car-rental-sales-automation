namespace vtys_proje
{
    partial class MusteriDuzenleForm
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
            txtAd = new TextBox();
            txtEhliyet = new TextBox();
            txtEmail = new TextBox();
            txtTelefon = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnKaydet = new Button();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Location = new Point(33, 71);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(150, 31);
            txtAd.TabIndex = 0;
            // 
            // txtEhliyet
            // 
            txtEhliyet.Location = new Point(227, 71);
            txtEhliyet.Name = "txtEhliyet";
            txtEhliyet.Size = new Size(150, 31);
            txtEhliyet.TabIndex = 1;
            txtEhliyet.KeyPress += txtEhliyet_KeyPress;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(33, 197);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(150, 31);
            txtEmail.TabIndex = 2;
            txtEmail.KeyPress += txtEmail_KeyPress;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(227, 199);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(150, 31);
            txtTelefon.TabIndex = 3;
            txtTelefon.TextChanged += txtTelefon_TextChanged;
            txtTelefon.KeyPress += txtTelefon_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 33);
            label1.Name = "label1";
            label1.Size = new Size(90, 25);
            label1.TabIndex = 4;
            label1.Text = "Ad Soyad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(227, 33);
            label2.Name = "label2";
            label2.Size = new Size(91, 25);
            label2.TabIndex = 5;
            label2.Text = "ehliyet_no";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 154);
            label3.Name = "label3";
            label3.Size = new Size(54, 25);
            label3.TabIndex = 6;
            label3.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(227, 154);
            label4.Name = "label4";
            label4.Size = new Size(68, 25);
            label4.TabIndex = 7;
            label4.Text = "Telefon";
            label4.Click += label4_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(568, 129);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // MusteriDuzenleForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnKaydet);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtTelefon);
            Controls.Add(txtEmail);
            Controls.Add(txtEhliyet);
            Controls.Add(txtAd);
            Name = "MusteriDuzenleForm";
            Text = "Müşteri Düzenle Form";
            Load += MusteriDuzenleForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAd;
        private TextBox txtEhliyet;
        private TextBox txtEmail;
        private TextBox txtTelefon;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnKaydet;
    }
}